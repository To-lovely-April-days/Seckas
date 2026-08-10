using System.Globalization;
using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Capabilities;

/// <summary>做不了的是哪一类原因。</summary>
/// <remarks>
/// 调用方需要区分这几类——处置办法完全不同：
/// 「没有这类设备」要去加设备或者改工艺，「有但够不着」只要把参数调回范围内。
///
/// 分类<b>必须是个字段，不能靠在提示文字里找关键词</b>。
/// 靠关键词的话，哪天有人把「不具备」改成「没有」，判断就静默失效了。
/// </remarks>
public enum MismatchKind
{
    /// <summary>这台设备根本没声明这项能力。</summary>
    MissingCapability,

    /// <summary>声明了，但要求的值超出它的范围。</summary>
    OutOfRange,

    /// <summary>动词和能力声明的单位对不上。这是声明写错了，不是设备不行。</summary>
    UnitMismatch,

    /// <summary>范围够，但分度不够细，值会被取整。</summary>
    Resolution
}

/// <summary>一台设备做不了某一步的原因。</summary>
/// <param name="Kind">哪一类原因。界面和上层判断都用它，不要去解析 <paramref name="Reason"/>。</param>
/// <param name="Severity">
/// <see cref="IssueSeverity.Error"/> 表示确实做不了；
/// <see cref="IssueSeverity.Warning"/> 表示能跑但有代价（精度不够之类）。
/// </param>
/// <param name="Reason">哪儿不行。<b>要带上具体数字</b>。</param>
/// <param name="Remedy">怎么办。</param>
public sealed record CapabilityMismatch(
    MismatchKind Kind, IssueSeverity Severity, string Reason, string Remedy);

/// <summary>一台候选设备，以及它做不了这一步的原因（如果有）。</summary>
public sealed record InstrumentCandidate(
    Guid InstrumentId,
    string InstanceName,
    InstrumentDefinition Definition,
    IReadOnlyList<CapabilityMismatch> Mismatches)
{
    /// <summary>可以派给它。</summary>
    public bool IsUsable => Mismatches.All(m => m.Severity != IssueSeverity.Error);

    /// <summary>能跑，但有代价。界面上标一下，别拦人。</summary>
    public bool HasCaveats => IsUsable && Mismatches.Count > 0;
}

/// <summary>
/// 一步活能不能派给一台设备。
/// </summary>
/// <remarks>
/// <b>调度器只认能力，不认类别。</b><see cref="InstrumentCategory"/> 从这一刀起
/// 降级为纯显示用途（图标、色条、分组），任何一处拿它做判断的代码都是回头路。
///
/// 匹配<b>必须能说出为什么不行</b>，而且要带上具体数字。
/// 「没有可用设备」这种提示会让客户的工程师直接打电话给我们；
/// 「循环温控做不了：这一步要 180 °C，它的上限是 150 °C」他自己就能解决。
/// 这正是这个产品要降的那道门槛。
/// </remarks>
public static class CapabilityMatcher
{
    /// <summary>
    /// 评估一台设备能不能承担这一步。
    /// </summary>
    /// <param name="operation">动词。</param>
    /// <param name="arguments">这一步已经代入好的参数值。<b>不接受还带 <c>{变量}</c> 的模板</b>——读不出数字的值会被跳过而不是猜。</param>
    /// <param name="definition">设备型号定义。</param>
    public static IReadOnlyList<CapabilityMismatch> Evaluate(
        ProcessOperation operation,
        IReadOnlyDictionary<string, string> arguments,
        InstrumentDefinition definition)
    {
        var mismatches = new List<CapabilityMismatch>();

        if (operation.IsWorkflow)
        {
            // 不绑定硬件的流程控制步骤。任何设备都"能"做，因为它根本不需要设备。
            return mismatches;
        }

        var grants = operation.RequiredCapabilities
            .Select(required => (
                Required: required,
                Grant: definition.Capabilities.FirstOrDefault(
                    c => string.Equals(c.CapabilityId, required, StringComparison.Ordinal))))
            .ToList();

        // <b>缺的一次全说出来，不是报第一条就走。</b>差两项能力的设备，
        // 逐条报会让人换一台补上第一项、再回来发现还差第二项。
        if (grants.Where(g => g.Grant is null).Select(g => g.Required).ToList() is { Count: > 0 } missing)
        {
            mismatches.Add(new CapabilityMismatch(
                MismatchKind.MissingCapability,
                IssueSeverity.Error,
                $"「{definition.DisplayName}」不具备「{operation.DisplayName}」需要的能力"
                    + $"（缺 {string.Join("、", missing)}；这一步要 {operation.DescribeCapabilities()}）",
                $"换一台声明了 {string.Join("、", missing)} 的设备，或者让驱动补上这些能力声明"));

            return mismatches;
        }

        // 限值逐项查。同一项参数可能被好几项能力各自设限——
        // 都要过，取最严的那个不是我们的事，是"每一条都不能违反"。
        foreach (var (_, grant) in grants)
        {
            foreach (var parameter in operation.Parameters)
            {
                if (grant!.Find(parameter.Key) is not { } limit)
                {
                    // 设备没对这一项设限，就是不设限。不报——
                    // 把"没声明"当成"不支持"会让绝大多数设备匹配不上。
                    continue;
                }

                CheckUnit(parameter, limit, definition, mismatches);
                CheckValue(parameter, limit, arguments, definition, mismatches);
            }
        }

        return mismatches;
    }

