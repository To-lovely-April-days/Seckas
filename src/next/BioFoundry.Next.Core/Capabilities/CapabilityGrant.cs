using System.Globalization;

namespace BioFoundry.Next.Core.Capabilities;

/// <summary>
/// 一项能力在某个参数上的限值。
/// </summary>
/// <remarks>
/// <b>「能加热」不是一个有用的声明，「能在 −40 ~ 200 °C 之间控温，分辨率 0.1 °C」才是。</b>
///
/// 没有限值的话，调度器只能在"类别对得上"这个层面派活，
/// 结果是把 180 °C 的保温派给一台上限 150 °C 的循环浴——
/// 匹配阶段看起来成功，真跑起来才失败。黑灯运行里没有人在旁边发现这件事。
/// </remarks>
/// <param name="ParameterKey">对应 <c>OperationParameter.Key</c>，例如 <c>温度</c>。</param>
/// <param name="Minimum">下限。null 表示这一端不设限。</param>
/// <param name="Maximum">上限。</param>
/// <param name="Unit">
/// 单位。<b>要和动词声明的单位一致</b>，不一致时匹配器直接判不通过而不是硬比数字——
/// 拿 5 g 去和 5 mL 比大小，比出来的结果是没有意义的。
/// </param>
/// <param name="Resolution">最小分度。填了之后，要求比它更精细的值会被报出来。</param>
public sealed record CapabilityLimit(
    string ParameterKey,
    double? Minimum = null,
    double? Maximum = null,
    string? Unit = null,
    double? Resolution = null)
{
    /// <summary>这个值在范围内。</summary>
    public bool Covers(double value)
        => (Minimum is not { } min || value >= min)
           && (Maximum is not { } max || value <= max);

    /// <summary>给人看的范围，例如 <c>−40 ~ 200 °C</c>。</summary>
    public string DescribeRange()
    {
        var unit = string.IsNullOrWhiteSpace(Unit) ? string.Empty : " " + Unit;

        return (Minimum, Maximum) switch
        {
            ({ } min, { } max) => $"{Text(min)} ~ {Text(max)}{unit}",
            ({ } min, null) => $"不低于 {Text(min)}{unit}",
            (null, { } max) => $"不高于 {Text(max)}{unit}",
            _ => "无限制"
        };
    }

    private static string Text(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}

/// <summary>
/// 一台设备声明"我能做这件事"。
/// </summary>
/// <remarks>
/// 目前由内置目录或 <c>instruments.json</c> 声明。真实来源应当是驱动程序集：
/// 驱动最清楚自己接的那台硬件能到多少度、能推多慢。
/// 驱动层还原之后换来源，这个类型不用变。
/// </remarks>
/// <param name="CapabilityId">能力标识。见 <see cref="CapabilityIds"/>，但不限于那些。</param>
/// <param name="Limits">各参数的限值。空表示不设限——<b>那是个强声明，要有把握再这么写。</b></param>
/// <param name="Concurrency">
/// 同时能承担几份活。
/// </param>
/// <param name="Note">给人看的补充说明，例如"低于 −20 °C 需要外接冷阱"。</param>
/// <param name="ZoneGroupId">
/// 这项能力按<b>位</b>提供时，是哪一组位。
/// </param>
public sealed record CapabilityGrant(
    string CapabilityId,
    IReadOnlyList<CapabilityLimit>? Limits = null,
    int Concurrency = 1,
    string? Note = null,
    string? ZoneGroupId = null,
    IReadOnlyDictionary<string, string>? Spec = null)
{
    /// <summary>
    /// 驱动自己对这项能力的描述。<b>只给人看，不参与任何判断。</b>
    /// </summary>
    /// <remarks>
    /// 「检测器 DAD」「探头 DiComp ATR」「条码 2D 码识别」——
    /// 这类话对选设备的人很有用，但机器拿它做不了任何比较。
    ///
    /// 和 <see cref="Limits"/> 分开是要紧的：<b>混在一起，
    /// 校验器迟早会去解析「支持」这种词，然后要么当成 0、要么当成通过。</b>
    /// 一格放能比大小的数，一格放话，谁也别装成谁。
    /// </remarks>
    public IReadOnlyDictionary<string, string> Specification { get; }
        = Spec ?? new Dictionary<string, string>();

    /// <summary>各参数的限值。构造时给 null 也能安全遍历。</summary>
    public IReadOnlyList<CapabilityLimit> Bounds => Limits ?? Array.Empty<CapabilityLimit>();

    public CapabilityLimit? Find(string parameterKey)
        => Bounds.FirstOrDefault(l => string.Equals(l.ParameterKey, parameterKey, StringComparison.Ordinal));

    /// <summary>
    /// 能并行承担多份活。
    /// </summary>
    /// <remarks>
    /// 八位平行反应块能同时跑 8 份，一台旋蒸只能 1 份。
    /// 这个数直接决定排程能压多紧：把 8 当成 1，八个批次会被排成串行，
    /// 一天的活跑成一周。反过来把 1 当成 8 更糟——排出来的计划根本跑不了。
    ///
    /// <b>声明了 <see cref="ZoneGroupId"/> 的，真正的并发数以位组里的位子数为准</b>
    /// （见 <c>InstrumentDefinition.ConcurrencyOf</c>）。<see cref="Concurrency"/>
    /// 这个字段只在没有位组时才是唯一真相。
    /// </remarks>
    public bool IsParallel => Concurrency > 1 || ZoneGroupId is not null;
}
