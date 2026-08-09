namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 内置仪器目录。驱动层还原之前的过渡实现。
/// </summary>
/// <remarks>
/// <b>这一份是按化学自动化的常见硬件写的通用条目，不对应任何具体厂商型号。</b>
/// 拿到实际硬件清单（以及 AutoSuite 的硬件映射资料）之后要整体替换掉。
///
/// 所有占地尺寸都是估的，<see cref="InstrumentDefinition.DimensionsVerified"/>
/// 一律为 false，界面上会标出来。台面布局的意义全在尺寸真实上，
/// 估的数字必须说出来是估的。
/// </remarks>
public sealed class BuiltInInstrumentCatalog : IInstrumentCatalog
{
    private static readonly InstrumentDefinition[] All =
    [
        // ==================== 批式 ====================
        new()
        {
            Id = "generic.reactor-block",
            Vendor = "通用",
            Model = "平行反应位",
            Category = InstrumentCategory.Reactor,
            WidthInMillimeters = 420,
            DepthInMillimeters = 320,
            ShapeKey = "Reactor"
        },
        new()
        {
            Id = "generic.jacketed-reactor",
            Vendor = "通用",
            Model = "夹套反应釜",
            Category = InstrumentCategory.Reactor,
            WidthInMillimeters = 360,
            DepthInMillimeters = 360,
            ShapeKey = "Reactor"
        },
        new()
        {
            Id = "generic.circulator",
            Vendor = "通用",
            Model = "循环温控",
            Category = InstrumentCategory.Thermal,
            WidthInMillimeters = 340,
            DepthInMillimeters = 500,
            ShapeKey = "Thermal"
        },
        new()
        {
            Id = "generic.syringe-pump",
            Vendor = "通用",
            Model = "注射泵",
            Category = InstrumentCategory.Dosing,
            WidthInMillimeters = 260,
            DepthInMillimeters = 180,
            ShapeKey = "Pump"
        },
        new()
        {
            Id = "generic.solid-dispenser",
            Vendor = "通用",
            Model = "固体加样器",
            Category = InstrumentCategory.Dosing,
            WidthInMillimeters = 300,
            DepthInMillimeters = 300,
            ShapeKey = "Dispenser"
        },
        new()
        {
            Id = "generic.balance",
            Vendor = "通用",
            Model = "分析天平",
            Category = InstrumentCategory.Balance,
            WidthInMillimeters = 240,
            DepthInMillimeters = 340,
            ShapeKey = "Balance"
        },
        new()
        {
            Id = "generic.filtration",
            Vendor = "通用",
            Model = "过滤单元",
            Category = InstrumentCategory.Filtration,
            WidthInMillimeters = 300,
            DepthInMillimeters = 280,
            ShapeKey = "Filter"
        },
        new()
        {
            Id = "generic.evaporator",
            Vendor = "通用",
            Model = "浓缩单元",
            Category = InstrumentCategory.Evaporation,
            WidthInMillimeters = 420,
            DepthInMillimeters = 380,
            ShapeKey = "Evaporator"
        },

        // ==================== 流动 ====================
        new()
        {
            Id = "generic.flow-pump",
            Vendor = "通用",
            Model = "输液泵",
            Category = InstrumentCategory.FlowPump,
            WidthInMillimeters = 220,
            DepthInMillimeters = 340,
            ShapeKey = "Pump"
        },
        new()
        {
            Id = "generic.coil-reactor",
            Vendor = "通用",
            Model = "盘管反应器",
            Category = InstrumentCategory.FlowReactor,
            WidthInMillimeters = 300,
            DepthInMillimeters = 300,
            ShapeKey = "Coil"
        },
        new()
        {
            Id = "generic.bpr",
            Vendor = "通用",
            Model = "背压阀",
            Category = InstrumentCategory.BackPressure,
            WidthInMillimeters = 140,
            DepthInMillimeters = 120,
            ShapeKey = "Valve"
        },
        new()
        {
            Id = "generic.switching-valve",
            Vendor = "通用",
            Model = "切换阀",
            Category = InstrumentCategory.Valve,
            WidthInMillimeters = 160,
            DepthInMillimeters = 160,
            ShapeKey = "Valve"
        },

        // ==================== 共用 ====================
        new()
        {
            Id = "generic.reagent-rack",
            Vendor = "通用",
            Model = "试剂料架",
            Category = InstrumentCategory.Storage,
            WidthInMillimeters = 480,
            DepthInMillimeters = 300,
            ShapeKey = "Rack"
        },
        new()
        {
            Id = "generic.hplc",
            Vendor = "通用",
            Model = "在线分析",
            Category = InstrumentCategory.Analytical,
            WidthInMillimeters = 400,
            DepthInMillimeters = 520,
            ShapeKey = "Analytical"
        },
        new()
        {
            Id = "generic.robot-arm",
            Vendor = "通用",
            Model = "机械臂",
            Category = InstrumentCategory.Robot,
            WidthInMillimeters = 260,
            DepthInMillimeters = 260,
            ShapeKey = "Robot"
        },
        new()
        {
            Id = "generic.liquid-transfer",
            Vendor = "通用",
            Model = "移液工位",
            Category = InstrumentCategory.LiquidTransfer,
            WidthInMillimeters = 380,
            DepthInMillimeters = 300,
            ShapeKey = "Transfer"
        }
    ];

    public Task<IReadOnlyList<InstrumentDefinition>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<InstrumentDefinition>>(All);
}
