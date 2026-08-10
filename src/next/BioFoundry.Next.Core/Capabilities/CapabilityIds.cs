namespace BioFoundry.Next.Core.Capabilities;

/// <summary>
/// 内置动词与内置驱动之间约定的能力标识。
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
/// <b>粒度按驱动实际暴露的指令切，不按"一个动词一项能力"切。</b>
/// 一台搅拌器暴露的是 start / stop / setSpeed 三件事，而不是一件叫"搅拌"的事；
/// 一台循环器暴露的是 ramp / hold / read / off。所以一个动词往往要好几项能力
/// （见 <c>ProcessOperation.RequiredCapabilities</c>）。
///
/// 这么切的理由是<b>将来接真驱动时中间不用再翻译一层</b>：SiLA 2 的
/// Feature、flowchem 的端点、Modbus 的功能码，映射过来就是这个粒度。
/// 压成粗粒度的话，"这台设备能不能只读温度不控温"这类问题就答不了，
/// 而那正是排程要问的。
///
/// 常量不是白名单：<see cref="CapabilityGrant.CapabilityId"/> 接受任何字符串。
/// 这里的常量只是<b>内置那一套</b>的约定名，为的是让内置动词和内置设备
/// 不至于因为打错一个字而对不上——那种错是安静的，跑起来才发现"没有设备能做这一步"。
///
/// 命名：小写、点分、<c>对象.动作</c>。
/// </remarks>
public static class CapabilityIds
{
    // ==================== 液体处理 ====================

    /// <summary>取液。注射泵、移液针。</summary>
    public const string LiquidAspirate = "liquid.aspirate";

    /// <summary>排液。</summary>
    public const string LiquidDispense = "liquid.dispense";

    /// <summary>整份转移（取 + 排一体）。多数移液设备直接提供这一项。</summary>
    public const string LiquidTransfer = "liquid.transfer";

    /// <summary>针头清洗。跨样品时防交叉污染。</summary>
    public const string LiquidWash = "liquid.wash";

    // ==================== 固体处理 ====================

    /// <summary>称重并读数。</summary>
    public const string SolidWeigh = "solid.weigh";

    /// <summary>按重量加固体粉末。</summary>
    public const string SolidDispense = "solid.dispense";

    // ==================== 温控与搅拌 ====================

    /// <summary>按速率升降温到设定值。</summary>
    public const string ThermalRamp = "thermal.ramp";

    /// <summary>保持在设定温度上。</summary>
    public const string ThermalHold = "thermal.hold";

    /// <summary>
    /// 读温度。
    /// </summary>
    /// <remarks>
    /// <b>单独列出来是有用的。</b>一支插在反应液里的热电偶能读内温却控不了温；
    /// 而「保温」这一步既要控也要读——读不到内温的保温等于开环加热。
    /// 压成一项 <c>thermal.control</c> 的话，这个区别就没了。
    /// </remarks>
    public const string ThermalRead = "thermal.read";

    /// <summary>切断热源。安全动作要用。</summary>
    public const string ThermalOff = "thermal.off";

    /// <summary>开始搅拌。</summary>
    public const string AgitationStart = "agitation.start";

    /// <summary>停止搅拌。</summary>
    public const string AgitationStop = "agitation.stop";

    /// <summary>调转速。</summary>
    public const string AgitationSetSpeed = "agitation.setSpeed";

    // ==================== 气氛与压力 ====================

    /// <summary>
    /// 惰性气氛：抽换、维持正压。
    /// </summary>
    /// <remarks>
    /// 原型那 15 台里没有惰气歧管，所以现在没有设备提供它——
    /// 而「置换惰性气氛」这个动词仍然要它。<b>这是对的</b>：
    /// 词表是动词和驱动的约定，不是"当前台面上有什么"的清单。
    /// 台面检查会如实报"没有设备提供惰气"，那正是它该说的话。
    /// </remarks>
    public const string AtmosphereInert = "atmosphere.inert";

