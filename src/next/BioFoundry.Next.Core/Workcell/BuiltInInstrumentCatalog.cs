using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Drivers;

namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 内置仪器目录。驱动层还原之前的过渡实现。
/// </summary>
/// <remarks>
/// <b>这一份对应原型 orrery.html 里接入的那 15 台驱动设备 + 4 件器皿。</b>
/// 厂商、型号、驱动来源、版本、能力限值、遥测通道、连接参数，
/// 全部照原型里的声明落下来，不是编的。
///
/// 三条落地时的规矩：
///
/// 1. <b>能比大小的数进 <c>Limits</c>，说明性的话进 <c>Specification</c>。</b>
///    「检测器 DAD」「条码 2D 码识别」对选设备的人有用，但机器拿它比不了。
///    混在一起的话，校验器迟早会去解析「支持」这种词。
///
/// 2. <b>单位对不上的限值一律不落。</b>蠕动泵的「量程 0.1 – 380 mL/min」是流量，
///    落到「加入量」（mL）上会让校验器判不通过——那是一条凭空造出来的错。
///    注射泵的 1 – 500 µL、固相萃取的 −0.9 – 0 bar 同理：
///    要换算得先有换算表，那是另一件事。规格文字照样给人看。
///
/// 3. <b>地址类的连接参数留空。</b>IP、串口号、从站号跟着台面上那一台走，
///    不跟型号走——同一款泵摆两台，型号一样而串口不同。
///    模板里留着键、空着值，属性面板据此知道这一路驱动要填哪几项。
///
/// <b>占地尺寸是按设备类别估的，一律 <c>DimensionsVerified = false</c>。</b>
///
/// 第一版是拿原型台面上那些方块的像素尺寸按 712 px = 3000 mm 换算出来的，
/// <b>那是错的</b>：原型画的是带图标和名字的卡片，尺寸是为了看得清，
/// 不是这台设备真占多少地方。换算出来的数普遍偏大两到三倍——
/// 一台 IKA RCT 5 磁力搅拌器算成了 784 × 259 mm，而它实际约 160 × 270。
/// 台面上画出来就是一个横跨三台设备的大框，一眼就不对。
///
/// 现在这一版按设备类别给常规台面尺寸（台式蠕动泵、分析天平含防风罩、
/// 小型制冷循环器、旋蒸含水浴……）。<b>仍然是估的</b>，
/// 判断"摆不摆得下""机械臂够不够得着"之前必须换成厂商规格上的数。
/// 台面检查会把这件事汇总报一句。
/// </remarks>
public sealed class BuiltInInstrumentCatalog : IInstrumentCatalog
{
    private static readonly InstrumentDefinition[] All =
    [
        new()
        {
            Id = "pump-1",
            Vendor = "保定雷弗",
            Model = "蠕动泵 BT100-2J",
            Category = InstrumentCategory.Dosing,
            Group = "液体处理",
            DriverSource = DriverSources.Native,
            DriverVersion = "1.2.0",
            WidthInMillimeters = 230,
            DepthInMillimeters = 170,
            ShapeKey = "Pump",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus RTU over TCP",
                ["IP"] = "",
                ["端口"] = "4196",
                ["从站号"] = "",
                ["波特率"] = "9600",
                ["校验"] = "None",
            },
            Telemetry =
            [
                new("flowRate", "流量", "mL/min"),
                new("totalVolume", "累计体积", "mL"),
                new("motorCurrent", "电机电流", "A"),
            ],
            Capabilities =
            [
                new("liquid.transfer", null, Spec: new Dictionary<string, string>
                    {
                        ["通道"] = "1",
                        ["量程"] = "0.1 – 380 mL/min",
                        ["精度"] = "±0.5%",
                    }),
                new("flow.setRate", [new("流量", 0.1, 380, "mL/min")], Spec: new Dictionary<string, string>
                    {
                        ["范围"] = "0.1 – 380 mL/min",
                    }),
            ],
        },
        new()
        {
            Id = "needle-1",
            Vendor = "上海霍桐（自研）",
            Model = "四针头分液单元",
            Category = InstrumentCategory.Dosing,
            Group = "液体处理",
            DriverSource = DriverSources.Native,
            DriverVersion = "0.9.2",
            WidthInMillimeters = 300,
            DepthInMillimeters = 250,
            ShapeKey = "Dispenser",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus TCP",
                ["IP"] = "",
                ["端口"] = "502",
                ["点表"] = "HT-N4-v3.csv",
            },
            Telemetry =
            [
                new("position", "阀位"),
                new("needleState", "针头状态"),
                new("levelSignal", "液位信号"),
            ],
            Capabilities =
            [
                new("liquid.transfer", [new("加入量", 0.001, 5, "mL"), new("体积", 0.001, 5, "mL")], Spec: new Dictionary<string, string>
                    {
                        ["通道"] = "4",
                        ["量程"] = "0.001 – 5 mL",
                        ["精度"] = "±0.5%",
                        ["液位探测"] = "支持",
                        ["惰气"] = "支持",
                    }),
                new("liquid.aspirate", [new("速率", 1, 60, "mL/min")], Spec: new Dictionary<string, string>
                    {
                        ["速度"] = "1 – 60 mL/min",
                    }),
                new("liquid.dispense", null, Spec: new Dictionary<string, string>
                    {
                        ["空气隔垫"] = "支持",
                    }),
                new("liquid.wash", null, Spec: new Dictionary<string, string>
                    {
                        ["溶剂"] = "2 路",
                    }),
            ],
        },
        new()
        {
            Id = "hplc-1",
            Vendor = "安捷伦",
            Model = "液相色谱 1260 Infinity",
            Category = InstrumentCategory.Analytical,
            Group = "分析检测",
            DriverSource = DriverSources.Sila,
            DriverVersion = "2.0.9",
            WidthInMillimeters = 350,
            DepthInMillimeters = 440,
            ShapeKey = "Analytical",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "SiLA 2 / gRPC",
                ["IP"] = "",
                ["端口"] = "50052",
                ["TLS"] = "已启用",
                ["证书"] = "CA 签发",
            },
            Telemetry =
            [
                new("pressure", "压力", "bar"),
                new("columnTemp", "柱温", "°C"),
                new("runState", "运行状态"),
            ],
            Capabilities =
            [
                new("analysis.inject", [new("取样体积", 0.1, 100, "µL")], Spec: new Dictionary<string, string>
                    {
                        ["进样量"] = "0.1 – 100 µL",
                        ["方法"] = "Suzuki_QC.m",
                    }),
                new("analysis.measure", null, Spec: new Dictionary<string, string>
                    {
                        ["检测器"] = "DAD",
                        ["波长"] = "190 – 640 nm",
                        ["运行时长"] = "12 min",
                    }),
            ],
        },
        new()
        {
            Id = "balance-1",
            Vendor = "梅特勒-托利多",
            Model = "分析天平 XPR226",
            Category = InstrumentCategory.Balance,
            Group = "固体处理",
            DriverSource = DriverSources.Sila,
            DriverVersion = "2.1.4",
            WidthInMillimeters = 265,
            DepthInMillimeters = 480,
            ShapeKey = "Balance",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "SiLA 2 / gRPC",
                ["IP"] = "",
                ["端口"] = "50051",
                ["TLS"] = "已启用",
            },
            Telemetry =
            [
                new("weight", "重量", "g"),
                new("stable", "读数稳定"),
                new("draftShield", "防风罩"),
            ],
            Capabilities =
            [
                new("solid.weigh", null, Spec: new Dictionary<string, string>
                    {
                        ["量程"] = "0.1 mg – 220 g",
                        ["可读性"] = "0.01 mg",
                        ["重复性"] = "±0.015 mg",
                    }),
                new("solid.dispense", [new("允差", null, 5, "%")], Spec: new Dictionary<string, string>
                    {
                        ["允差"] = "±5%",
                        ["最多尝试"] = "3 次",
                        ["防风罩"] = "自动",
                    }),
            ],
        },
        new()
        {
            Id = "cryo-1",
            Vendor = "Huber",
            Model = "恒温循环 Petite Fleur",
            Category = InstrumentCategory.Thermal,
            Group = "温控与搅拌",
            DriverSource = DriverSources.Flowchem,
            DriverVersion = "1.0.8",
            WidthInMillimeters = 230,
            DepthInMillimeters = 420,
            ShapeKey = "Thermal",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "HTTP",
                ["端点"] = "",
                ["发现"] = "mDNS 自动",
                ["轮询"] = "1 s",
            },
            Telemetry =
            [
                new("internalTemp", "内温", "°C"),
                new("jacketTemp", "夹套温度", "°C"),
                new("setpoint", "设定值", "°C"),
                new("power", "功率", "%"),
            ],
            Capabilities =
            [
                new("thermal.ramp", [new("目标温度", -40, 200, "°C"), new("温度", -40, 200, "°C"), new("速率", 0.1, 20, "°C/min")], Spec: new Dictionary<string, string>
                    {
                        ["范围"] = "−40 – 200 °C",
                        ["梯度"] = "0.1 – 20 °C/min",
                        ["介质"] = "导热油",
                    }),
                new("thermal.hold", [new("允差", null, 0.1, "°C")], Spec: new Dictionary<string, string>
                    {
                        ["带宽"] = "±0.1 °C",
                        ["稳定判据"] = "60 s",
                    }),
                new("thermal.read", null, Spec: new Dictionary<string, string>
                    {
                        ["通道"] = "内温 / 夹套",
                    }),
                new("thermal.off", null),
            ],
        },
        new()
        {
            Id = "ir-1",
            Vendor = "梅特勒-托利多",
            Model = "在线红外 ReactIR 702L",
            Category = InstrumentCategory.Analytical,
            Group = "分析检测",
            DriverSource = DriverSources.Flowchem,
            DriverVersion = "1.0.8",
            WidthInMillimeters = 300,
            DepthInMillimeters = 400,
            ShapeKey = "Analytical",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "HTTP",
                ["端点"] = "",
                ["发现"] = "mDNS 自动",
                ["轮询"] = "5 s",
            },
            Telemetry =
            [
                new("spectrum", "谱图"),
                new("absorbance", "吸光度"),
            ],
            Capabilities =
            [
                new("analysis.measure", null, Spec: new Dictionary<string, string>
                    {
                        ["探头"] = "DiComp ATR",
                        ["波数"] = "650 – 4000 cm⁻¹",
                        ["采样"] = "0.2 – 5 min",
                    }),
            ],
        },
        new()
        {
            Id = "capper-1",
            Vendor = "上海霍桐（自研）",
            Model = "压盖开盖站",
            Category = InstrumentCategory.Misc,
            Group = "工具",
            DriverSource = DriverSources.Native,
            DriverVersion = "0.6.1",
            WidthInMillimeters = 250,
            DepthInMillimeters = 250,
            ShapeKey = "Valve",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus RTU",
                ["串口"] = "",
                ["波特率"] = "19200",
                ["从站号"] = "",
                ["校验"] = "Even",
            },
            Telemetry =
            [
                new("torque", "扭矩", "N·m"),
                new("capPresent", "有无瓶盖"),
            ],
            Capabilities =
            [
                new("vessel.cap", null, Spec: new Dictionary<string, string>
                    {
                        ["盖型"] = "20 mm 铝盖",
                        ["扭矩"] = "0.4 – 2.0 N·m",
                        ["检漏"] = "支持",
                    }),
                new("vessel.decap", null),
            ],
        },
        new()
        {
            Id = "wash-1",
            Vendor = "上海霍桐（自研）",
            Model = "针头清洗站",
            Category = InstrumentCategory.Dosing,
            Group = "液体处理",
            DriverSource = DriverSources.Native,
            DriverVersion = "0.4.0",
            WidthInMillimeters = 200,
            DepthInMillimeters = 200,
            ShapeKey = "Transfer",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus RTU",
                ["串口"] = "",
                ["从站号"] = "",
            },
            Telemetry =
            [
                new("solventLevel", "溶剂余量", "%"),
                new("wasteLevel", "废液液位", "%"),
            ],
            Capabilities =
            [
                new("liquid.wash", null, Spec: new Dictionary<string, string>
                    {
                        ["溶剂"] = "丙酮 / 纯水",
                        ["循环"] = "1 – 9 次",
                        ["吹干"] = "惰气",
                    }),
            ],
        },
        new()
        {
            Id = "stir-1",
            Vendor = "IKA",
            Model = "磁力搅拌器 RCT 5",
            Category = InstrumentCategory.Thermal,
            Group = "温控与搅拌",
            DriverSource = DriverSources.Native,
            DriverVersion = "1.1.0",
            WidthInMillimeters = 160,
            DepthInMillimeters = 270,
            ShapeKey = "Thermal",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus RTU",
                ["串口"] = "",
                ["波特率"] = "9600",
                ["从站号"] = "",
                ["校验"] = "None",
            },
            Telemetry =
            [
                new("speed", "转速", "rpm"),
                new("plateTemp", "加热板温度", "°C"),
                new("motorTorque", "电机扭矩", "N·m"),
            ],
            Capabilities =
            [
                new("agitation.start", [new("转速", 50, 1500, "rpm")], Spec: new Dictionary<string, string>
                    {
                        ["转速"] = "50 – 1500 rpm",
                        ["模式"] = "恒速 / 间歇",
                        ["堵转监测"] = "支持",
                    }),
                new("agitation.stop", null),
                new("agitation.setSpeed", null, Spec: new Dictionary<string, string>
                    {
                        ["分辨率"] = "10 rpm",
                    }),
                new("thermal.ramp", [new("速率", null, 8, "°C/min")], Spec: new Dictionary<string, string>
                    {
                        ["范围"] = "室温 – 310 °C",
                        ["介质"] = "加热板",
                        ["梯度"] = "≤ 8 °C/min",
                    }),
            ],
        },
        new()
        {
            Id = "robot-1",
            Vendor = "Universal Robots",
            Model = "搬运机械臂 UR3e",
            Category = InstrumentCategory.Robot,
            Group = "物料搬运",
            DriverSource = DriverSources.Native,
            DriverVersion = "2.3.1",
            WidthInMillimeters = 250,
            DepthInMillimeters = 250,
            ShapeKey = "Robot",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus TCP",
                ["IP"] = "",
                ["端口"] = "502",
                ["工具"] = "两指瓶夹 · 8–25 mm",
            },
            Telemetry =
            [
                new("jointPos", "关节位置"),
                new("gripperState", "夹爪状态"),
                new("payload", "负载", "kg"),
            ],
            Capabilities =
            [
                new("transport.move", null, Spec: new Dictionary<string, string>
                    {
                        ["载重"] = "≤ 3 kg",
                        ["可达"] = "半径 500 mm",
                        ["重复定位"] = "±0.03 mm",
                    }),
                new("transport.pick", null, Spec: new Dictionary<string, string>
                    {
                        ["夹持"] = "8 – 25 mm 瓶径",
                        ["力控"] = "支持",
                    }),
                new("transport.place", null),
            ],
        },
        new()
        {
            Id = "valve-1",
            Vendor = "Vici Valco",
            Model = "六通选择阀 C25",
            Category = InstrumentCategory.Dosing,
            Group = "液体处理",
            DriverSource = DriverSources.Flowchem,
            DriverVersion = "1.0.8",
            WidthInMillimeters = 110,
            DepthInMillimeters = 150,
            ShapeKey = "Valve",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "HTTP",
                ["端点"] = "",
                ["发现"] = "mDNS 自动",
                ["轮询"] = "1 s",
            },
            Telemetry =
            [
                new("position", "阀位"),
                new("switchCount", "切换次数", "次"),
            ],
            Capabilities =
            [
                new("valve.switch", null, Spec: new Dictionary<string, string>
                    {
                        ["位数"] = "6",
                        ["切换时间"] = "≤ 0.2 s",
                        ["耐压"] = "≤ 350 bar",
                    }),
            ],
        },
        new()
        {
            Id = "syringe-1",
            Vendor = "Hamilton",
            Model = "注射泵 PSD/4",
            Category = InstrumentCategory.Dosing,
            Group = "液体处理",
            DriverSource = DriverSources.Flowchem,
            DriverVersion = "1.0.8",
            WidthInMillimeters = 110,
            DepthInMillimeters = 210,
            ShapeKey = "Transfer",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "HTTP",
                ["端点"] = "",
                ["发现"] = "mDNS 自动",
                ["轮询"] = "1 s",
            },
            Telemetry =
            [
                new("plungerPos", "柱塞位置"),
                new("volume", "体积", "mL"),
                new("valvePos", "阀位"),
            ],
            Capabilities =
            [
                new("liquid.transfer", null, Spec: new Dictionary<string, string>
                    {
                        ["通道"] = "1",
                        ["量程"] = "1 – 500 µL",
                        ["精度"] = "±0.5%",
                        ["分辨率"] = "0.02 µL",
                    }),
                new("liquid.aspirate", null, Spec: new Dictionary<string, string>
                    {
                        ["速度"] = "0.1 – 60 µL/s",
                    }),
                new("liquid.dispense", null, Spec: new Dictionary<string, string>
                    {
                        ["空气隔垫"] = "支持",
                    }),
            ],
        },
        new()
        {
            Id = "rotavap-1",
            Vendor = "Buchi",
            Model = "旋转蒸发仪 R-300",
            Category = InstrumentCategory.Evaporation,
            Group = "后处理",
            DriverSource = DriverSources.Sila,
            DriverVersion = "2.0.2",
            WidthInMillimeters = 600,
            DepthInMillimeters = 450,
            ShapeKey = "Evaporator",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "SiLA 2 / gRPC",
                ["IP"] = "",
                ["端口"] = "50053",
                ["TLS"] = "已启用",
            },
            Telemetry =
            [
                new("bathTemp", "水浴温度", "°C"),
                new("rotationSpeed", "转速", "rpm"),
                new("pressure", "压力", "bar"),
                new("vaporTemp", "蒸汽温度", "°C"),
            ],
            Capabilities =
            [
                new("evaporation.concentrate", [new("水浴温度", 20, 95, "°C"), new("转速", 10, 280, "rpm"), new("真空度", 1, 1400, "mbar")], Spec: new Dictionary<string, string>
                    {
                        ["水浴"] = "20 – 95 °C",
                        ["转速"] = "10 – 280 rpm",
                        ["真空"] = "1 – 1400 mbar",
                        ["典型时长"] = "15 – 25 min",
                    }),
                new("vacuum.apply", null, Spec: new Dictionary<string, string>
                    {
                        ["最低"] = "1 mbar",
                    }),
            ],
        },
        new()
        {
            Id = "store-1",
            Vendor = "上海霍桐（自研）",
            Model = "样品存储塔（冷藏）",
            Category = InstrumentCategory.Evaporation,
            Group = "后处理",
            DriverSource = DriverSources.Native,
            DriverVersion = "0.8.0",
            WidthInMillimeters = 600,
            DepthInMillimeters = 600,
            ShapeKey = "Rack",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus TCP",
                ["IP"] = "",
                ["端口"] = "502",
                ["点表"] = "HT-STORE-v2.csv",
            },
            Telemetry =
            [
                new("occupancy", "货位占用", "%"),
                new("chamberTemp", "仓温", "°C"),
                new("doorState", "门状态"),
            ],
            Capabilities =
            [
                new("storage.put", null, Spec: new Dictionary<string, string>
                    {
                        ["货位"] = "240",
                        ["温区"] = "4 °C ± 1",
                        ["载具"] = "20 mm 样品瓶",
                    }),
                new("storage.get", null, Spec: new Dictionary<string, string>
                    {
                        ["取件时间"] = "≤ 12 s",
                    }),
                new("storage.inventory", null, Spec: new Dictionary<string, string>
                    {
                        ["条码"] = "2D 码识别",
                    }),
            ],
        },
        new()
        {
            Id = "spe-1",
            Vendor = "上海霍桐（自研）",
            Model = "固相萃取站",
            Category = InstrumentCategory.Misc,
            Group = "工具",
            DriverSource = DriverSources.Native,
            DriverVersion = "0.5.3",
            WidthInMillimeters = 400,
            DepthInMillimeters = 300,
            ShapeKey = "Filter",
            ConnectionTemplate = new Dictionary<string, string>
            {
                ["传输"] = "Modbus RTU",
                ["串口"] = "",
                ["从站号"] = "",
            },
            Telemetry =
            [
                new("vacuum", "真空度", "mbar"),
                new("position", "阀位"),
            ],
            Capabilities =
            [
                new("vacuum.apply", null, Spec: new Dictionary<string, string>
                    {
                        ["真空度"] = "−0.9 – 0 bar",
                        ["柱位"] = "3",
                    }),
            ],
        },
        new()
        {
            Id = "reactor-a",
            Vendor = "上海霍桐",
            Model = "反应块 A（8 位）",
            Category = InstrumentCategory.Reactor,
            Group = "器皿",
            WidthInMillimeters = 300,
            DepthInMillimeters = 200,
            ShapeKey = "Reactor",
            ZoneGroups = [ZoneGroup.Linear("positions", "反应位", 8)],
            Specification = new Dictionary<string, string>
            {
                ["型号"] = "HT-PR8 / 20 mL",
                ["位数"] = "8",
                ["耐压"] = "20 bar",
                ["耐温"] = "200 °C",
            },
        },
        new()
        {
            Id = "rack-r",
            Vendor = "上海霍桐",
            Model = "试剂架（4 位）",
            Category = InstrumentCategory.Reactor,
            Group = "器皿",
            WidthInMillimeters = 250,
            DepthInMillimeters = 130,
            ShapeKey = "Rack",
            ZoneGroups = [ZoneGroup.Linear("slots", "试剂位", 4)],
            Specification = new Dictionary<string, string>
            {
                ["容量"] = "4 × 500 mL",
                ["条码"] = "已启用",
            },
        },
        new()
        {
            Id = "rack-v",
            Vendor = "上海霍桐",
            Model = "样品架 4×6",
            Category = InstrumentCategory.Reactor,
            Group = "器皿",
            WidthInMillimeters = 128,
            DepthInMillimeters = 86,
            ShapeKey = "Rack",
            ZoneGroups = [ZoneGroup.Grid("wells", "样品位", 4, 6)],
            Specification = new Dictionary<string, string>
            {
                ["容量"] = "24 × 8 mL",
                ["盖型"] = "20 mm",
            },
        },
        new()
        {
            Id = "rack-spe",
            Vendor = "上海霍桐",
            Model = "SPE 柱架（3 位）",
            Category = InstrumentCategory.Reactor,
            Group = "器皿",
            WidthInMillimeters = 150,
            DepthInMillimeters = 80,
            ShapeKey = "Rack",
            ZoneGroups = [ZoneGroup.Linear("columns", "柱位", 3)],
            Specification = new Dictionary<string, string>
            {
                ["柱位"] = "3",
                ["收集"] = "24 孔",
            },
        },

    ];

    public Task<IReadOnlyList<InstrumentDefinition>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<InstrumentDefinition>>(All);
}
