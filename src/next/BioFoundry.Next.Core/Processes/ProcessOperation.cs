using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 一步操作在时间上的形态。
/// </summary>
/// <remarks>
/// GBG 的步骤全是"发一条指令、等它回来"的原子动作。化学不是：
/// 滴加、升温、保温都是**持续一段时间、期间还带着设定值**的过程，
/// 而且常常需要在途反馈（按温度调滴速、按压力调流量）。
/// 这个区分必须进模型，否则调度器无法知道一台设备会被占用多久，
/// 界面也无法表达"这一步现在进行到哪了"。
/// </remarks>
public enum OperationShape
{
    /// <summary>原子动作。发出去、等回来，时长基本固定。称量、取样、开合阀。</summary>
    Discrete,

    /// <summary>保持在某个设定值上一段时间。保温、搅拌、维持惰性气氛。</summary>
    Hold,

    /// <summary>沿一条轨迹变化。升温曲线、滴加速率曲线、流量爬坡。</summary>
    Ramp
}

/// <summary>
/// 一种可以放进流程的操作——把标准操作程序（SOP）里的一个动作抽象成软件模块。
/// </summary>
/// <remarks>
/// 命名对齐化学人写 SOP 时说的话：加热、搅拌、滴加、淬灭、萃取。
/// <b>不要用驱动的指令名当操作名</b>——那样每换一个厂商的设备，
/// 方法就要重写一遍；而 SOP 动词是跨厂商稳定的。
///
/// 真实来源最终应该是驱动程序集声明"我能承担哪些 SOP 动词"，
/// 驱动层还原之前先用声明式目录顶上。
/// </remarks>
public sealed record ProcessOperation
{
    /// <summary>稳定标识，形如 <c>thermal.heat</c>。写进方法文件，不要改。</summary>
    public required string Id { get; init; }

    /// <summary>SOP 里的说法。</summary>
    public required string DisplayName { get; init; }

    /// <summary>由哪类硬件承担。<see cref="InstrumentCategory.Misc"/> 表示不绑定硬件的流程控制步骤。</summary>
    public required InstrumentCategory Category { get; init; }

    /// <summary>一句话说明它干什么。</summary>
    public required string Description { get; init; }

    /// <summary>时间形态。决定界面上要不要给时长和设定值，也决定调度器怎么占用资源。</summary>
    public required OperationShape Shape { get; init; }

    /// <summary>
    /// 这个操作默认的时序等级。
    /// </summary>
    /// <remarks>
    /// 每个操作自带一个合理默认，用户可以在步骤上改。
    /// 滴加、淬灭这类默认就是 <see cref="TimingTolerance.Critical"/>——
    /// 让用户自己想起来去调高，等于指望没人会忘。
    /// </remarks>
    public TimingTolerance DefaultTolerance { get; init; } = TimingTolerance.Bounded;

    /// <summary>
    /// 取料步骤：物料由此进入这条工序。
    /// </summary>
    /// <remarks>
    /// 一条主工序通常以取料开头、以存回结尾。记下这两个标记，
    /// 是为了能提示"这条序列没交代物料从哪来"。只提示，不拦人——
    /// 物料也可能是上一条序列交接过来的。
    /// </remarks>
    public bool IsEntry { get; init; }

    /// <summary>存回步骤：物料由此离开这条工序。</summary>
    public bool IsExit { get; init; }

    /// <summary>只在流动化学里可用。</summary>
    public bool IsFlowOnly => Category.IsFlowOnly();

    /// <summary>不绑定硬件的流程控制步骤。</summary>
    public bool IsWorkflow => Category == InstrumentCategory.Misc;

    /// <summary>
    /// 这一步失败时是否需要立刻进入安全态，而不是停下来等人。
    /// </summary>
    /// <remarks>
    /// 放热失控、超压、失去惰性气氛，都不能"暂停并弹窗问操作员"——
    /// 等人来看的那几十秒就是事故。这一位标出哪些操作的失败必须触发
    /// 自动的切热 / 停加料 / 泄压。GBG 的错误处理全是"暂停并询问"，
    /// 那套模型在化学里不够用。
    /// </remarks>
    public bool RequiresSafeStateOnFault { get; init; }
}

/// <summary>流程操作目录。</summary>
public interface IProcessOperationCatalog
{
    /// <summary>取某一类硬件能承担的全部 SOP 动词。</summary>
    IReadOnlyList<ProcessOperation> GetForCategory(InstrumentCategory category);

    /// <summary>不绑定硬件的流程控制步骤。</summary>
    IReadOnlyList<ProcessOperation> GetWorkflowOperations();

    /// <summary>按 Id 找。找不到返回 null——方法文件可能来自装了别的驱动的机器。</summary>
    ProcessOperation? Find(string operationId);
}
