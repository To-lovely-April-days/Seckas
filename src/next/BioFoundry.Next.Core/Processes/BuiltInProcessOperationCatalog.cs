using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 内置的流程操作目录。
/// </summary>
/// <remarks>
/// 操作名取自 GBG 2015 用户手册与设计稿里出现过的那些
/// （Get From Hotel / Peel / Run Sequence / Seal / Put In Hotel / Incubate / Hold /
/// Run Protocol / Run Procedure）。**没有出现过的一律不编**——
/// 编出来的操作名会让人以为驱动支持，实际跑起来才发现没有。
///
/// 驱动层还原之后这个类整体让位给"从驱动读操作清单"，接口不变。
/// </remarks>
public sealed class BuiltInProcessOperationCatalog : IProcessOperationCatalog
{
    private static readonly ProcessOperation[] All =
    [
        // ---- 板存储（转盘、板架）----
        new()
        {
            Id = "storage.get-from-hotel",
            DisplayName = "Get From Hotel",
            Category = InstrumentCategory.Storage,
            Description = "从板架/转盘取一块板，作为这条流程的起点",
            IsSource = true
        },
        new()
        {
            Id = "storage.put-in-hotel",
            DisplayName = "Put In Hotel",
            Category = InstrumentCategory.Storage,
            Description = "把板放回板架/转盘，作为这条流程的终点",
            IsDestination = true
        },
        new()
        {
            Id = "storage.hold",
            DisplayName = "Hold",
            Category = InstrumentCategory.Storage,
            Description = "把板暂存在这里，等待某个条件满足后再往下走"
        },

        // ---- 孵箱 ----
        new()
        {
            Id = "incubator.incubate",
            DisplayName = "Incubate",
            Category = InstrumentCategory.Incubator,
            Description = "在设定温度与时长下孵育"
        },

        // ---- 移液工作站 ----
        new()
        {
            Id = "liquid-handler.run-sequence",
            DisplayName = "Run Sequence",
            Category = InstrumentCategory.LiquidHandler,
            Description = "运行工作站上的一段既有序列"
        },

        // ---- 洗板机 ----
        new()
        {
            Id = "washer.run-protocol",
            DisplayName = "Run Protocol",
            Category = InstrumentCategory.Washer,
            Description = "运行洗板机上的一个既有程序"
        },

        // ---- 揭膜 / 封膜 ----
        new()
        {
            Id = "peeler.peel",
            DisplayName = "Peel",
            Category = InstrumentCategory.Peeler,
            Description = "揭掉封膜"
        },
        new()
        {
            Id = "sealer.seal",
            DisplayName = "Seal",
            Category = InstrumentCategory.Sealer,
            Description = "给板封膜"
        },

        // ---- 分液 ----
        new()
        {
            Id = "dispenser.dispense",
            DisplayName = "Dispense",
            Category = InstrumentCategory.Dispenser,
            Description = "按设定体积分液"
        },

        // ---- 读板 ----
        new()
        {
            Id = "reader.read",
            DisplayName = "Read",
            Category = InstrumentCategory.Reader,
            Description = "读板并输出数据"
        },

        // ---- 不绑定仪器的工作流步骤 ----
        new()
        {
            Id = "workflow.run-procedure",
            DisplayName = "Run Procedure",
            Category = InstrumentCategory.Misc,
            Description = "运行一段自定义过程。复杂逻辑在 Advanced 页里编辑"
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
