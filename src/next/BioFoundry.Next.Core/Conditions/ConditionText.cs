using System.Text;

namespace BioFoundry.Next.Core.Conditions;

/// <summary>
/// 判据和它的文字形式之间的来回。
/// </summary>
/// <remarks>
/// <b>存的就是给人读的那句话</b>：<c>内温 ≤ 25 且 压力 ≤ 1.2</c>。
/// 没有另造一层编码，理由有三条：
///
/// 1. 步骤参数是 string→string 的字典，条件必须落成一个字符串。
///    另造编码的话，审计记录、配方规范串、方法文件里出现的都是一串谁也看不懂的东西，
///    而这三处恰恰是出了事之后唯一能翻的证据。
///
/// 2. 条件最终仍要交给驱动去解释——运行层还没接进来。
///    存成人话，驱动那边接什么样的解释器都不亏。
///
/// 3. <b>认不出来也不能丢。</b>方法可能来自装了别的驱动的机器，
///    里面的条件我们未必拆得开。拆不开就原样留着当自由文本，
///    编辑器退回纯文本框，校验器提示"这条判据本机看不懂"——
///    但绝不改写、绝不清空。改写用户看不懂的东西，比看不懂本身糟得多。
///
/// 代价是量的显示名里不能出现比较符和「且」「或」，
/// 那是目录作者要守的规矩，写在 <see cref="Quantity.DisplayName"/> 上。
/// </remarks>
public static class ConditionText
{
    private const string AllJoin = " 且 ";
    private const string AnyJoin = " 或 ";
    private const string RangeSeparator = "~";
    private const string BetweenWord = "在";
    private const string OutsideWord = "不在";

    /// <summary>
    /// 比较符。<b>写出去带空格，读回来只认符号本身。</b>
    /// </summary>
    /// <remarks>
    /// 带空格去匹配的话，「内温 ≥ 」这种"选完量还没填值"的中间态
    /// 会先被 Trim 掉尾空格，于是匹配不上、整条判据塌回纯文本框——
    /// 用户刚挑完量，几行结构就没了。
    /// 只认符号本身，顺带还能读懂手打的「内温≥25」。
    ///
    /// 「不在」必须排在「在」前面：反过来的话，「浊度 不在 10 ~ 50」
    /// 会在「不」后面切开，量名变成「浊度 不」。
    /// 四个比较符互不为前缀，它们之间的顺序无所谓。
    /// </remarks>
    private static readonly (string Text, ConditionComparison Comparison)[] Comparisons =
    [
        ("≥", ConditionComparison.AtLeast),
        ("≤", ConditionComparison.AtMost),
        ("≠", ConditionComparison.NotEqualTo),
        ("=", ConditionComparison.EqualTo)
    ];

    public static string Symbol(ConditionComparison comparison) => comparison switch
    {
        ConditionComparison.AtLeast => "≥",
        ConditionComparison.AtMost => "≤",
        ConditionComparison.EqualTo => "=",
        ConditionComparison.NotEqualTo => "≠",
        ConditionComparison.Between => "在…之间",
        ConditionComparison.Outside => "不在…之间",
        _ => "="
    };

    /// <summary>把判据写成那句话。</summary>
    public static string Format(Condition condition)
    {
        if (condition.IsEmpty)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        var join = condition.Join == ConditionJoin.All ? AllJoin : AnyJoin;

        for (var i = 0; i < condition.Terms.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(join);
            }

            builder.Append(Format(condition.Terms[i]));
        }

        return builder.ToString();
    }

    public static string Format(ConditionTerm term)
    {
        if (term.NeedsSecondValue)
        {
            var word = term.Comparison == ConditionComparison.Between ? BetweenWord : OutsideWord;

            return term.QuantityName + " " + word + " " + term.Value
                + " " + RangeSeparator + " " + (term.SecondValue ?? string.Empty);
        }

        foreach (var (text, comparison) in Comparisons)
        {
            if (comparison == term.Comparison)
            {
                return term.QuantityName + " " + text + " " + term.Value;
            }
        }

        return term.QuantityName + " = " + term.Value;
    }

    /// <summary>
    /// 把那句话读回判据。读不出来返回 false，调用方应当把原文当自由文本留着。
    /// </summary>
    /// <remarks>
    /// <b>值可以是空的。</b>「内温 ≥ 」是选完量还没填值的中间态，
    /// 那是编辑过程里最正常不过的一刻——要是把它判成"看不懂"，
    /// 用户刚挑完量，结构化的几行就会当场塌回一个纯文本框。
    /// 值没填是<b>校验器</b>的事（必填未填），不是解析器的事：
    /// 解析只回答"这句话是不是我们的格式"，不回答"填全了没有"。
    /// </remarks>
    public static bool TryParse(string? text, out Condition condition)
    {
        condition = Condition.Empty;

        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        // 「且」和「或」不能混用——没有括号就没有优先级，
        // 混用的那句话本身就是有歧义的，不能替用户猜一个意思出来。
        var hasAll = text.Contains(AllJoin, StringComparison.Ordinal);
        var hasAny = text.Contains(AnyJoin, StringComparison.Ordinal);

        if (hasAll && hasAny)
        {
            return false;
        }

        var join = hasAny ? ConditionJoin.Any : ConditionJoin.All;
        var parts = text.Split(hasAny ? AnyJoin : AllJoin, StringSplitOptions.None);
        var terms = new List<ConditionTerm>(parts.Length);

        foreach (var part in parts)
        {
            if (!TryParseTerm(part.Trim(), out var term))
            {
                return false;
            }

            terms.Add(term);
        }

        condition = new Condition(join, terms);
        return true;
    }

    private static bool TryParseTerm(string text, out ConditionTerm term)
    {
        term = new ConditionTerm(string.Empty, ConditionComparison.AtLeast, string.Empty);

        foreach (var (word, comparison) in
                 new[] { (OutsideWord, ConditionComparison.Outside), (BetweenWord, ConditionComparison.Between) })
        {
            var at = text.IndexOf(word, StringComparison.Ordinal);
            if (at < 0)
            {
                continue;
            }

            var rest = text[(at + word.Length)..];
            var split = rest.IndexOf(RangeSeparator, StringComparison.Ordinal);

            if (at == 0 || split <= 0)
            {
                return false;
            }

            term = new ConditionTerm(
                text[..at].Trim(),
                comparison,
                rest[..split].Trim(),
                rest[(split + RangeSeparator.Length)..].Trim());

            return term.QuantityName.Length > 0;
        }

        foreach (var (symbol, comparison) in Comparisons)
        {
            var at = text.IndexOf(symbol, StringComparison.Ordinal);
            if (at <= 0)
            {
                continue;
            }

            term = new ConditionTerm(
                text[..at].Trim(),
                comparison,
                text[(at + symbol.Length)..].Trim());

            return term.QuantityName.Length > 0;
        }

        return false;
    }
}
