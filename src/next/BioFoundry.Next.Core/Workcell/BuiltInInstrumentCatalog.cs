using BioFoundry.Next.Core.Capabilities;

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
            ShapeKey = "Reactor",
            // 八位平行反应块。Concurrency = 8 直接决定排程能压多紧：
            // 当成 1 的话，八个批次会被排成串行，一天的活跑成一周。
            // 并发数不写死，由位组的位子数决定。写死的话，
            // 哪天把这块换成十二位的，两处只改一处就会排出跑不了的计划。
            ZoneGroups = [ZoneGroup.Linear("positions", "反应位", 8)],
            Capabilities =
            [
                new(CapabilityIds.AgitationStart, [new("转速", 100, 1200, "rpm", 10)],
                    ZoneGroupId: "positions"),
                new(CapabilityIds.AgitationStop, ZoneGroupId: "positions"),
                new(CapabilityIds.AgitationSetSpeed, ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalRamp,
                    [new("目标温度", -20, 180, "°C", 0.5), new("温度", -20, 180, "°C", 0.5)],
                    ZoneGroupId: "positions",
                    Note: "整块共用一路温控，八个位子只能同温"),
                new(CapabilityIds.ThermalHold, ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalRead, ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalOff, ZoneGroupId: "positions"),
                new(CapabilityIds.AtmosphereInert, ZoneGroupId: "positions")
            ]
        },
        new()
        {
            Id = "generic.jacketed-reactor",
            Vendor = "通用",
            Model = "夹套反应釜",
            Category = InstrumentCategory.Reactor,
            WidthInMillimeters = 360,
            DepthInMillimeters = 360,
            ShapeKey = "Reactor",
            ZoneGroups = [ZoneGroup.Linear("positions", "反应位", 1)],
            Capabilities =
            [
                new(CapabilityIds.AgitationStart, [new("转速", 30, 800, "rpm", 5)], ZoneGroupId: "positions"),
                new(CapabilityIds.AgitationStop, ZoneGroupId: "positions"),
                new(CapabilityIds.AgitationSetSpeed, ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalRamp,
                    [new("目标温度", -40, 200, "°C", 0.1), new("温度", -40, 200, "°C", 0.1)],
                    ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalHold, ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalRead, ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalOff, ZoneGroupId: "positions"),
                new(CapabilityIds.AtmosphereInert, ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalHold, [new("冷凝温度", -20, 20, "°C", 1)],
                    ZoneGroupId: "positions"),
                new(CapabilityIds.ThermalRead, ZoneGroupId: "positions")
            ]
        },
        new()
        {
            Id = "generic.circulator",
            Vendor = "通用",
            Model = "循环温控",
            Category = InstrumentCategory.Thermal,
            WidthInMillimeters = 340,
            DepthInMillimeters = 500,
            ShapeKey = "Thermal",
            Capabilities =
            [
                new(CapabilityIds.ThermalRamp,
                    [new("目标温度", -40, 200, "°C", 0.1), new("温度", -40, 200, "°C", 0.1)],
                    Note: "低于 −25 °C 需要外接冷阱，制冷功率会明显下降"),
                new(CapabilityIds.ThermalHold),
                new(CapabilityIds.ThermalRead),
                new(CapabilityIds.ThermalOff)
            ]
        },
        new()
        {
            Id = "generic.syringe-pump",
            Vendor = "通用",
            Model = "注射泵",
            Category = InstrumentCategory.Dosing,
            WidthInMillimeters = 260,
            DepthInMillimeters = 180,
            ShapeKey = "Pump",
            Capabilities =
            [
                new(CapabilityIds.LiquidTransfer, [new("加入量", 0.01, 50, "mL", 0.001)]),
                new(CapabilityIds.LiquidAspirate),
                new(CapabilityIds.LiquidDispense),
                new(CapabilityIds.LiquidDispense,
                    [new("加入量", 0.01, 50, "mL", 0.001), new("速率", 0.001, 10, "mL/min", 0.001)],
                    Note: "低于 0.01 mL/min 时脉动明显，放热滴加要留意"),
                new(CapabilityIds.FlowSetRate)
            ]
        },
        new()
        {
            Id = "generic.solid-dispenser",
            Vendor = "通用",
            Model = "固体加样器",
            Category = InstrumentCategory.Dosing,
            WidthInMillimeters = 300,
            DepthInMillimeters = 300,
            ShapeKey = "Dispenser",
            // 限值单位是 g，而「加液」动词的加入量是 mL。
            // 匹配器发现单位对不上会直接判不通过，不会拿 5 g 去和 5 mL 比大小。
            Capabilities =
            [
                new(CapabilityIds.SolidDispense, [new("加入量", 0.001, 5, "g", 0.0005)])
            ]
        },
        new()
        {
            Id = "generic.balance",
            Vendor = "通用",
            Model = "分析天平",
            Category = InstrumentCategory.Balance,
            WidthInMillimeters = 240,
            DepthInMillimeters = 340,
            ShapeKey = "Balance",
            ZoneGroups = [ZoneGroup.Linear("pan", "称量位", 1)],
            Capabilities =
            [
                new(CapabilityIds.SolidWeigh, [new("目标重量", 0.0001, 220, "g", 0.0001)],
                    ZoneGroupId: "pan")
            ]
        },
        new()
        {
            Id = "generic.filtration",
            Vendor = "通用",
            Model = "过滤单元",
            Category = InstrumentCategory.Filtration,
            WidthInMillimeters = 300,
            DepthInMillimeters = 280,
            ShapeKey = "Filter",
            // 两组位：料从上样位进，滤液进收集位。
            // 这就是位组做成列表而不是单组的理由——真实设备常常不止一组。
            ZoneGroups =
            [
                ZoneGroup.Linear("feed", "上样位", 4),
                ZoneGroup.Linear("collect", "收集位", 4)
            ],
            Capabilities =
            [
                new(CapabilityIds.VacuumApply, [new("每次用量", 1, 500, "mL")],
                    ZoneGroupId: "feed")
            ]
        },
        new()
        {
            Id = "generic.evaporator",
            Vendor = "通用",
            Model = "浓缩单元",
            Category = InstrumentCategory.Evaporation,
            WidthInMillimeters = 420,
            DepthInMillimeters = 380,
            ShapeKey = "Evaporator",
            ZoneGroups = [ZoneGroup.Linear("flasks", "蒸馏瓶位", 4)],
            Capabilities =
            [
                new(CapabilityIds.EvaporationConcentrate,
                    [new("水浴温度", 20, 95, "°C", 1), new("真空度", 1, 1013, "mbar", 1)],
                    ZoneGroupId: "flasks"),
                new(CapabilityIds.VacuumApply, ZoneGroupId: "flasks")
            ]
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
            ShapeKey = "Pump",
            Capabilities =
            [
                new(CapabilityIds.FlowSetRate,
                    [new("流量", 0.01, 25, "mL/min", 0.01), new("起始流量", 0.01, 25, "mL/min", 0.01)])
            ]
        },
        new()
        {
            Id = "generic.coil-reactor",
            Vendor = "通用",
            Model = "盘管反应器",
            Category = InstrumentCategory.FlowReactor,
            WidthInMillimeters = 300,
            DepthInMillimeters = 300,
            ShapeKey = "Coil",
            Capabilities =
            [
                new(CapabilityIds.ThermalHold,
                    [new("温度", -10, 250, "°C", 1)],
                    Note: "停留时间由盘管体积与总流量决定，不能单独设定")
            ]
        },
        new()
        {
            Id = "generic.bpr",
            Vendor = "通用",
            Model = "背压阀",
            Category = InstrumentCategory.BackPressure,
            WidthInMillimeters = 140,
            DepthInMillimeters = 120,
            ShapeKey = "Valve",
            Capabilities =
            [
                new(CapabilityIds.BackPressure, [new("背压", 1, 100, "bar", 0.1)])
            ]
        },
        new()
        {
            Id = "generic.switching-valve",
            Vendor = "通用",
            Model = "切换阀",
            Category = InstrumentCategory.Valve,
            WidthInMillimeters = 160,
            DepthInMillimeters = 160,
            ShapeKey = "Valve",
            ZoneGroups = [ZoneGroup.Linear("channels", "通道", 6, prefix: "CH")],
            Capabilities =
            [
                new(CapabilityIds.ValveSwitch, ZoneGroupId: "channels")
            ]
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
            ShapeKey = "Rack",
            ZoneGroups = [ZoneGroup.Grid("vials", "瓶位", 4, 6)],
            Capabilities =
            [
                new(CapabilityIds.StoragePut, ZoneGroupId: "vials"),
                new(CapabilityIds.StorageGet, ZoneGroupId: "vials"),
                new(CapabilityIds.StorageInventory, ZoneGroupId: "vials")
            ]
        },
        new()
        {
            Id = "generic.hplc",
            Vendor = "通用",
            Model = "在线分析",
            Category = InstrumentCategory.Analytical,
            WidthInMillimeters = 400,
            DepthInMillimeters = 520,
            ShapeKey = "Analytical",
            Capabilities =
            [
                new(CapabilityIds.AnalysisInject, [new("取样体积", 1, 100, "µL", 0.5)]),
                new(CapabilityIds.AnalysisMeasure)
            ]
        },
        new()
        {
            Id = "generic.robot-arm",
            Vendor = "通用",
            Model = "机械臂",
            Category = InstrumentCategory.Robot,
            WidthInMillimeters = 260,
            DepthInMillimeters = 260,
            ShapeKey = "Robot",
            // 没有任何 SOP 动词要求搬运——搬运是调度器为了满足别的步骤
            // 自己插进去的，不是化学家会写在 SOP 里的一句话。
            // 声明在这里，是为了让调度器知道这个工作站有没有搬运手段。
            Capabilities =
            [
                new(CapabilityIds.TransportMove),
                new(CapabilityIds.TransportPick),
                new(CapabilityIds.TransportPlace)
            ]
        },
        new()
        {
            Id = "generic.liquid-transfer",
            Vendor = "通用",
            Model = "移液工位",
            Category = InstrumentCategory.LiquidTransfer,
            WidthInMillimeters = 380,
            DepthInMillimeters = 300,
            ShapeKey = "Transfer",
            ZoneGroups = [ZoneGroup.Grid("targets", "目标位", 2, 6)],
            Capabilities =
            [
                new(CapabilityIds.LiquidTransfer,
                    [new("体积", 0.005, 25, "mL", 0.001), new("稀释倍数", 1, 1000)],
                    ZoneGroupId: "targets"),
                new(CapabilityIds.LiquidAspirate, ZoneGroupId: "targets"),
                new(CapabilityIds.LiquidDispense, ZoneGroupId: "targets")
            ]
        }
    ];

    public Task<IReadOnlyList<InstrumentDefinition>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<InstrumentDefinition>>(All);
}
