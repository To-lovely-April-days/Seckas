using BioFoundry.Next.Core.Alarms;
using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 内置的 SOP 动词目录。
/// </summary>
/// <remarks>
/// 这一份是**按化学 SOP 的常识写的，不是从任何一家软件抄的**。
/// 我们是黑灯实验室的调度软件，设备一律以驱动插件的形式接入，
/// 所以这里的动词必须是**跨厂商稳定**的那一层——
/// 「滴加」在谁家的加料泵上都叫滴加，而 <c>SetDosingRate(3)</c> 不是。
///
/// 收录标准：能对应到 SOP 里一句话的动作。凑数的、听起来专业但说不清
/// 什么时候用的，一律不收——编出来的操作会让人以为设备支持，跑起来才发现没有。
///
/// <b>参数声明和动词一样重要。</b>「滴加」这个词本身不含信息量，
/// 有信息量的是它要求你交代：加什么、加多少、多久加完、加的时候温度守在哪。
/// 有了声明，编辑器才能在用户拖进来的一瞬间把该填的格子摆出来，
/// 「这一步没填全」也才变成软件能当场发现的事实，而不是等到黑灯运行时才暴露。
///
/// 真实来源最终应当是驱动程序集声明"我承担这些动词、需要这些参数"。
/// 驱动层还原之后换实现，<see cref="ProcessOperation"/> 这个类型不用变。
/// </remarks>
public sealed class BuiltInProcessOperationCatalog : IProcessOperationCatalog
{
    private static readonly ProcessOperation[] Everything =
    [
        // ==================== 反应位 ====================
        new()
        {
            Id = "reactor.stir",
            DisplayName = "搅拌",
            Category = InstrumentCategory.Reactor,
            RequiredCapabilities = [CapabilityIds.AgitationStart, CapabilityIds.AgitationSetSpeed],
            Description = "按设定转速搅拌一段时间",
            Shape = OperationShape.Hold,
            Parameters =
            [
                new("转速", "转速", ValueKind.Number, Unit: "rpm", IsRequired: true,
                    Note: "太低混合不均，太高会甩壁或者搅出涡流带气")
            ]
        },
        new()
        {
            Id = "reactor.inert",
            DisplayName = "置换惰性气氛",
            Category = InstrumentCategory.Reactor,
            RequiredCapabilities = [CapabilityIds.AtmosphereInert, CapabilityIds.VacuumApply],
            Description = "抽真空—充惰气循环，把容器内的空气换掉",
            Shape = OperationShape.Discrete,
            // 惰性气氛没建立起来就往下走，后面的步骤可能直接是事故。
            DefaultTolerance = TimingTolerance.Critical,
            SafeStateOnFault = SafeAction.Standard with { KeepInert = SafeActionLevel.Required },
            Parameters =
            [
                new("气体", "惰性气体", ValueKind.Choice, IsRequired: true,
                    DefaultValue: "氮气", Choices: ["氮气", "氩气"],
                    Note: "对锂试剂、格氏试剂一类用氩气；氮气会和某些金属有机试剂反应"),
                new("循环次数", "抽充循环次数", ValueKind.Number, Unit: "次",
                    DefaultValue: "3", Note: "一般三次。对氧极敏感的反应做五次"),
                new("真空度", "抽至真空度", ValueKind.Number, Unit: "mbar")
            ]
        },
        new()
        {
            Id = "reactor.reflux",
            DisplayName = "回流",
            Category = InstrumentCategory.Reactor,
            RequiredCapabilities = [CapabilityIds.ThermalHold, CapabilityIds.ThermalRead],
            Description = "在溶剂沸点维持回流一段时间",
            Shape = OperationShape.Hold,
            SafeStateOnFault = SafeAction.Standard,
            Parameters =
            [
                new("溶剂", "回流溶剂", ValueKind.Material, IsRequired: true),
                new("冷凝温度", "冷凝器温度", ValueKind.Number, Unit: "°C",
                    Note: "要显著低于溶剂沸点，否则跑气")
            ]
        },

        // ==================== 温控 ====================
        new()
        {
            Id = "thermal.ramp",
            DisplayName = "升降温",
            Category = InstrumentCategory.Thermal,
            RequiredCapabilities = [CapabilityIds.ThermalRamp, CapabilityIds.ThermalRead],
            Description = "按设定速率把反应位调到目标温度",
            Shape = OperationShape.Ramp,
            SafeStateOnFault = SafeAction.Standard,
            Parameters =
            [
                new("目标温度", "目标温度", ValueKind.Number, Unit: "°C", IsRequired: true),
                new("速率", "升降温速率", ValueKind.Number, Unit: "°C/min",
                    Note: "放热反应降温要慢，太快会让夹套结冰或者玻璃件炸裂")
            ]
        },
        new()
        {
            Id = "thermal.hold",
            DisplayName = "保温",
            Category = InstrumentCategory.Thermal,
            RequiredCapabilities = [CapabilityIds.ThermalHold, CapabilityIds.ThermalRead],
            Description = "在目标温度维持一段时间",
            Shape = OperationShape.Hold,
            SafeStateOnFault = SafeAction.Standard,
            Parameters =
            [
                new("温度", "保持温度", ValueKind.Number, Unit: "°C", IsRequired: true),
                new("允差", "允许波动", ValueKind.Number, Unit: "°C", DefaultValue: "2")
            ]
        },

        // ==================== 加料 ====================
        new()
        {
            Id = "dosing.add",
            Consumes = new MaterialUse("物料", "加入量"),
            DisplayName = "加液",
            Category = InstrumentCategory.Dosing,
            RequiredCapabilities = [CapabilityIds.LiquidTransfer],
            Description = "一次性加入设定体积的液体",
            Shape = OperationShape.Discrete,
            Parameters =
            [
                new("物料", "加什么", ValueKind.Material, IsRequired: true),
                new("加入量", "加多少", ValueKind.Number, Unit: "mL", IsRequired: true)
            ]
        },
        new()
        {
            // 和加液分成两个动词，不是为了好看：加固体的量以 g 计，
            // 而能力限值要和动词的单位一致才有意义。合成一个动词的话，
            // 「加入量」这一项在液体上是 mL、在固体上是 g，
            // 限值校验就只能放弃——放弃之后，把 500 g 派给一台上限 5 g 的加样器
            // 会一路通过到真机上。
            Id = "dosing.add-solid",
            Consumes = new MaterialUse("物料", "加入量"),
            DisplayName = "加固体",
            Category = InstrumentCategory.Dosing,
            RequiredCapabilities = [CapabilityIds.SolidDispense],
            Description = "按重量加入设定量的固体粉末",
            Shape = OperationShape.Discrete,
            Parameters =
            [
                new("物料", "加什么", ValueKind.Material, IsRequired: true),
                new("加入量", "加多少", ValueKind.Number, Unit: "g", IsRequired: true),
                new("允差", "允许偏差", ValueKind.Number, Unit: "%", DefaultValue: "2",
                    Note: "固体加样很难做准。要求高的话用重量法边加边称")
            ]
        },
        new()
        {
            Id = "dosing.dropwise",
            Consumes = new MaterialUse("物料", "加入量"),
            DisplayName = "滴加",
            Category = InstrumentCategory.Dosing,
            RequiredCapabilities = [CapabilityIds.LiquidDispense, CapabilityIds.FlowSetRate],
            Description = "按设定速率缓慢加入。速率可以由温度反馈调节",
            Shape = OperationShape.Ramp,
            // 「0°C 下 30 分钟滴完」这类要求超时不是慢一点，是放热失控。
            DefaultTolerance = TimingTolerance.Critical,
            SafeStateOnFault = SafeAction.Standard,
            Parameters =
            [
                new("物料", "加什么", ValueKind.Material, IsRequired: true),
                new("加入量", "加多少", ValueKind.Number, Unit: "mL", IsRequired: true),
                new("速率", "滴加速率", ValueKind.Number, Unit: "mL/min",
                    Note: "留空则按总量与时长算。填了速率就以速率为准"),
                new("控温上限", "内温不得超过", ValueKind.Number, Unit: "°C",
                    Note: "超过它就自动减速或停加料。放热滴加务必填"),
                new("加料位置", "加料位置", ValueKind.Choice,
                    DefaultValue: "液面上", Choices: ["液面上", "液面下"],
                    Note: "液面下混合快、局部过热轻，但针头容易堵")
            ]
        },
        new()
        {
            Id = "dosing.quench",
            Consumes = new MaterialUse("淬灭剂", "加入量"),
            DisplayName = "淬灭",
            Category = InstrumentCategory.Dosing,
            RequiredCapabilities = [CapabilityIds.LiquidDispense, CapabilityIds.FlowSetRate],
            Description = "加入淬灭剂终止反应",
            Shape = OperationShape.Ramp,
            DefaultTolerance = TimingTolerance.Critical,
            SafeStateOnFault = SafeAction.Standard with { Vent = SafeActionLevel.IfAvailable },
            Parameters =
            [
                new("淬灭剂", "用什么淬灭", ValueKind.Material, IsRequired: true),
                new("加入量", "加多少", ValueKind.Number, Unit: "mL", IsRequired: true),
                new("控温上限", "内温不得超过", ValueKind.Number, Unit: "°C",
                    Note: "淬灭往往比主反应更放热。这一项建议一定填")
            ]
        },

        // ==================== 称量 ====================
        new()
        {
            Id = "balance.weigh",
            Consumes = new MaterialUse("物料", "目标重量"),
            DisplayName = "称量",
            Category = InstrumentCategory.Balance,
            RequiredCapabilities = [CapabilityIds.SolidWeigh],
            Description = "称重并记录，用于重量法配料与物料衡算",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            Parameters =
            [
                new("物料", "称什么", ValueKind.Material),
                new("目标重量", "目标重量", ValueKind.Number, Unit: "g"),
                new("允差", "允许偏差", ValueKind.Number, Unit: "%", DefaultValue: "1")
            ]
        },

        // ==================== 后处理 ====================
        new()
        {
            Id = "filtration.filter",
            Consumes = new MaterialUse("洗涤溶剂", "每次用量", "洗涤次数"),
            DisplayName = "过滤",
            Category = InstrumentCategory.Filtration,
            RequiredCapabilities = [CapabilityIds.VacuumApply, CapabilityIds.LiquidDispense],
            Description = "过滤并按需洗涤滤饼",
            Shape = OperationShape.Hold,
            Parameters =
            [
                new("洗涤溶剂", "洗涤溶剂", ValueKind.Material),
                new("洗涤次数", "洗几次", ValueKind.Number, Unit: "次", DefaultValue: "2"),
                new("每次用量", "每次用量", ValueKind.Number, Unit: "mL"),
                new("保留", "保留", ValueKind.Choice,
                    DefaultValue: "滤饼", Choices: ["滤饼", "滤液", "两者都留"],
                    Note: "填错的话，要的东西会被当废液倒掉")
            ]
        },
        new()
        {
            Id = "evaporation.concentrate",
            DisplayName = "浓缩",
            Category = InstrumentCategory.Evaporation,
            RequiredCapabilities = [CapabilityIds.EvaporationConcentrate, CapabilityIds.VacuumApply],
            Description = "减压蒸除溶剂至设定条件",
            Shape = OperationShape.Hold,
            Parameters =
            [
                new("水浴温度", "水浴温度", ValueKind.Number, Unit: "°C", DefaultValue: "40"),
                new("真空度", "真空度", ValueKind.Number, Unit: "mbar"),
                new("终点", "终点", ValueKind.Choice,
                    DefaultValue: "至干", Choices: ["至干", "至恒重", "至设定体积"])
            ]
        },

        // ==================== 流动化学 ====================
        new()
        {
            Id = "flow.pump",
            DisplayName = "泵送",
            Category = InstrumentCategory.FlowPump,
            RequiredCapabilities = [CapabilityIds.FlowSetRate],
            IsFlowOnly = true,
            Description = "按设定流量输送物料。流量可以爬坡",
            Shape = OperationShape.Ramp,
            SafeStateOnFault = SafeAction.Pressurised,
            Parameters =
            [
                new("物料", "送什么", ValueKind.Material, IsRequired: true),
                new("流量", "流量", ValueKind.Number, Unit: "mL/min", IsRequired: true),
                new("起始流量", "爬坡起点", ValueKind.Number, Unit: "mL/min",
                    Note: "留空表示不爬坡，直接到目标流量")
            ]
        },
        new()
        {
            Id = "flow.residence",
            DisplayName = "停留反应",
            Category = InstrumentCategory.FlowReactor,
            RequiredCapabilities = [CapabilityIds.FlowSetRate, CapabilityIds.ThermalHold],
            IsFlowOnly = true,
            Description = "在设定温度下维持停留时间。停留时间由流量与反应器体积决定",
            Shape = OperationShape.Hold,
            DefaultTolerance = TimingTolerance.Critical,
            SafeStateOnFault = SafeAction.Pressurised,
            Parameters =
            [
                new("温度", "反应器温度", ValueKind.Number, Unit: "°C", IsRequired: true),
                new("停留时间", "停留时间", ValueKind.Duration, Unit: "min", IsRequired: true,
                    Note: "它和总流量、反应器体积三者只有两个是自由的")
            ]
        },
        new()
        {
            Id = "flow.backpressure",
            DisplayName = "设定背压",
            Category = InstrumentCategory.BackPressure,
            RequiredCapabilities = [CapabilityIds.BackPressure],
            IsFlowOnly = true,
            Description = "维持流路压力，决定溶剂能否过热运行",
            Shape = OperationShape.Hold,
            SafeStateOnFault = SafeAction.Pressurised,
            Parameters =
            [
                new("背压", "背压", ValueKind.Number, Unit: "bar", IsRequired: true,
                    Note: "要高于该温度下溶剂的蒸气压，否则流路里会起泡")
            ]
        },
        new()
        {
            Id = "flow.switch",
            DisplayName = "切换流路",
            Category = InstrumentCategory.Valve,
            RequiredCapabilities = [CapabilityIds.ValveSwitch],
            IsFlowOnly = true,
            Description = "把流路切到指定通道，例如从放空切到收集",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Critical,
            Parameters =
            [
                new("通道", "切到哪个通道", ValueKind.Text, IsRequired: true),
                new("用途", "用途", ValueKind.Choice,
                    Choices: ["放空", "收集", "回流", "清洗"],
                    Note: "只是给人看的标注，不参与执行")
            ]
        },

        // ==================== 存储与转移 ====================
        new()
        {
            Id = "storage.take",
            DisplayName = "取料",
            Category = InstrumentCategory.Storage,
            RequiredCapabilities = [CapabilityIds.StorageGet, CapabilityIds.TransportMove],
            Description = "从料架取一个容器或一份试剂，作为这条工序的起点",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            IsEntry = true,
            Parameters =
            [
                new("物料", "取什么", ValueKind.Material, IsRequired: true),
                new("来源位", "从哪个位取", ValueKind.Zone)
            ]
        },
        new()
        {
            Id = "storage.store",
            DisplayName = "存回",
            Category = InstrumentCategory.Storage,
            RequiredCapabilities = [CapabilityIds.StoragePut, CapabilityIds.TransportMove],
            Description = "把容器放回料架，作为这条工序的终点",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            IsExit = true,
            Parameters =
            [
                new("目标位", "放到哪个位", ValueKind.Zone),
                new("保存条件", "保存条件", ValueKind.Choice,
                    Choices: ["室温", "冷藏", "冷冻", "惰气保护"])
            ]
        },
        new()
        {
            Id = "transfer.aliquot",
            DisplayName = "分液取样",
            Category = InstrumentCategory.LiquidTransfer,
            RequiredCapabilities = [CapabilityIds.LiquidAspirate, CapabilityIds.LiquidDispense],
            Description = "按体积转移一份液体，常用于取样送分析",
            Shape = OperationShape.Discrete,
            Parameters =
            [
                new("体积", "取多少", ValueKind.Number, Unit: "mL", IsRequired: true),
                new("目标位", "转移到哪", ValueKind.Zone),
                new("稀释剂", "稀释剂", ValueKind.Material,
                    Note: "留空表示不稀释"),
                new("稀释倍数", "稀释倍数", ValueKind.Number)
            ]
        },

        // ==================== 分析 ====================
        new()
        {
            Id = "analytical.sample",
            DisplayName = "在线分析",
            Category = InstrumentCategory.Analytical,
            RequiredCapabilities = [CapabilityIds.AnalysisInject, CapabilityIds.AnalysisMeasure],
            Description = "取样并送分析仪，结果可用于判断反应是否到终点",
            Shape = OperationShape.Discrete,
            Parameters =
            [
                new("分析方法", "分析方法", ValueKind.Choice, IsRequired: true,
                    Choices: ["HPLC", "GC", "GC-MS", "LC-MS", "NMR", "IR", "UV"]),
                new("取样体积", "取样体积", ValueKind.Number, Unit: "µL"),
                new("方法名", "方法名", ValueKind.Text,
                    Note: "分析仪自己那套方法的名字，由驱动转交")
            ]
        },

        // ==================== 逻辑指令 ====================
        //
        // 不绑定硬件，RequiredCapabilities 一律为空。界面按这一位把它们
        // 单列成「逻辑指令」组——它们回答的是"接下来做什么"，
        // 而 SOP 动词回答的是"对物料做什么"，两类东西混在一个库里很难找。
        //
        // <b>分支用「标记 + 条件跳转」表达，不做嵌套块。</b>
        // 嵌套块要把步骤列表改成步骤树，那是另一刀的事；而 SOP 本身就是线性的，
        // 化学流程里的分支绝大多数是"到终点就往下、没到就再等一轮"这种回跳。
        // 真需要嵌套时再改结构，不要为了将来可能用上的东西先把数据结构复杂化。
        new()
        {
            Id = "workflow.wait-until",
            DisplayName = "等待条件",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "等到某个条件满足再往下走，例如分析结果达标或温度回落",
            Shape = OperationShape.Hold,
            Parameters =
            [
                new("条件", "等什么", ValueKind.Condition, IsRequired: true,
                    Note: "从量目录里挑量，比如「转化率 ≥ 95」「内温 ≤ 25」。可以用「且」「或」连几项"),
                new("超时", "最多等多久", ValueKind.Duration, Unit: "min",
                    Note: "留空表示无限等待。黑灯运行里无限等待等于这条工序永远占着设备"),
                new("超时处置", "超时处置", ValueKind.Choice,
                    DefaultValue: "进入安全态", Choices: ["进入安全态", "继续往下", "抛出异常"],
                    Note: "黑灯运行没人在旁边，缺省选安全态。要改成「继续往下」得想清楚")
            ]
        },
        new()
        {
            Id = "logic.label",
            DisplayName = "标记",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "给这个位置起个名，供条件跳转和重复回到这里",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            Parameters =
            [
                new("标记名", "标记名", ValueKind.Text, IsRequired: true,
                    Note: "在同一份配方里唯一。跳转靠这个名字找位置")
            ]
        },
        new()
        {
            Id = "logic.goto-if",
            DisplayName = "条件跳转",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "条件满足时跳到同一层的某个标记。"
                + "往前多做几步用「条件分支」，反复做用「重复」，这条只留给不规则的回跳",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            Parameters =
            [
                new("条件", "什么条件", ValueKind.Condition, IsRequired: true,
                    Note: "写不出条件的分支，多半是还没想清楚判据"),
                // 只能跳同一层的标记。跨块跳转在步骤树上没有定义——
                // 跳进一个循环体的中间，那一轮算第几轮？跳出去之后循环还算不算在跑？
                // 这两个问题没有答案，所以不允许，由校验器拦住。
                new("目标标记", "跳到哪个标记", ValueKind.Text, IsRequired: true),
                new("最多跳几次", "最多跳几次", ValueKind.Number, Unit: "次", DefaultValue: "10",
                    Note: "回跳必须有上限。条件永远不满足时，没有上限就是死循环——"
                        + "黑灯运行里那台设备会一直被占着，直到有人第二天早上发现")
            ]
        },
        // 循环<b>装着</b>它要重复的步骤，不再靠"标记 + 回跳"。
        // 「萃取三次」以前要写成 标记A … 重复(起始标记=A,次数=3)，
        // 读的人得在脑子里把循环体拼回来，也没法把一步拖进去。
        //
        // 三种走法对应化学里三种真实需求，缺一不可：
        //   固定次数——洗三次
        //   先判断后做——没到温度就再等一轮，条件一开始就成立时一轮都不做
        //   先做后判断——先洗一次再看 pH，至少做一次
        // 只给"固定次数"，「洗到滤液中性为止」就写不出来；
        // 只给"先判断后做"，「至少做一次」就得靠复制粘贴一份循环体。
        new()
        {
            Id = "logic.repeat",
            DisplayName = "重复",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "把块里面的步骤重复做若干轮",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            IsContainer = true,
            Parameters =
            [
                new("方式", "方式", ValueKind.Choice, IsRequired: true,
                    DefaultValue: RepeatModes.FixedCount,
                    Choices: [RepeatModes.FixedCount, RepeatModes.CheckFirst,
                              RepeatModes.CheckAfter, RepeatModes.EachZone],
                    Note: "固定次数=洗三次；先判断后做=条件不成立就一轮都不做；"
                        + "先做后判断=至少做一次再看要不要再来；逐个位号=对每个位号各做一遍"),

                new("次数", "次数", ValueKind.Number, Unit: "轮", IsRequired: true,
                    DefaultValue: "3",
                    OnlyWhenKey: "方式", OnlyWhenValues: [RepeatModes.FixedCount]),

                new("条件", "继续的条件", ValueKind.Condition, IsRequired: true,
                    OnlyWhenKey: "方式",
                    OnlyWhenValues: [RepeatModes.CheckFirst, RepeatModes.CheckAfter],
                    Note: "成立就再来一轮。例如「pH ≤ 8」「内温 ≥ 30」"),

                new("位号组", "位号组", ValueKind.Zone, IsRequired: true,
                    OnlyWhenKey: "方式", OnlyWhenValues: [RepeatModes.EachZone],
                    // 别在这里教人写 {当前位号}：那个名字没有任何地方声明，
                    // 照做会直接撞上校验器的"引用了不存在的变量"；
                    // 而按提示去补一个同名变量，会得到一个每轮都相同的值——
                    // 比报错更糟，因为它跑得通但结果是错的。
                    // 逐轮取值要等运行层接进循环，那时再一起给写法。
                    Note: "对这一组里的每个位号各做一遍。"
                        + "逐轮位号怎么在块里引用，要等运行层接进循环之后才定"),

                new("最多几轮", "最多几轮", ValueKind.Number, Unit: "轮", IsRequired: true,
                    DefaultValue: "10",
                    OnlyWhenKey: "方式",
                    OnlyWhenValues: [RepeatModes.CheckFirst, RepeatModes.CheckAfter],
                    Note: "按条件循环必须有上限。条件永远不满足时没有上限就是死循环——"
                        + "黑灯运行里那台设备会一直被占着，直到第二天早上有人发现。"
                        + "调度器也按这个上限预留资源")
            ]
        },
        // 条件分支。<b>和「重复」是同一笔账</b>：以前只能写成
        // 标记 + 条件跳转，读的人得自己找那个标记在哪、中间夹了哪些步骤。
        // 装成块之后，"条件成立时多做这几步"是看得见的一段。
        //
        // 「否则」那一支用块里的一条分隔指令表达，不给步骤树加第二个孩子列表——
        // 加第二个列表意味着遍历、改名、算哈希、存盘、拖放每一处都要多考虑一种形状，
        // 而这五处里漏掉任何一处都是安静的错。一条分隔线换来的复杂度低得多。
        new()
        {
            Id = "logic.branch",
            DisplayName = "条件分支",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "条件成立时执行块里的步骤",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            IsContainer = true,
            Parameters =
            [
                new("条件", "条件", ValueKind.Condition, IsRequired: true,
                    Note: "从量目录里挑量。可以用「且」「或」连几项，不支持括号——"
                        + "更复杂的判据用嵌套的条件分支表达，反而看得更清楚"),
                new("否则", "否则", ValueKind.Choice, IsRequired: true,
                    DefaultValue: BranchModes.Skip,
                    Choices: [BranchModes.Skip, BranchModes.OtherArm],
                    Note: "选「走另一支」会自动在块里加一条分隔线，线以下就是不成立时走的。"
                        + "改回「跳过」时，那一支是空的才会自动收掉")
            ]
        },
        new()
        {
            Id = "logic.otherwise",
            DisplayName = "否则",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "条件分支里的分隔线：上面是成立时走的，下面是不成立时走的。"
                + "由分支块的「否则」自动增删，不用手动插",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            Parameters = []
        },

        // 失败保护。<b>这一条是黑灯实验室特有的。</b>
        // 白天有人守着，一步失败了喊一声就行；夜里没人，失败之后那台设备
        // 保持在什么状态、要不要重试、谁会知道，全得提前写下来。
        // 现在这些只能靠动词自带的 RequiresSafeStateOnFault，那是全局一刀切，
        // 表达不了"这一段特别危险，失败就立刻切热泄压"。
        new()
        {
            Id = "logic.guard",
            DisplayName = "失败保护",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "块里的步骤出错时，按这里写的办法处置",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Critical,
            SafeStateOnFault = SafeAction.Standard,
            IsContainer = true,
            Parameters =
            [
                new("出错时", "出错时", ValueKind.Choice, IsRequired: true,
                    DefaultValue: "进入安全态并中断",
                    Choices: ["进入安全态并中断", "报警并中断", "记录后继续"],
                    Note: "「记录后继续」要想清楚：后面的步骤会在一个失败过的体系上继续做"),
                new("重试次数", "重试次数", ValueKind.Number, Unit: "次", DefaultValue: "0",
                    Note: "只对可重复的步骤有意义。加料、称量重试一次就多加了一份料——"
                        + "这类步骤的重试次数必须是 0"),
                new("重试前等待", "重试前等待", ValueKind.Duration, Unit: "min",
                    Note: "给设备一点恢复时间。留空表示立刻重试")
            ]
        },
        new()
        {
            Id = "logic.safe-state",
            DisplayName = "进入安全态",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "把这条工序立刻带到安全状态：切热、停加料、泄压、保惰气",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Critical,
            Parameters =
            [
                new("切断热源", "切断热源", ValueKind.Boolean, DefaultValue: "是"),
                new("停止加料", "停止加料", ValueKind.Boolean, DefaultValue: "是"),
                new("泄压", "泄压", ValueKind.Boolean, DefaultValue: "否",
                    Note: "带压体系必须泄。常压反应泄压反而会把溶剂抽走"),
                new("保持惰气", "保持惰性气氛", ValueKind.Boolean, DefaultValue: "是"),
                new("降温至", "降温至", ValueKind.Number, Unit: "°C",
                    Note: "留空表示只切热不主动降温")
            ]
        },
        new()
        {
            Id = "logic.alarm",
            DisplayName = "报警",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "发一条告警。可以选择继续跑还是停下",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            Parameters =
            [
                new("级别", "级别", ValueKind.Choice, IsRequired: true,
                    DefaultValue: "警告", Choices: AlarmLevels.AuthorableNames,
                    Note: "「安全停车」「急停」不在这里：那是系统对整个台面的判断，不该由某一步自己声明——写这一步的人不知道台面上还有谁在跑"),
                new("消息", "写什么", ValueKind.Text, IsRequired: true,
                    Note: "写给半夜收到推送的人看。「异常」这种词等于什么都没说"),
                new("是否中断", "报完还继续吗", ValueKind.Choice,
                    DefaultValue: "继续", Choices: ["继续", "中断这条工序"])
            ]
        },
        new()
        {
            Id = "logic.raise",
            DisplayName = "抛出异常",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "中断这条工序并进入安全态",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Critical,
            SafeStateOnFault = SafeAction.Standard,
            Parameters =
            [
                new("消息", "为什么中断", ValueKind.Text, IsRequired: true),
                new("代号", "代号", ValueKind.Text,
                    Note: "便于按代号统计同一类失败。留空也能跑")
            ]
        },
        new()
        {
            Id = "logic.hold",
            DisplayName = "等待放行",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "停下来等人确认再往下走",
            Shape = OperationShape.Hold,
            Parameters =
            [
                new("提示语", "提示语", ValueKind.Text, IsRequired: true,
                    Note: "写清楚让人看什么、确认什么。这句话是操作工唯一的依据"),
                new("超时", "最多等多久", ValueKind.Duration, Unit: "min",
                    Note: "黑灯运行里必须填。没人在场时无限等待，这条工序会一直占着反应位"),
                new("超时处置", "没人来怎么办", ValueKind.Choice,
                    DefaultValue: "进入安全态", Choices: ["进入安全态", "继续往下", "抛出异常"])
            ]
        },
        new()
        {
            Id = "logic.checkpoint",
            DisplayName = "记录检查点",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "往批记录里写一条，供事后追溯",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            Parameters =
            [
                new("名称", "这个点叫什么", ValueKind.Text, IsRequired: true,
                    Note: "例如「加料完毕」「达到反应温度」"),
                new("记录内容", "要记下什么", ValueKind.Text,
                    Note: "留空表示只记时刻。黑灯运行没有目击者，检查点就是事后唯一的时间线")
            ]
        },
        new()
        {
            Id = "workflow.run-procedure",
            DisplayName = "运行过程",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "调用另一份配方作为子过程",
            Shape = OperationShape.Discrete,
            Parameters =
            [
                new("过程名", "过程名", ValueKind.Text, IsRequired: true,
                    Note: "要调用的那一份配方的名字")
            ]
        },
        new()
        {
            Id = "logic.end",
            DisplayName = "结束程序",
            Category = InstrumentCategory.Misc,
            RequiredCapabilities = [],
            Description = "正常结束这条工序，后面的步骤不再执行",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            Parameters = []
        }
    ];

    private static readonly Dictionary<string, ProcessOperation> ById =
        Everything.ToDictionary(o => o.Id, StringComparer.Ordinal);

    public IReadOnlyList<ProcessOperation> All => Everything;

    public IReadOnlyList<ProcessOperation> GetWorkflowOperations()
        => Everything.Where(o => o.IsWorkflow).ToList();

    public ProcessOperation? Find(string operationId) => ById.GetValueOrDefault(operationId);
}
