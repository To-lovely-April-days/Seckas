namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 一步的时序约束等级。
/// </summary>
/// <remarks>
/// <b>这是从板调度转到化学合成时，语义反转最彻底的一处。</b>
///
/// GBG 里时间是**优化目标**：<c>HoldDurationRange</c> 给调度器一个弹性区间，
/// 调度器在区间内找最优排布，超出区间的后果是吞吐下降——代价是时间。
///
/// 化学里时间常常是**化学约束**：「0°C 下 30 分钟内滴加完」超时的后果不是慢一点，
/// 而是副反应、批次报废，或者放热失控。代价是物料和安全。
///
/// 两类失败不能用同一个类型表达，否则调度器无从知道哪些可以挪、哪些不能碰。
/// </remarks>
public enum TimingTolerance
{
    /// <summary>
    /// 可以随调度器安排。等价于 GBG 的默认行为。
    /// </summary>
    /// <remarks>
    /// 只适用于化学上确实不敏感的步骤（取样、称量、转移这类）。
    /// <b>拿不准就不要选这个。</b>默认值刻意不是它。
    /// </remarks>
    Flexible,

    /// <summary>
    /// 有上下限，超了要报警并记录，但批次还能救。
    /// </summary>
    /// <remarks>
    /// 典型是「搅拌 2 小时（1.5~3 小时可接受）」。
    /// 调度器应当尽量满足；确实满足不了时，报警让人决定，不要自作主张。
    /// </remarks>
    Bounded,

    /// <summary>
    /// 硬约束。排不进去就<b>不许开始这个批次</b>。
    /// </summary>
    /// <remarks>
    /// 化学里没有"事后补救"这一说：反应中的容器不能像板子那样挪去暂存位等资源。
    /// 所以这一级必须在**运行开始前**就完成资源预留与可行性验证，
    /// 而不是像 GBG 那样边跑边试探、卡住了再找恢复仪器。
    ///
    /// 这条决定了整个调度架构从"检测-恢复"转向"预留-验证"。
    /// </remarks>
    Critical
}

/// <summary>
/// 一步的时序要求。
/// </summary>
/// <param name="Target">目标时长。null 表示这一步不由时间决定（比如加完料就算完）。</param>
/// <param name="Minimum">下限。早于它完成也算偏离——反应需要足够时间。</param>
/// <param name="Maximum">上限。</param>
/// <param name="Tolerance">超限的后果等级。</param>
public readonly record struct StepTiming(
    TimeSpan? Target,
    TimeSpan? Minimum,
    TimeSpan? Maximum,
    TimingTolerance Tolerance)
{
    /// <summary>
    /// 没有明确时序要求。
    /// </summary>
    /// <remarks>
    /// 注意容差取 <see cref="TimingTolerance.Bounded"/> 而不是 Flexible：
    /// 新加的步骤在没人明确说"这一步随便挪"之前，都按"挪了要报警"对待。
    /// 默认宽松会让危险的步骤悄悄被调度器搬走。
    /// </remarks>
    public static StepTiming Unspecified => new(null, null, null, TimingTolerance.Bounded);

    /// <summary>硬时序。排不进去就不许开跑。</summary>
    public static StepTiming Critical(TimeSpan target, TimeSpan? minimum = null, TimeSpan? maximum = null)
        => new(target, minimum, maximum, TimingTolerance.Critical);

    /// <summary>这一步是否给出了可用于排程的时长。</summary>
    public bool HasDuration => Target is { } target && target > TimeSpan.Zero;

    /// <summary>调度器必须为它预留资源，不能靠事后恢复。</summary>
    public bool RequiresReservation => Tolerance == TimingTolerance.Critical;

    /// <summary>给定的实际时长是否越限。</summary>
    public bool IsOutOfBounds(TimeSpan actual)
        => (Minimum is { } min && actual < min) || (Maximum is { } max && actual > max);
}
