using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Conditions;

/// <summary>可以拿来做判据的量。</summary>
public interface IQuantityCatalog
{
    IReadOnlyList<Quantity> All { get; }

    Quantity? Find(string id);

    /// <summary>按显示名找。条件的存储形式是给人读的那句话，读回来时要靠名字认。</summary>
    Quantity? FindByName(string displayName);
}

/// <summary>
/// 内置的量目录。
/// </summary>
/// <remarks>
/// 收录标准和动词目录一致：<b>能对应到化学人嘴里一句话的量</b>。
/// 「内温到了没」「压力有没有超」「洗到中性没有」——这些是真判据。
/// 凑数的、听起来专业但说不清什么时候用的，一律不收：
/// 编出来的量会让人以为设备能报，跑起来才发现没有。
///
/// 三种来源分开列，是因为它们在调度上的性质完全不同——
/// 累计量任何时候都知道且不占设备，传感器量要台面上有对应能力，
/// 分析量还得先跑过一步分析。运行前检查按这一位给出不同的说法。
/// </remarks>
public sealed class BuiltInQuantityCatalog : IQuantityCatalog
{
    private static readonly Quantity[] Everything =
    [
        // ==================== 传感器：随时可读 ====================
        new("reactor.temperature", "内温", "°C", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.ThermalRead,
            "反应液本身的温度。和夹套温度差得可能很远，放热反应尤其"),

        new("reactor.jacket-temperature", "夹套温度", "°C", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.ThermalRead),

        new("reactor.pressure", "压力", "bar", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.BackPressure,
            "带压体系的安全判据。常压反应用不上"),

        new("reactor.stir-speed", "搅拌转速", "rpm", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.AgitationSetSpeed),

        new("reactor.torque", "搅拌扭矩", "N·cm", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.AgitationSetSpeed,
            "黏度的间接指示。析晶、结块会让它先涨起来"),

        new("reactor.ph", "pH", null, ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.AnalysisMeasure,
            "洗到中性、调 pH 这类判据用它"),

        new("reactor.level", "液位", "mm", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.LiquidTransfer),

        new("reactor.turbidity", "浊度", "NTU", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.AnalysisMeasure,
            "看有没有析出、有没有溶清"),

        new("balance.weight", "重量", "g", ValueKind.Number,
            QuantitySource.Sensor, CapabilityIds.SolidWeigh),

        // ==================== 分析：要先跑一步分析 ====================
        new("analysis.conversion", "转化率", "%", ValueKind.Number,
            QuantitySource.Analysis, CapabilityIds.AnalysisMeasure,
            "要先有一步「在线分析」或「分液取样」。没跑过分析，这个量没有值"),

        new("analysis.purity", "纯度", "%", ValueKind.Number,
            QuantitySource.Analysis, CapabilityIds.AnalysisMeasure),

        new("analysis.water", "含水量", "ppm", ValueKind.Number,
            QuantitySource.Analysis, CapabilityIds.AnalysisMeasure,
            "无水操作的放行判据。卡氏水分仪一类"),

        new("analysis.assay", "含量", "%", ValueKind.Number,
            QuantitySource.Analysis, CapabilityIds.AnalysisMeasure),

        // ==================== 累计：调度器自己知道，不占设备 ====================
        new("tally.elapsed", "已用时长", "min", ValueKind.Duration,
            QuantitySource.Tally, null,
            "这一步已经跑了多久。任何台面上都能判，不需要设备"),

        new("tally.rounds", "已重复轮数", "轮", ValueKind.Number,
            QuantitySource.Tally, null,
            "在「重复」块里才有意义"),

        new("tally.dosed", "已加入量", "mL", ValueKind.Number,
            QuantitySource.Tally, null,
            "本条工序累计加进去的体积")
    ];

    private static readonly Dictionary<string, Quantity> ById =
        Everything.ToDictionary(q => q.Id, StringComparer.Ordinal);

    private static readonly Dictionary<string, Quantity> ByName =
        Everything.ToDictionary(q => q.DisplayName, StringComparer.Ordinal);

    public IReadOnlyList<Quantity> All => Everything;

    public Quantity? Find(string id) => ById.GetValueOrDefault(id);

    public Quantity? FindByName(string displayName) => ByName.GetValueOrDefault(displayName);
}
