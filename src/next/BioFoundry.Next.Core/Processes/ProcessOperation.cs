using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 一台仪器能提供的一种操作——流程页左侧列表里可以拖出来的一项。
/// </summary>
/// <remarks>
/// 真实来源应该是驱动程序集：手册说 instrument process「auto generates all necessary
/// procedures to execute desired action」，也就是每个驱动自己声明它支持哪些操作。
/// 驱动层还原之前先用声明式目录顶上，接口不变，将来换实现即可——
/// 和仪器目录 <see cref="IInstrumentCatalog"/> 是同一个套路。
/// </remarks>
public sealed record ProcessOperation
{
    /// <summary>稳定标识，形如 <c>storage.get-from-hotel</c>。写进方法文件，不要改。</summary>
    public required string Id { get; init; }

    /// <summary>卡片和列表上显示的名字。</summary>
    public required string DisplayName { get; init; }

    /// <summary>属于哪类仪器。<see cref="InstrumentCategory.Misc"/> 表示不绑定仪器的工作流步骤。</summary>
    public required InstrumentCategory Category { get; init; }

    /// <summary>一句话说明它干什么。列表和卡片的悬停提示用。</summary>
    public required string Description { get; init; }

    /// <summary>
    /// 取板步骤：板子从这里进入流程。
    /// </summary>
    /// <remarks>
    /// 手册第 32 页「Determining Where Plates Enter/Exit the System」：
    /// 一条板流程通常以取板步骤开头、以放板步骤结尾。
    /// 记下这两个标记，是为了将来能校验"这条流程没有取板步骤，板子从哪来"。
    /// </remarks>
    public bool IsSource { get; init; }

    /// <summary>放板步骤：板子由此离开流程。</summary>
    public bool IsDestination { get; init; }

    /// <summary>不绑定具体仪器的工作流步骤（如"运行过程"）。</summary>
    public bool IsWorkflow => Category == InstrumentCategory.Misc;
}

/// <summary>流程操作目录。</summary>
public interface IProcessOperationCatalog
{
    /// <summary>取某一类仪器支持的全部操作。</summary>
    IReadOnlyList<ProcessOperation> GetForCategory(InstrumentCategory category);

    /// <summary>不绑定仪器的工作流步骤。</summary>
    IReadOnlyList<ProcessOperation> GetWorkflowOperations();

    /// <summary>按 Id 找。找不到返回 null——方法文件可能来自装了别的驱动的机器。</summary>
    ProcessOperation? Find(string operationId);
}