    /// <summary>
    /// 单位对不上一律判不通过，不换算也不硬比。
    /// </summary>
    /// <remarks>
    /// 拿 5 g 去和 5 mL 比大小，比出来的结果是没有意义的，
    /// 而且"没有意义"会伪装成"通过"。宁可在这里挡住，
    /// 让人回去把动词或者能力声明的单位改对。
    ///
    /// 真要做单位换算，得先有密度——那是物料库的事，不是这一层的事。
    /// </remarks>
    private static void CheckUnit(
        OperationParameter parameter,
        CapabilityLimit limit,
        InstrumentDefinition definition,
        List<CapabilityMismatch> mismatches)
    {
        if (string.IsNullOrWhiteSpace(parameter.Unit) || string.IsNullOrWhiteSpace(limit.Unit))
        {
            return;
        }

        if (string.Equals(parameter.Unit.Trim(), limit.Unit.Trim(), StringComparison.Ordinal))
        {
            return;
        }

        mismatches.Add(new CapabilityMismatch(
            MismatchKind.UnitMismatch,
            IssueSeverity.Error,
            $"「{definition.DisplayName}」声明的「{parameter.DisplayName}」单位是 {limit.Unit}，"
            + $"而这个动词要求 {parameter.Unit}",
            "这是声明写错了，不是设备不行。改动词的参数单位，或者改设备的能力声明——"
            + "两个单位之间不做自动换算，换算需要密度这类物料信息"));
    }

    private static void CheckValue(
        OperationParameter parameter,
        CapabilityLimit limit,
        IReadOnlyDictionary<string, string> arguments,
        InstrumentDefinition definition,
        List<CapabilityMismatch> mismatches)
    {
        if (!arguments.TryGetValue(parameter.Key, out var raw) || string.IsNullOrWhiteSpace(raw))
        {
            return;
        }

        if (!TryNumber(raw, out var value))
        {
            // 读不出数字就不判。可能是还没代入的模板，也可能是带单位的写法。
            // 猜一个数去判，判错了比不判更糟。
            return;
        }

        if (!limit.Covers(value))
        {
            mismatches.Add(new CapabilityMismatch(
                MismatchKind.OutOfRange,
                IssueSeverity.Error,
                $"「{definition.DisplayName}」的{parameter.DisplayName}范围是 {limit.DescribeRange()}，"
                + $"这一步要 {Text(value)}{Suffix(parameter.Unit)}",
                "换一台范围够的设备，或者把这一步的参数改到范围内"));

            return;
        }

        if (limit.Resolution is { } step && step > 0 && !IsOnGrid(value, step))
        {
            mismatches.Add(new CapabilityMismatch(
                MismatchKind.Resolution,
                IssueSeverity.Warning,
                $"「{definition.DisplayName}」的{parameter.DisplayName}最小分度是 {Text(step)}"
                + $"{Suffix(limit.Unit)}，{Text(value)} 会被取整",
                "能跑，但实际值和写的不完全一样。要求精确的话换一台分度更细的设备"));
        }
    }

    /// <summary>
    /// 值落在分度格点上。
    /// </summary>
    /// <remarks>
    /// 浮点取模会在 0.1 这类步长上得到 0.09999999999999964，
    /// 所以比较的是"到最近格点的距离"，而不是余数是否为零。
    /// 容差取步长的千分之一：比浮点噪声大得多，比任何真实的偏离小得多。
    /// </remarks>
    private static bool IsOnGrid(double value, double step)
    {
        var steps = Math.Round(value / step);
        return Math.Abs(value - steps * step) <= step / 1000;
    }

    private static bool TryNumber(string text, out double value)
        => double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    private static string Suffix(string? unit)
        => string.IsNullOrWhiteSpace(unit) ? string.Empty : " " + unit;

    private static string Text(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
