using System.Text;

namespace BioFoundry.Next.Core.Values;

/// <summary>模板里的一段。</summary>
/// <param name="Text">字面量的内容，或者引用的变量名。</param>
/// <param name="IsReference">true 表示这一段是 <c>{变量名}</c>。</param>
public readonly record struct TemplateSegment(string Text, bool IsReference);

/// <summary>
/// 一段可能带变量引用的文本，形如 <c>{溶剂}</c> 或 <c>在 {温度} °C 保温</c>。
/// </summary>
/// <remarks>
/// <b>这是配方层与批次层之间唯一的接缝。</b>配方里写模板，批次填值，
/// 展开时替换。除此之外两层不互相知道。
///
/// 刻意做成"字符串之上的解析视图"而不是一个存储类型：
/// 存到磁盘上的永远是原始字符串，格式一目了然，
/// 用别的工具打开方法文件也读得懂。
///
/// 转义：<c>{{</c> 表示一个左花括号，<c>}}</c> 表示一个右花括号。
/// 未闭合的 <c>{</c> 不抛异常——配方是人一边编一边看的，
/// 编到一半必然出现半截语法。它会被当成字面量，同时
/// <see cref="IsMalformed"/> 置位，交给校验器报出来。
/// </remarks>
public readonly record struct ValueTemplate(string Text)
{
    public static ValueTemplate Empty => new(string.Empty);

    public bool IsEmpty => string.IsNullOrEmpty(Text);

    /// <summary>整段就是一个引用，例如 <c>{温度}</c>。界面据此可以直接显示成变量胶囊。</summary>
    public bool IsReference
    {
        get
        {
            var segments = Parse(Text, out _);
            return segments.Count == 1 && segments[0].IsReference;
        }
    }

    /// <summary><see cref="IsReference"/> 为真时的变量名，否则为 null。</summary>
    public string? ReferenceKey
    {
        get
        {
            var segments = Parse(Text, out _);
            return segments.Count == 1 && segments[0].IsReference ? segments[0].Text : null;
        }
    }

    /// <summary>括号没配对。校验器要报出来，否则用户会看到变量名被原样打印出去。</summary>
    public bool IsMalformed
    {
        get
        {
            Parse(Text, out var malformed);
            return malformed;
        }
    }

    /// <summary>用到的全部变量名，按出现顺序去重。</summary>
    public IReadOnlyList<string> References
    {
        get
        {
            var result = new List<string>();
            foreach (var segment in Parse(Text, out _))
            {
                if (segment.IsReference && !result.Contains(segment.Text, StringComparer.Ordinal))
                {
                    result.Add(segment.Text);
                }
            }

            return result;
        }
    }

    public IReadOnlyList<TemplateSegment> Segments => Parse(Text, out _);

    /// <summary>
    /// 代入变量值。
    /// </summary>
    /// <param name="values">变量名到值的映射。</param>
    /// <param name="missing">没找到值的变量名。</param>
    /// <remarks>
    /// 找不到的变量<b>原样保留 <c>{名字}</c></b>，不替换成空串。
    /// 替换成空串会让"保温 {时间}"变成"保温 "，看起来像一句正常的话，
    /// 而错误已经悄悄进了运行计划。留着花括号是刺眼的，刺眼是对的。
    /// </remarks>
    public string Resolve(IReadOnlyDictionary<string, string> values, out IReadOnlyList<string> missing)
    {
        var absent = new List<string>();
        var builder = new StringBuilder();

        foreach (var segment in Parse(Text, out _))
        {
            if (!segment.IsReference)
            {
                builder.Append(segment.Text);
                continue;
            }

            if (values.TryGetValue(segment.Text, out var value))
            {
                builder.Append(value);
            }
            else
            {
                if (!absent.Contains(segment.Text, StringComparer.Ordinal))
                {
                    absent.Add(segment.Text);
                }

                builder.Append('{').Append(segment.Text).Append('}');
            }
        }

        missing = absent;
        return builder.ToString();
    }

    /// <summary>代入变量值，不关心哪些没找到。</summary>
    public string Resolve(IReadOnlyDictionary<string, string> values) => Resolve(values, out _);

    public override string ToString() => Text;

    private static List<TemplateSegment> Parse(string? text, out bool malformed)
    {
        malformed = false;
        var segments = new List<TemplateSegment>();

        if (string.IsNullOrEmpty(text))
        {
            return segments;
        }

        var literal = new StringBuilder();
        var i = 0;

        void FlushLiteral()
        {
            if (literal.Length > 0)
            {
                segments.Add(new TemplateSegment(literal.ToString(), false));
                literal.Clear();
            }
        }

        while (i < text.Length)
        {
            var c = text[i];

            if (c == '{')
            {
                if (i + 1 < text.Length && text[i + 1] == '{')
                {
                    literal.Append('{');
                    i += 2;
                    continue;
                }

                var close = text.IndexOf('}', i + 1);
                if (close < 0)
                {
                    // 没闭合。剩下的全当字面量，同时报出去。
                    malformed = true;
                    literal.Append(text.AsSpan(i));
                    break;
                }

                var key = text[(i + 1)..close].Trim();
                if (key.Length == 0 || key.Contains('{'))
                {
                    // 空引用 {} 或嵌套 {a{b}。同样当字面量并报出去。
                    malformed = true;
                    literal.Append(text.AsSpan(i, close - i + 1));
                    i = close + 1;
                    continue;
                }

                FlushLiteral();
                segments.Add(new TemplateSegment(key, true));
                i = close + 1;
                continue;
            }

            if (c == '}' && i + 1 < text.Length && text[i + 1] == '}')
            {
                literal.Append('}');
                i += 2;
                continue;
            }

            literal.Append(c);
            i++;
        }

        FlushLiteral();
        return segments;
    }
}
