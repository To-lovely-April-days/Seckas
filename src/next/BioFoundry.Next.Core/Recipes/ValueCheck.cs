using System.Globalization;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Recipes;

/// <summary>
/// 一个值符不符合变量的声明。
/// </summary>
/// <remarks>
/// <b>配方校验缺省值、批次校验填进去的值，走的必须是同一段代码。</b>
///
/// 分成两份实现的话，早晚会出现"编辑器说合法、发布时说不合法"，
/// 或者更糟的反过来。这种前后不一致会让用户彻底不信任校验，
/// 而不信任的校验和没有校验是一回事。
/// </remarks>
public static class ValueCheck
{
    /// <summary>
    /// 校验一个值。
    /// </summary>
    /// <returns>
    /// <c>Ok</c> 为真表示通过。为假时 <c>Message</c> 是<b>接在变量名后面</b>的一句话，
    /// 例如「超出了 0 ~ 100 的范围」，调用方拼成完整的句子。
    /// </returns>
    public static (bool Ok, string Message) Check(RecipeVariable variable, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return variable.IsRequired
                ? (false, "是必填的，但没有给出值")
                : (true, string.Empty);
        }

        var text = value.Trim();

        switch (variable.Kind)
        {
            case ValueKind.Number:
                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
                {
                    return (false, $"「{text}」不是一个数字");
                }

                return CheckRange(variable, number);

            case ValueKind.Duration:
                if (!DurationText.TryParse(text, variable.Unit, out var duration))
                {
                    return (false, $"「{text}」读不出是多长时间。写成 30 min、2 h 这样带单位的形式");
                }

                return CheckRange(variable, ToUnit(duration, variable.Unit));

            case ValueKind.Choice:
                if (variable.Choices.Count > 0
                    && !variable.Choices.Contains(text, StringComparer.Ordinal))
                {
                    return (false, $"「{text}」不在候选里（{string.Join(" / ", variable.Choices)}）");
                }

                return (true, string.Empty);

            case ValueKind.Boolean:
                return IsBoolean(text)
                    ? (true, string.Empty)
                    : (false, $"「{text}」不是「是」或「否」");

            // 物料和位号目前只做非空校验，上面已经查过了。
            // 这里明确列出来而不是落到 default，是为了将来物料库接进来时
            // 一眼就能看见该往哪儿加。
            case ValueKind.Material:
            case ValueKind.Zone:
            case ValueKind.Text:
            default:
                return (true, string.Empty);
        }
    }

    /// <summary>把一个值规范成写进运行计划的形式。</summary>
    /// <remarks>
    /// 时长统一成带单位的写法，是否统一成「是」「否」。
    /// 运行记录里同一个含义只该有一种写法，否则事后按值检索会漏。
    /// </remarks>
    public static string Normalize(RecipeVariable variable, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var text = value.Trim();

        return variable.Kind switch
        {
            ValueKind.Duration when DurationText.TryParse(text, variable.Unit, out var d)
                => DurationText.Format(d),
            ValueKind.Boolean when IsBoolean(text) => IsTrue(text) ? "是" : "否",
            _ => text
        };
    }

    private static (bool Ok, string Message) CheckRange(RecipeVariable variable, double number)
    {
        if (variable.Minimum is { } min && number < min)
        {
            return (false, $"{Text(number)} 低于下限 {Text(min)}{Suffix(variable)}");
        }

        if (variable.Maximum is { } max && number > max)
        {
            return (false, $"{Text(number)} 高于上限 {Text(max)}{Suffix(variable)}");
        }

        return (true, string.Empty);
    }

    /// <summary>
    /// 把时长换算成变量声明的单位，好和上下限比。
    /// </summary>
    /// <remarks>
    /// 上下限是裸数字，它们的单位就是变量的 <c>Unit</c>。
    /// 没写单位时按分钟算并<b>不</b>是随便定的——化学 SOP 里
    /// 不带单位的时长几乎总是分钟。但这个默认只用于比较上下限，
    /// 解析本身仍然要求写单位（见 <see cref="DurationText.TryParse"/>）。
    /// </remarks>
    private static double ToUnit(TimeSpan duration, string? unit)
    {
        var u = (unit ?? string.Empty).Trim().ToLowerInvariant();

        return u switch
        {
            "s" or "sec" or "秒" => duration.TotalSeconds,
            "h" or "hr" or "小时" => duration.TotalHours,
            "d" or "day" or "天" => duration.TotalDays,
            _ => duration.TotalMinutes
        };
    }

    private static bool IsBoolean(string text)
        => IsTrue(text) || IsFalse(text);

    private static bool IsTrue(string text)
        => text is "是" or "真" or "1"
            || text.Equals("true", StringComparison.OrdinalIgnoreCase)
            || text.Equals("yes", StringComparison.OrdinalIgnoreCase);

    private static bool IsFalse(string text)
        => text is "否" or "假" or "0"
            || text.Equals("false", StringComparison.OrdinalIgnoreCase)
            || text.Equals("no", StringComparison.OrdinalIgnoreCase);

    private static string Suffix(RecipeVariable variable)
        => string.IsNullOrWhiteSpace(variable.Unit) ? string.Empty : " " + variable.Unit;

    private static string Text(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
