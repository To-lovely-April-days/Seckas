namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 仪器类别——<b>纯显示用途</b>：图标、色条、仪器库分组。
/// </summary>
/// <remarks>
/// <b>这个枚举不参与任何判断。</b>「谁能做这件事」一律由
/// <c>InstrumentDefinition.Capabilities</c> 回答。
/// 任何一处对它 <c>switch</c> 出行为的代码都是回头路，看见就改掉。
///
/// 为什么这么严：老代码的调度器把整个世界压缩成 <c>ProcessCategory</c> 的六个值——
/// GetPlate / ReturnPlate / Incubate / MultiPlate / Standard / NonPlateProcess，
/// 2136 行调度逻辑的每一处特例判断都建立在这六个值上。
/// 结果是接入一台不属于这六类的设备意味着改调度器，而不是装一个驱动。
/// 我们要的是"任何设备都能以驱动插件接入"，那就不能让设备的种类
/// 出现在调度逻辑的条件里——哪怕只出现一次。
///
/// 留着这个枚举，只是因为界面确实需要把设备分组、给不同的图标和颜色。
/// 那是人看的，不是机器判的。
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
