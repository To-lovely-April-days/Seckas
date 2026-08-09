using System.Globalization;

namespace BioFoundry.Next.Core.Values;

/// <summary>
/// 把人写的时长读成 <see cref="TimeSpan"/>。
/// </summary>
/// <remarks>
/// 化学人在 SOP 里写的是「30 min」「2 h」「过夜」，不是「00:30:00」。
/// 配方里的时长又常常来自变量代入（<c>{滴加时间}</c> → <c>30 min</c>），
/// 所以必须有一个宽容但确定的解析。
///
/// <b>解析失败不猜。</b>返回 false，让校验器报出来。
/// 猜错一个时长，在放热反应里就是事故。
/// </remarks>
public static class DurationText
{
    /// <remarks>
    /// <b>必须按后缀长度从长到短匹配。</b>否则「5 days」会先撞上「s」，
    /// 剩下「5 day」读不出数字，整段解析失败——而且失败得毫无道理可循。
    /// 排序写在这里而不是靠手工维护顺序：手工顺序加一个单位就可能破一次。
    /// </remarks>
    private static readonly (string Suffix, double Seconds)[] Units =
        new (string Suffix, double Seconds)[]
        {
            ("毫秒", 0.001), ("ms", 0.001),
            ("小时", 3600), ("hours", 3600), ("hour", 3600), ("hrs", 3600), ("hr", 3600), ("h", 3600),
            ("分钟", 60), ("minutes", 60), ("minute", 60), ("mins", 60), ("min", 60), ("分", 60), ("m", 60),
            ("秒钟", 1), ("seconds", 1), ("second", 1), ("secs", 1), ("sec", 1), ("秒", 1), ("s", 1),
            ("天", 86400), ("days", 86400), ("day", 86400), ("d", 86400)
        }
        .OrderByDescending(u => u.Suffix.Length)
        .ToArray();

    /// <summary>
    /// 解析一段时长文本。
    /// </summary>
    /// <param name="text">形如 <c>30 min</c>、<c>2h</c>、<c>1.5 小时</c>、<c>01:30:00</c>、<c>90</c>。</param>
    /// <param name="fallbackUnit">
    /// 纯数字时按哪个单位算。变量声明里的单位填这里。
    /// 为空时纯数字**解析失败**——默认成秒还是分钟没有正确答案，猜一个就是埋雷。
    /// </param>
    public static bool TryParse(string? text, string? fallbackUnit, out TimeSpan value)
    {
        value = default;

        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var trimmed = text.Trim();

        // hh:mm:ss 这类交给 BCL，它已经处理对了。
        if (trimmed.Contains(':') && TimeSpan.TryParse(trimmed, CultureInfo.InvariantCulture, out value))
        {
            return true;
        }

        foreach (var (suffix, seconds) in Units)
        {
            if (!trimmed.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var head = trimmed[..^suffix.Length].Trim();
            if (TryParseNumber(head, out var amount))
            {
                value = TimeSpan.FromSeconds(amount * seconds);
                return true;
            }

            // 「30 分钟」被「钟」之类的尾巴挡住的情况不存在，但数字读不出来就是读不出来，
            // 不要退回去用别的单位再试一次——那会让「abc h」解析成别的东西。
            return false;
        }

        if (TryParseNumber(trimmed, out var bare))
        {
            if (string.IsNullOrWhiteSpace(fallbackUnit))
            {
                return false;
            }

            foreach (var (suffix, seconds) in Units)
            {
                if (fallbackUnit.Trim().Equals(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    value = TimeSpan.FromSeconds(bare * seconds);
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>给人看的写法。审计和界面共用，保证同一个时长到处写法一致。</summary>
    public static string Format(TimeSpan value)
    {
        if (value.TotalSeconds < 1)
        {
            return $"{value.TotalMilliseconds.ToString("0.##", CultureInfo.InvariantCulture)} ms";
        }

        if (value.TotalMinutes < 1)
        {
            return $"{value.TotalSeconds.ToString("0.##", CultureInfo.InvariantCulture)} s";
        }

        if (value.TotalHours < 1)
        {
            return $"{value.TotalMinutes.ToString("0.##", CultureInfo.InvariantCulture)} min";
        }

        if (value.TotalDays < 1)
        {
            return $"{value.TotalHours.ToString("0.##", CultureInfo.InvariantCulture)} h";
        }

        return $"{value.TotalDays.ToString("0.##", CultureInfo.InvariantCulture)} d";
    }

    private static bool TryParseNumber(string text, out double value)
        => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
}
