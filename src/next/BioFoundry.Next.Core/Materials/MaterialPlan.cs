namespace BioFoundry.Next.Core.Materials;

/// <summary>
/// 一种料在这一批里要用掉多少。
/// </summary>
/// <param name="Material">料的名字，就是步骤里填的那个。</param>
/// <param name="Unit">单位。<b>按单位分开，不合并</b>。</param>
/// <param name="Amount">总量。</param>
/// <param name="Steps">来自多少步。</param>
public sealed record MaterialDemand(string Material, string Unit, double Amount, int Steps)
{
    /// <summary>「甲苯 20.00 mL」。</summary>
    public string Describe() => $"{Material} {Amount:F2} {Unit}".TrimEnd();
}

/// <summary>
/// 这一批的物料需求。
/// </summary>
/// <remarks>
/// <b>只回答"要用掉多少"，不回答"够不够"。</b>库存是全实验室共享的事实，
/// 不属于某一份方法文件——真实来源应当是 LIMS 或者一张库存表。
/// 在那之前，这里给出的是需求，界面上要明说库存还没接上。
///
/// 摆一张写死库存的卡比空着更糟：黑灯场景下，一个看起来像真的用量对照表
/// 会被真的拿去备料，而备错料的后果是半夜停在半路上。
/// </remarks>
/// <param name="Items">按用量从多到少。</param>
/// <param name="StepsWithoutAmount">有料名但用量填不出数的步骤数。</param>
/// <param name="SkippedOperations">
/// 认得出用了料、但算不出用量的动词。<b>要说出来</b>——
/// 一份流动化学的方法如果整批都靠泵送，这张表会几乎是空的，
/// 而空表看起来像"不用料"。
/// </param>
public sealed record MaterialPlan(
    IReadOnlyList<MaterialDemand> Items,
    int StepsWithoutAmount,
    IReadOnlyList<string> SkippedOperations)
{
    public static MaterialPlan Empty { get; } =
        new(Array.Empty<MaterialDemand>(), 0, Array.Empty<string>());

    public bool IsEmpty => Items.Count == 0;

    /// <summary>同一种料出现了两种单位。加不到一起，界面上要提一句。</summary>
    public IReadOnlyList<string> MixedUnits => Items
        .GroupBy(i => i.Material, StringComparer.Ordinal)
        .Where(g => g.Select(i => i.Unit).Distinct(StringComparer.Ordinal).Count() > 1)
        .Select(g => g.Key)
        .ToList();
}
