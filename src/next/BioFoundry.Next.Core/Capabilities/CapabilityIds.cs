namespace BioFoundry.Next.Core.Capabilities;

/// <summary>
/// 内置动词与内置设备之间约定的能力标识。
/// </summary>
/// <remarks>
/// <b>能力是开放字符串，不是枚举。</b>这是"任何设备都能以驱动插件接入"
/// 在模型上的落点：新驱动可以声明我们从没听说过的能力（<c>acme.microwave</c>、
/// <c>acme.sonication</c>），配方里引用它，调度器照样能匹配——
/// 不需要我们发一个新版本去往枚举里加一个值。
///
/// 老代码走到了反面：整个调度世界被压进 <c>ProcessCategory</c> 的六个值，
/// 2136 行调度逻辑的每一处特例都建立在那六个值上。接入一台不属于这六类的设备，
/// 意味着改调度器。那不是插件架构。
///
/// 这里的常量只是<b>内置那一套</b>的约定名，为的是让内置动词和内置设备
/// 不至于因为打错一个字而对不上——那种错是安静的，跑起来才发现"没有设备能做这一步"。
/// 常量不是白名单：<see cref="CapabilityGrant.CapabilityId"/> 接受任何字符串。
///
/// 命名沿用动词 Id 的风格：小写、点分、从粗到细。
/// <c>dose.liquid.rate</c> 比 <c>dose.liquid</c> 更细——能控速的泵一定也能一次性加，
/// 但反过来不成立。<b>粒度要按"设备之间的真实差别"切</b>，
/// 不按"听起来该分开"切：切细了匹配不上，切粗了匹配上了跑不了。
/// </remarks>
public static class CapabilityIds
{
    // ==================== 反应位 ====================

    /// <summary>搅拌。</summary>
    public const string Stir = "stir";

    /// <summary>建立并维持惰性气氛。</summary>
    public const string InertAtmosphere = "atmosphere.inert";

    /// <summary>回流。需要冷凝端，不是所有带温控的位子都有。</summary>
    public const string Reflux = "reflux";

    // ==================== 温控 ====================

    /// <summary>控温。升降温与保温都靠它，限值给出可达温区。</summary>
    public const string ThermalControl = "thermal.control";

    // ==================== 加料 ====================

    /// <summary>一次性加液。</summary>
    public const string DoseLiquid = "dose.liquid";

    /// <summary>
    /// 控速加液。滴加与淬灭要求它。
    /// </summary>
    /// <remarks>
    /// 和 <see cref="DoseLiquid"/> 分开，是因为这是设备之间的真实差别：
    /// 一个能"倒进去"的泵未必能"以 0.2 mL/min 稳定滴 30 分钟"。
    /// 合成一个能力的话，调度器会把放热滴加派给一台做不到的泵，
    /// 而这件事要到真跑起来才暴露——黑灯场景下那已经太晚了。
    /// </remarks>
    public const string DoseLiquidRate = "dose.liquid.rate";

    /// <summary>加固体。和加液是两套机构，限值的单位也不同（g 而不是 mL）。</summary>
    public const string DoseSolid = "dose.solid";

    // ==================== 后处理与计量 ====================

    /// <summary>称量。</summary>
    public const string Weigh = "weigh";

    /// <summary>过滤。</summary>
    public const string Filter = "filter";

    /// <summary>蒸发浓缩。</summary>
    public const string Evaporate = "evaporate";

    // ==================== 流动 ====================

    /// <summary>按流量输送物料。</summary>
    public const string FlowPump = "flow.pump";

    /// <summary>提供受控温度的停留体积。</summary>
    public const string FlowReside = "flow.reside";

    /// <summary>维持流路背压。</summary>
    public const string BackPressure = "flow.backpressure";

    /// <summary>切换流路通道。</summary>
    public const string FlowSwitch = "flow.switch";

    // ==================== 共用 ====================

    /// <summary>存放容器与试剂。</summary>
    public const string Store = "store";

    /// <summary>按体积转移液体。</summary>
    public const string TransferLiquid = "transfer.liquid";

    /// <summary>分析。</summary>
    public const string Analyze = "analyze";

    /// <summary>
    /// 在工位之间搬运。
    /// </summary>
    /// <remarks>
    /// 目前没有任何 SOP 动词要求它——搬运是调度器为了满足别的步骤而自己插进去的，
    /// 不是化学家会写在 SOP 里的一句话。声明在设备上是为了让调度器
    /// （第五刀之后）知道这个工作站有没有搬运手段。
    /// </remarks>
    public const string Transport = "transport";
}
