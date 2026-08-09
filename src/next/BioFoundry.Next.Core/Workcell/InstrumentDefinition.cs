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

    /// <summary>型号名。</summary>
    public required string Model { get; init; }

    public required InstrumentCategory Category { get; init; }

    /// <summary>占地宽度（毫米，左右方向）。</summary>
    public required double WidthInMillimeters { get; init; }

    /// <summary>占地进深（毫米，前后方向）。</summary>
    public required double DepthInMillimeters { get; init; }

    /// <summary>矢量图形资源键的中间段，界面拼成 <c>Shape.{ShapeKey}</c>。</summary>
    public required string ShapeKey { get; init; }

    /// <summary>
    /// 机械臂的作业半径（毫米，自中心起算）。非机械臂为 null。
    /// </summary>
    /// <remarks>
    /// 这是**默认值**，实际值可以在每台仪器上单独改（<see cref="PlacedInstrument.ReachInMillimeters"/>）——
    /// 同一型号装在不同高度、配不同夹爪，可达范围并不一样，这件事只有现场知道。
    ///
    /// 内置目录里的数字和占地尺寸一样是估的（<see cref="DimensionsVerified"/> 同时管着这两者）。
    /// 正因为不准，「够不着」只报警告不报错误——拿一个估算值去否决用户的摆位，
    /// 结果只会是用户学会无视所有提示。
    /// </remarks>
    public double? ReachInMillimeters { get; init; }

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
