namespace BioFoundry.Next.Core.Scheduling;

/// <summary>
/// 某一项能力上的负载。
/// </summary>
/// <param name="CapabilityId">哪项能力。</param>
/// <param name="Busy">这项能力上所有步骤的时长之和。</param>
/// <param name="Capacity">台面上这项能力的并发数总和。</param>
/// <param name="Steps">压在这项能力上的步骤数。</param>
public sealed record CapabilityLoad(string CapabilityId, TimeSpan Busy, int Capacity, int Steps)
{
    /// <summary>
    /// 光看这一项，整批最快也要这么久。
    /// </summary>
    /// <remarks>
    /// 活总量除以能同时干几件。这是<b>下限</b>，不是预测——
    /// 真跑起来还有顺序约束、切换开销、等人放行。
    /// </remarks>
    public TimeSpan Floor => Capacity > 0 ? Busy / Capacity : Busy;

    /// <summary>在给定总时长里，这项能力有多满。1 表示一刻不停。</summary>
    public double Utilisation(TimeSpan total)
    {
        if (total <= TimeSpan.Zero || Capacity <= 0)
        {
            return 0;
        }

        return Math.Clamp(Busy.TotalSeconds / (total.TotalSeconds * Capacity), 0, 1);
    }
}

/// <summary>
/// 一批活要跑多久的估算。
/// </summary>
/// <remarks>
/// <b>这是估算，不是排程。</b>真正的排程要跑一遍搜索，考虑顺序约束、
/// 设备切换、等人放行、以及"这一步必须紧接上一步"这类时序容差。
/// 这里只回答一个便宜的问题：<b>再理想也快不过多久</b>。
///
/// 之所以值得单独算：批次页上那张「排程预估」卡要在用户改参数的当口
/// 立刻给出反馈——加两个反应位、把保温从 30 分钟改成 60 分钟，
/// 时间大概往哪个方向走。为这件事跑一遍完整搜索太贵，而且贵还不准：
/// 那时候设备还没定下来。
///
/// <b>并行时长是下限，界面上必须说清楚这一点。</b>把下限当预测报给用户，
/// 他会按这个数排今晚的活，然后半夜发现没跑完——而"软件说三小时"
/// 这句话会比真实的延误更伤信任。
/// </remarks>
/// <param name="Sequences">几条工序（= 几个反应位）。</param>
/// <param name="Steps">一共多少步。</param>
/// <param name="StepsWithoutDuration">其中多少步没写时长。这些步按 0 算。</param>
/// <param name="Serial">全部串起来跑要多久。</param>
/// <param name="Parallel">并行下的<b>下限</b>。</param>
/// <param name="LongestSequence">最长的那条工序。一条工序内部只能串行，所以它是硬下限。</param>
/// <param name="Loads">各项能力的负载，按吃紧程度排。</param>
public sealed record ScheduleEstimate(
    int Sequences,
    int Steps,
    int StepsWithoutDuration,
    TimeSpan Serial,
    TimeSpan Parallel,
    TimeSpan LongestSequence,
    IReadOnlyList<CapabilityLoad> Loads)
{
    public static ScheduleEstimate Empty { get; } = new(
        0, 0, 0, TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero, Array.Empty<CapabilityLoad>());

    /// <summary>并行比串行快多少倍。</summary>
    public double Compression => Parallel > TimeSpan.Zero
        ? Serial.TotalSeconds / Parallel.TotalSeconds
        : 1;

    /// <summary>
    /// 卡住整批的那一项。
    /// </summary>
    /// <remarks>
    /// 只有当某项能力的下限<b>确实高于</b>单条工序的长度时才算瓶颈。
    /// 否则卡住整批的是工序本身的长度（一条工序内部只能串着跑），
    /// 那时候再指着某台设备说"它是瓶颈"，会把人引去换一台没用的设备。
    /// </remarks>
    public CapabilityLoad? Bottleneck
        => Loads.FirstOrDefault(l => l.Floor > LongestSequence);

    /// <summary>估算里有没有按 0 算掉的步骤。有的话界面要说一句。</summary>
    public bool HasUnknownDurations => StepsWithoutDuration > 0;
}
