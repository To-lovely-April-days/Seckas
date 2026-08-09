namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 内置仪器目录。型号取自界面设计稿的仪器库。
/// </summary>
/// <remarks>
/// ⚠ <b>这里所有的占地尺寸都是估算值，没有按厂商规格核实过。</b>
/// 台面布局的全部意义就在于尺寸真实——摆得下摆不下、机械臂够不够得着，
/// 都由这两个数决定。所以每一条都标了 DimensionsVerified=false，
/// 界面上会明确提示"尺寸待核实"，不会让人误以为是准的。
///
/// 核实一台就把对应条目的 DimensionsVerified 改成 true。
/// </remarks>
public sealed class BuiltInInstrumentCatalog : IInstrumentCatalog
{
    private static readonly IReadOnlyList<InstrumentDefinition> Definitions =
    [
        new()
        {
            Id = "beckman.biomek-i5",
            Vendor = "Beckman",
            Model = "Biomek i5/i7",
            Category = InstrumentCategory.LiquidHandler,
            WidthInMillimeters = 1200,
            DepthInMillimeters = 800,
            ShapeKey = "Biomek"
        },
        new()
        {
            Id = "spe.ats-100",
            Vendor = "SPE",
            Model = "ATS-100",
            Category = InstrumentCategory.Dispenser,
            WidthInMillimeters = 420,
            DepthInMillimeters = 400,
            ShapeKey = "Ats100"
        },
        new()
        {
            Id = "alleyoop.wasp",
            Vendor = "Alleyoop",
            Model = "Wasp",
            Category = InstrumentCategory.Dispenser,
            WidthInMillimeters = 320,
            DepthInMillimeters = 260,
            ShapeKey = "Wasp"
        },
        new()
        {
            Id = "brooks.xpeel",
            Vendor = "Brooks",
            Model = "XPeel",
            Category = InstrumentCategory.Peeler,
            WidthInMillimeters = 240,
            DepthInMillimeters = 400,
            ShapeKey = "XPeel"
        },
        new()
        {
            Id = "peak.centrifuge",
            Vendor = "Peak Robotics",
            Model = "Centrifuge",
            Category = InstrumentCategory.Misc,
            WidthInMillimeters = 460,
            DepthInMillimeters = 460,
            ShapeKey = "Centrifuge"
        },
        new()
        {
            Id = "vertex.pf-400",
            Vendor = "Vertex Automation",
            Model = "PF-400",
            Category = InstrumentCategory.Robot,
            WidthInMillimeters = 260,
            DepthInMillimeters = 260,
            ShapeKey = "Pf400",

            // 同样是估算值。装在导轨上、换了夹爪、抬高了底座，实际半径都会变，
            // 所以这只是个起点，现场应当在属性面板里按实测改掉。
            ReachInMillimeters = 650
        },
        new()
        {
            Id = "thermo.multidrop-combi",
            Vendor = "Thermo",
            Model = "Multidrop Combi",
            Category = InstrumentCategory.Dispenser,
            WidthInMillimeters = 300,
            DepthInMillimeters = 400,
            ShapeKey = "Multidrop"
        },
        new()
        {
            Id = "azenta.a4s-sealer",
            Vendor = "Azenta",
            Model = "a4S Sealer",
            Category = InstrumentCategory.Sealer,
            WidthInMillimeters = 360,
            DepthInMillimeters = 450,
            ShapeKey = "Sealer"
        }
    ];

    public Task<IReadOnlyList<InstrumentDefinition>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult(Definitions);
}