    /// <summary>抽真空。</summary>
    public const string VacuumApply = "vacuum.apply";

    /// <summary>设定背压。带压流动体系要用。同样暂时没有设备提供。</summary>
    public const string BackPressure = "flow.backpressure";

    // ==================== 流路 ====================

    /// <summary>设定流量。蠕动泵、注射泵、流动化学的输送。</summary>
    public const string FlowSetRate = "flow.setRate";

    /// <summary>切换阀位。</summary>
    public const string ValveSwitch = "valve.switch";

    // ==================== 后处理 ====================

    /// <summary>旋蒸浓缩。</summary>
    public const string EvaporationConcentrate = "evaporation.concentrate";

    // ==================== 分析 ====================

    /// <summary>进样。</summary>
    public const string AnalysisInject = "analysis.inject";

    /// <summary>测量并出谱 / 出数。</summary>
    public const string AnalysisMeasure = "analysis.measure";

    // ==================== 搬运 ====================

    /// <summary>移动到某个位置。</summary>
    public const string TransportMove = "transport.move";

    /// <summary>抓取。</summary>
    public const string TransportPick = "transport.pick";

    /// <summary>放置。</summary>
    public const string TransportPlace = "transport.place";

    // ==================== 器皿工具 ====================

    /// <summary>压盖。</summary>
    public const string VesselCap = "vessel.cap";

    /// <summary>开盖。</summary>
    public const string VesselDecap = "vessel.decap";

    // ==================== 存储 ====================

    /// <summary>存入货位。</summary>
    public const string StoragePut = "storage.put";

    /// <summary>从货位取出。</summary>
    public const string StorageGet = "storage.get";

    /// <summary>盘点货位。</summary>
    public const string StorageInventory = "storage.inventory";

    /// <summary>
    /// 给人看的说法。
    /// </summary>
    /// <remarks>
    /// <b>认不出来的原样返回，不返回「未知能力」。</b>能力是开放字符串，
    /// 驱动报上来的 <c>acme.sonication</c> 显示成「未知能力」会让人以为驱动接错了；
    /// 原样显示 <c>acme.sonication</c> 才是实情，而且照着这个名字能去问厂商。
    ///
    /// <b>标识本身也要显示，不能只显示中文。</b>属性面板是接驱动的人看的，
    /// 他要拿这一栏去和 SiLA 的 Feature 名、flowchem 的端点对照。
    /// 只给中文名等于把这份对照关系藏起来。
    ///
    /// 和 <see cref="Drivers.DriverSources.DisplayName"/> 同一个写法：
    /// 一张表 + 原样兜底。表漏了一项的代价只是少一个中文名，不是显示成空白。
    /// </remarks>
    public static string DisplayName(string? capabilityId) => capabilityId switch
    {
        LiquidAspirate => "取液",
        LiquidDispense => "排液",
        LiquidTransfer => "转移",
        LiquidWash => "洗针",
        SolidWeigh => "称重",
        SolidDispense => "加固体",
        ThermalRamp => "升降温",
        ThermalHold => "保温",
        ThermalRead => "读温度",
        ThermalOff => "切断热源",
        AgitationStart => "开始搅拌",
        AgitationStop => "停止搅拌",
        AgitationSetSpeed => "调转速",
        AtmosphereInert => "惰性气氛",
        VacuumApply => "抽真空",
        BackPressure => "设定背压",
        FlowSetRate => "设定流量",
        ValveSwitch => "切换阀位",
        EvaporationConcentrate => "旋蒸浓缩",
        AnalysisInject => "进样",
        AnalysisMeasure => "测量",
        TransportMove => "移动",
        TransportPick => "抓取",
        TransportPlace => "放置",
        VesselCap => "压盖",
        VesselDecap => "开盖",
        StoragePut => "存入",
        StorageGet => "取出",
        StorageInventory => "盘点",
        null or "" => "（未命名能力）",
        _ => capabilityId
    };
}
