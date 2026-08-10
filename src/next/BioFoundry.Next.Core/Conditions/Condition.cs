namespace BioFoundry.Next.Core.Conditions;

/// <summary>几项判据之间怎么连。</summary>
/// <remarks>
/// <b>只有「且」和「或」，没有括号。</b>化学里的判据基本到两三项为止——
/// 「内温 ≤ 25 且 压力 ≤ 1.2」「转化率 ≥ 95 或 已用时长 ≥ 6 h」。
/// 上括号就要做表达式树、优先级、括号编辑器，而门槛会跟着重新升上去，
/// 那和这个产品要解决的问题方向正好相反。
/// 真需要更复杂的判据，用嵌套的条件分支表达——那反而看得更清楚。
/// </remarks>
public enum ConditionJoin
{
    /// <summary>每一项都要满足。</summary>
    All,

    /// <summary>任意一项满足即可。</summary>
    Any
}

/// <summary>一项判据怎么比。</summary>
public enum ConditionComparison
{
    /// <summary>≥</summary>
    AtLeast,

    /// <summary>≤</summary>
    AtMost,

    /// <summary>=</summary>
    EqualTo,

    /// <summary>≠</summary>
    NotEqualTo,

    /// <summary>在 a ~ b 之间（含端点）。</summary>
    Between,

    /// <summary>在 a ~ b 之外。</summary>
    Outside
}

/// <summary>
/// 一项判据：某个量 和 某个值 怎么比。
/// </summary>
/// <param name="QuantityName">量的<b>显示名</b>，不是 Id。存的就是给人读的那句话。</param>
/// <param name="Comparison">比较方式。</param>
/// <param name="Value">比较的值。可以是数，也可以是 <c>{变量}</c>。</param>
/// <param name="SecondValue">区间的另一端。只有 Between / Outside 用得上。</param>
public sealed record ConditionTerm(
    string QuantityName,
    ConditionComparison Comparison,
    string Value,
    string? SecondValue = null)
{
    public bool NeedsSecondValue
        => Comparison is ConditionComparison.Between or ConditionComparison.Outside;
}

/// <summary>
/// 一条判据表达式。
/// </summary>
/// <remarks>
/// <b>这不是给求值器用的，是给编辑器和校验器用的。</b>
/// 真正的判断发生在运行层——那一层还没接进来，条件最终仍要交给驱动去解释。
/// 但"能不能在编辑期就把这句话拆开看懂"决定了三件事能不能做：
/// 单位对不对、台面上有没有设备能报这个量、参数列里能不能结构化地显示出来。
/// 这三件事正是让客户的工程师敢自己改条件的前提。
/// </remarks>
public sealed record Condition(ConditionJoin Join, IReadOnlyList<ConditionTerm> Terms)
{
    public static readonly Condition Empty = new(ConditionJoin.All, Array.Empty<ConditionTerm>());

    public bool IsEmpty => Terms.Count == 0;
}
