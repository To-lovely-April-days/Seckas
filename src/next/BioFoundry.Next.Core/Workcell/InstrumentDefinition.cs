using BioFoundry.Next.Core.Capabilities;

namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 仪器型号定义——仪器库里可以拖出来的一个条目。
/// </summary>
/// <remarks>
/// 真实来源应该是驱动程序集（老代码走 MEF 从 Drivers 目录加载）。
/// 驱动层还原之前先用声明式目录顶上，接口不变，将来换实现即可。
/// </remarks>
public sealed record InstrumentDefinition
{
    /// <summary>稳定标识，形如 <c>beckman.biomek-i5</c>。写进台面文件，不要改。</summary>
    public required string Id { get; init; }

    /// <summary>厂商，界面上做分组用。</summary>
    public required string Vendor { get; init; }

    /// <summary>
    /// 设备库里归到哪一组。液体处理 / 固体处理 / 温控与搅拌 / 分析检测 / 物料搬运 / 后处理 / 工具 / 器皿。
    /// </summary>
    /// <remarks>
    /// 和 <see cref="Category"/> 分开：<see cref="Category"/> 那个枚举同时被动词用着
    /// （动词库的分组），而设备库的分组和动词库的分组本来就是两份清单，
    /// 硬共用一个枚举的话，加一个设备分组会顺带改变动词库的样子。
    /// 开放字符串——驱动带进来的新设备可以自报家门。
    /// </remarks>
    public required string Group { get; init; }

    /// <summary>
    /// 靠哪一路驱动接进来。见 <see cref="Drivers.DriverSources"/>。
    /// </summary>
    /// <remarks>
    /// 器皿没有驱动（反应块、试剂架只占位置），这里留空。
    /// <b>空和"未知"要分得开</b>：空是"它本来就不需要驱动"，
    /// 而未知是"应该有驱动但没接上"——后者是故障，前者不是。
    /// </remarks>
    public string? DriverSource { get; init; }

    /// <summary>驱动版本。出问题时第一个要问的就是它。</summary>
    public string? DriverVersion { get; init; }

    /// <summary>不带驱动的器皿：只占台面位置，不提供任何能力。</summary>
    public bool IsWare => DriverSource is null;

    /// <summary>
    /// 这个型号自己的规格。<b>只给人看，不参与任何判断。</b>
    /// </summary>
    /// <remarks>
    /// 「耐压 20 bar」「位数 8」「盖型 20 mm」这类。器皿尤其需要它——
    /// 器皿没有能力也没有连接，属性面板上要是什么都不显示，
    /// 用户会以为这一件没配好。
    ///
    /// 和 <see cref="ConnectionTemplate"/> 分开：一个说"它是什么"，
    /// 一个说"怎么连上它"。器皿只有前者。
    /// </remarks>
    public IReadOnlyDictionary<string, string> Specification { get; init; }
        = new Dictionary<string, string>();

    /// <summary>型号名。</summary>
    public required string Model { get; init; }

    /// <summary>类别。<b>纯显示用途</b>：图标、色条、仪器库分组。不参与任何匹配判断。</summary>
    public required InstrumentCategory Category { get; init; }

    /// <summary>
    /// 这台设备能做什么，以及做到什么程度。
    /// </summary>
    /// <remarks>
    /// <b>调度与匹配只看这一项。</b>「这是一台温控设备」帮不上忙，
    /// 「它能在 −40 ~ 200 °C 之间控温、分辨率 0.1 °C、一次带一路」才帮得上。
    ///
    /// 空列表表示这台设备什么活都接不了。那多半不是事实，而是能力声明还没写——
    /// 界面上要能看出这两者的区别，否则用户只会看到"没有可用设备"而不知道为什么。
    /// </remarks>
    public IReadOnlyList<CapabilityGrant> Capabilities { get; init; } = Array.Empty<CapabilityGrant>();

    /// <summary>
    /// 这台设备上的可寻址位。
    /// </summary>
    /// <remarks>
    /// 空表示这台设备没有可分别寻址的位子（循环浴、背压阀这类整体一个的）。
    /// 那不是缺陷，是事实——不要为了"看起来完整"给它编一个 1 号位。
    /// </remarks>
    public IReadOnlyList<ZoneGroup> ZoneGroups { get; init; } = Array.Empty<ZoneGroup>();

    /// <summary>这台设备会持续报哪几路数。运行页画曲线、判据读内温都靠它。</summary>
    public IReadOnlyList<Drivers.TelemetryChannel> Telemetry { get; init; }
        = Array.Empty<Drivers.TelemetryChannel>();

    /// <summary>
    /// 连接参数的<b>模板</b>：这个型号一般怎么连。
    /// </summary>
    /// <remarks>
    /// 具体的 IP、串口号属于台面上那一台，不属于型号——同一款泵摆两台，
    /// 型号一样而串口不同。所以模板里放"传输方式""默认端口"这类跟型号走的，
    /// 实例那边（<c>PlacedInstrument.Connection</c>）填真正的地址。
    ///
    /// 做成开放的键值对而不是固定字段：SiLA 要 IP + 端口 + TLS，
    /// Modbus RTU 要串口 + 波特率 + 从站号 + 校验，两者没有交集。
    /// 硬凑一个并集出来，每台设备都有一半字段是空的。
    /// </remarks>
    public IReadOnlyDictionary<string, string> ConnectionTemplate { get; init; }
        = new Dictionary<string, string>();

    public ZoneGroup? FindZoneGroup(string groupId)
        => ZoneGroups.FirstOrDefault(g => string.Equals(g.Id, groupId, StringComparison.Ordinal));

    /// <summary>
    /// 这项能力实际能同时承担几份活。
    /// </summary>
    /// <remarks>
    /// 声明了位组的，以<b>位子的实际数量</b>为准，不看手写的 <c>Concurrency</c>——
    /// 两个数迟早会不一致（加了两个位子却忘了改数字），
    /// 而不一致的后果是排出一份跑不了的计划。有唯一真相就不要留第二处。
    /// </remarks>
    public int ConcurrencyOf(CapabilityGrant grant)
        => grant.ZoneGroupId is { } id && FindZoneGroup(id) is { } group
            ? group.Count
            : grant.Concurrency;

    /// <summary>占地宽度（毫米，左右方向）。</summary>
    public required double WidthInMillimeters { get; init; }

    /// <summary>占地进深（毫米，前后方向）。</summary>
    public required double DepthInMillimeters { get; init; }

    /// <summary>矢量图形资源键的中间段，界面拼成 <c>Shape.{ShapeKey}</c>。</summary>
    public required string ShapeKey { get; init; }

    /// <summary>
    /// 占地尺寸是否已按厂商规格核实。
    /// </summary>
    /// <remarks>
    /// 内置目录里的尺寸是估的。台面布局的意义就在于尺寸真实——
    /// 摆得下摆不下、机械臂够不够得着，全看这两个数。
    /// 所以未核实的必须在界面上标出来，不能让人以为是准的。
    /// </remarks>
    public bool DimensionsVerified { get; init; }

    public string DisplayName => $"{Vendor} {Model}";
}
