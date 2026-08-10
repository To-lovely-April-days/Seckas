using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Conditions;

/// <summary>这个量是从哪儿来的。决定它<b>什么时候才有值</b>。</summary>
/// <remarks>
/// 三种来源在调度上完全不同，混在一起会让"这个条件现在能不能判"没有答案：
/// 传感器随时可读；分析结果要先跑一步分析动作，没跑过就没有值；
/// 累计量是调度器自己记的账，任何时候都知道，也不需要任何设备。
/// </remarks>
public enum QuantitySource
{
    /// <summary>传感器实时读数。内温、压力、转速。</summary>
    Sensor,

    /// <summary>分析得到的结果。转化率、纯度、含水量。要先有一步「在线分析」或「分液取样」。</summary>
    Analysis,

    /// <summary>调度器自己记的账。已用时长、已重复轮数、已加入量。不需要任何设备。</summary>
    Tally
}

/// <summary>
/// 一个可以拿来做判据的量。
/// </summary>
/// <remarks>
/// <b>和「能力」是同一套思路</b>：条件里写的是"内温"这个跨厂商稳定的量，
/// 不是某台温控器的某个寄存器名。哪台设备能报这个量，由
/// <see cref="RequiredCapability"/> 去问能力表——和动词找设备走的是同一条路。
///
/// <b>为什么不让条件继续当自由文本。</b>自由文本里，
/// 「内温 ≤ 25」和「内温&lt;=25℃」和「T_in &lt; 25」是三个不同的字符串，
/// 软件一个都看不懂：查不了单位、查不了台面上有没有设备能报这个量、
/// 参数列里也只能原样把那句话印出来。而这三件事恰恰是
/// "让客户的工程师自己敢改"最需要的三件事。
///
/// 目录现在是写死的。真实来源应当是驱动声明"我能报这些量"，
/// 那时换掉 <see cref="IQuantityCatalog"/> 的实现即可，这个类型不用变。
/// </remarks>
/// <param name="Id">稳定标识，形如 <c>reactor.temperature</c>。写进方法文件，不要改。</param>
/// <param name="DisplayName">条件里显示的名字。<b>不能含有比较符和「且」「或」</b>——条件的存储形式就是给人读的那句话，含了就切不开。</param>
/// <param name="Unit">单位。空表示无量纲（pH、转化率用 % 的除外）。</param>
/// <param name="Kind">值类型，决定右边填什么控件。</param>
/// <param name="Source">什么时候才有值。</param>
/// <param name="RequiredCapability">哪台设备能报它。<c>null</c> 表示不需要设备（累计量）。</param>
/// <param name="Note">给编方法的人的一句提醒。</param>
public sealed record Quantity(
    string Id,
    string DisplayName,
    string? Unit,
    ValueKind Kind,
    QuantitySource Source,
    string? RequiredCapability,
    string? Note = null);
