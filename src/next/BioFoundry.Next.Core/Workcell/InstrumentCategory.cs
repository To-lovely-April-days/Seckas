namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 仪器类别——这台硬件是干什么的。
/// </summary>
/// <remarks>
/// <b>类别回答"这是什么设备"，不回答"它能做什么工序"。</b>
/// 后者是 <c>ProcessOperation</c> 的职责。分开是因为一台设备常常能做多件事
/// （带温控的反应位既能加热也能制冷也能保温），把工序塞进类别里会立刻爆炸。
///
/// 这一版从生物板处理（揭膜/封膜/读板/孵箱）整体换成化学合成。
/// 老代码的调度器把整个世界压缩成 <c>ProcessCategory</c> 的六个值——
/// GetPlate / ReturnPlate / Incubate / MultiPlate / Standard / NonPlateProcess，
/// 2136 行调度逻辑的每一处特例判断都建立在这六个值上。那是"板中心"最深的地方，
/// 比界面深得多，所以要换就得从这一层换起。
///
/// 批式与流动两套硬件都在这里，用 <see cref="IsFlowOnly"/> 区分。
/// </remarks>
public enum InstrumentCategory
{
    /// <summary>其他/未分类。</summary>
    Misc,

    // ==================== 批式 ====================

    /// <summary>反应位。带搅拌与温控的反应容器工位，批式合成的主体。</summary>
    Reactor,

    /// <summary>温控单元。循环浴、加热套、冷阱这类给反应位供冷热的回路。</summary>
    Thermal,

    /// <summary>加料。注射泵、蠕动泵、固体加样器——负责"把多少料以多快速度送进去"。</summary>
    Dosing,

    /// <summary>称量。天平、重量法加料的计量端。</summary>
    Balance,

    /// <summary>过滤与相分离。</summary>
    Filtration,

    /// <summary>蒸发浓缩。旋蒸、氮吹、离心浓缩。</summary>
    Evaporation,

    // ==================== 流动 ====================

    /// <summary>输液泵。流动化学的驱动端，给出流量与压力。</summary>
    FlowPump,

    /// <summary>流动反应器。盘管、微通道、填充床。</summary>
    FlowReactor,

    /// <summary>背压阀。维持流路压力，决定溶剂能否过热运行。</summary>
    BackPressure,

    /// <summary>切换阀 / 进样阀。决定流路走向。</summary>
    Valve,

    // ==================== 两者共用 ====================

    /// <summary>物料存储。试剂瓶架、样品架、料仓。</summary>
    Storage,

    /// <summary>在线或离线分析。HPLC、GC、NMR、IR、拉曼。</summary>
    Analytical,

    /// <summary>机械臂 / 搬运。移动容器、换瓶、上下样。</summary>
    Robot,

    /// <summary>液体转移。移液、取样、淬灭——与 <see cref="Dosing"/> 的区别是它按体积一次性转移，不控速率。</summary>
    LiquidTransfer
}

/// <summary>类别的辅助判断。</summary>
public static class InstrumentCategoryExtensions
{
    /// <summary>只在流动化学里出现的硬件。批式方法的仪器库里不该列出来。</summary>
    public static bool IsFlowOnly(this InstrumentCategory category) => category
        is InstrumentCategory.FlowPump
        or InstrumentCategory.FlowReactor
        or InstrumentCategory.BackPressure;

    /// <summary>
    /// 这类设备的动作可能长时间持续并带设定值轨迹（升温曲线、滴加速率）。
    /// </summary>
    /// <remarks>
    /// 调度器要用它区分"这一步几秒钟就完了"和"这一步会占着这台设备两小时"。
    /// 老调度器只有 Incubate 一个长时程类别，化学里长时程才是常态。
    /// </remarks>
    public static bool RunsLong(this InstrumentCategory category) => category
        is InstrumentCategory.Reactor
        or InstrumentCategory.Thermal
        or InstrumentCategory.Dosing
        or InstrumentCategory.FlowPump
        or InstrumentCategory.FlowReactor
        or InstrumentCategory.Evaporation;
}
