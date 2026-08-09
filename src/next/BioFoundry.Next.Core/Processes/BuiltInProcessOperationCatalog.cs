using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 内置的 SOP 动词目录。
/// </summary>
/// <remarks>
/// 这一份是**按化学 SOP 的常识写的，不是从任何一家软件抄的**——
/// AutoSuite 的资料我们还没有，等拿到之后要逐条比对它的模块划分，
/// 差异处以它为准（它经过了真实产线的检验，我们的没有）。
///
/// 收录标准：能对应到 SOP 里一句话的动作。凑数的、听起来专业但说不清
/// 什么时候用的，一律不收——编出来的操作会让人以为设备支持，跑起来才发现没有。
/// </remarks>
public sealed class BuiltInProcessOperationCatalog : IProcessOperationCatalog
{
    private static readonly ProcessOperation[] All =
    [
        // ==================== 反应位 ====================
        new()
        {
            Id = "reactor.stir",
            DisplayName = "搅拌",
            Category = InstrumentCategory.Reactor,
            Description = "按设定转速搅拌一段时间",
            Shape = OperationShape.Hold
        },
        new()
        {
            Id = "reactor.inert",
            DisplayName = "置换惰性气氛",
            Category = InstrumentCategory.Reactor,
            Description = "抽真空—充惰气循环，把容器内的空气换掉",
            Shape = OperationShape.Discrete,
            // 惰性气氛没建立起来就往下走，后面的步骤可能直接是事故。
            DefaultTolerance = TimingTolerance.Critical,
            RequiresSafeStateOnFault = true
        },
        new()
        {
            Id = "reactor.reflux",
            DisplayName = "回流",
            Category = InstrumentCategory.Reactor,
            Description = "在溶剂沸点维持回流一段时间",
            Shape = OperationShape.Hold,
            RequiresSafeStateOnFault = true
        },

        // ==================== 温控 ====================
        new()
        {
            Id = "thermal.ramp",
            DisplayName = "升降温",
            Category = InstrumentCategory.Thermal,
            Description = "按设定速率把反应位调到目标温度",
            Shape = OperationShape.Ramp,
            RequiresSafeStateOnFault = true
        },
        new()
        {
            Id = "thermal.hold",
            DisplayName = "保温",
            Category = InstrumentCategory.Thermal,
            Description = "在目标温度维持一段时间",
            Shape = OperationShape.Hold,
            RequiresSafeStateOnFault = true
        },

        // ==================== 加料 ====================
        new()
        {
            Id = "dosing.add",
            DisplayName = "加料",
            Category = InstrumentCategory.Dosing,
            Description = "一次性加入设定量的液体或固体",
            Shape = OperationShape.Discrete
        },
        new()
        {
            Id = "dosing.dropwise",
            DisplayName = "滴加",
            Category = InstrumentCategory.Dosing,
            Description = "按设定速率缓慢加入。速率可以由温度反馈调节",
            Shape = OperationShape.Ramp,
            // 「0°C 下 30 分钟滴完」这类要求超时不是慢一点，是放热失控。
            DefaultTolerance = TimingTolerance.Critical,
            RequiresSafeStateOnFault = true
        },
        new()
        {
            Id = "dosing.quench",
            DisplayName = "淬灭",
            Category = InstrumentCategory.Dosing,
            Description = "加入淬灭剂终止反应",
            Shape = OperationShape.Ramp,
            DefaultTolerance = TimingTolerance.Critical,
            RequiresSafeStateOnFault = true
        },

        // ==================== 称量 ====================
        new()
        {
            Id = "balance.weigh",
            DisplayName = "称量",
            Category = InstrumentCategory.Balance,
            Description = "称重并记录，用于重量法配料与物料衡算",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible
        },

        // ==================== 后处理 ====================
        new()
        {
            Id = "filtration.filter",
            DisplayName = "过滤",
            Category = InstrumentCategory.Filtration,
            Description = "过滤并按需洗涤滤饼",
            Shape = OperationShape.Hold
        },
        new()
        {
            Id = "evaporation.concentrate",
            DisplayName = "浓缩",
            Category = InstrumentCategory.Evaporation,
            Description = "减压蒸除溶剂至设定条件",
            Shape = OperationShape.Hold
        },

        // ==================== 流动化学 ====================
        new()
        {
            Id = "flow.pump",
            DisplayName = "泵送",
            Category = InstrumentCategory.FlowPump,
            Description = "按设定流量输送物料。流量可以爬坡",
            Shape = OperationShape.Ramp,
            RequiresSafeStateOnFault = true
        },
        new()
        {
            Id = "flow.residence",
            DisplayName = "停留反应",
            Category = InstrumentCategory.FlowReactor,
            Description = "在设定温度下维持停留时间。停留时间由流量与反应器体积决定",
            Shape = OperationShape.Hold,
            DefaultTolerance = TimingTolerance.Critical,
            RequiresSafeStateOnFault = true
        },
        new()
        {
            Id = "flow.backpressure",
            DisplayName = "设定背压",
            Category = InstrumentCategory.BackPressure,
            Description = "维持流路压力，决定溶剂能否过热运行",
            Shape = OperationShape.Hold,
            RequiresSafeStateOnFault = true
        },
        new()
        {
            Id = "flow.switch",
            DisplayName = "切换流路",
            Category = InstrumentCategory.Valve,
            Description = "把流路切到指定通道，例如从放空切到收集",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Critical
        },

        // ==================== 存储与转移 ====================
        new()
        {
            Id = "storage.take",
            DisplayName = "取料",
            Category = InstrumentCategory.Storage,
            Description = "从料架取一个容器或一份试剂，作为这条工序的起点",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            IsEntry = true
        },
        new()
        {
            Id = "storage.store",
            DisplayName = "存回",
            Category = InstrumentCategory.Storage,
            Description = "把容器放回料架，作为这条工序的终点",
            Shape = OperationShape.Discrete,
            DefaultTolerance = TimingTolerance.Flexible,
            IsExit = true
        },
        new()
        {
            Id = "transfer.aliquot",
            DisplayName = "分液取样",
            Category = InstrumentCategory.LiquidTransfer,
            Description = "按体积转移一份液体，常用于取样送分析",
            Shape = OperationShape.Discrete
        },

        // ==================== 分析 ====================
        new()
        {
            Id = "analytical.sample",
            DisplayName = "在线分析",
            Category = InstrumentCategory.Analytical,
            Description = "取样并送分析仪，结果可用于判断反应是否到终点",
            Shape = OperationShape.Discrete
        },

        // ==================== 不绑定硬件 ====================
        new()
        {
            Id = "workflow.wait-until",
            DisplayName = "等待条件",
            Category = InstrumentCategory.Misc,
            Description = "等到某个条件满足再往下走，例如分析结果达标或温度回落",
            Shape = OperationShape.Hold
        },
        new()
        {
            Id = "workflow.run-procedure",
            DisplayName = "运行过程",
            Category = InstrumentCategory.Misc,
            Description = "运行一段自定义过程。复杂逻辑在 Advanced 页里编辑",
            Shape = OperationShape.Discrete
        }
    ];

    private static readonly Dictionary<string, ProcessOperation> ById =
        All.ToDictionary(o => o.Id, StringComparer.Ordinal);

    public IReadOnlyList<ProcessOperation> GetForCategory(InstrumentCategory category)
        => All.Where(o => o.Category == category).ToList();

    public IReadOnlyList<ProcessOperation> GetWorkflowOperations()
        => All.Where(o => o.IsWorkflow).ToList();

    public ProcessOperation? Find(string operationId) => ById.GetValueOrDefault(operationId);
}
