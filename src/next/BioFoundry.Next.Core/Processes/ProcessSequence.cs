using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using BioFoundry.Next.Core.Audit;

namespace BioFoundry.Next.Core.Processes;

/// <summary>工序序列的种类。</summary>
/// <remarks>
/// 启动与收尾沿用 GBG 的做法（手册第 7 页称之为「special type of Plate Process」）：
/// 它们是同一种东西，只是执行时机特殊——一次性，分别在运行开始和结束时跑。
/// 做成同一个类加一个种类字段，而不是三个类：内容结构完全一样，
/// 分成三个类会让"往里加一步"这件事写三遍。
/// </remarks>
public enum ProcessSequenceKind
{
    /// <summary>主工序。绝大部分工作在这里。</summary>
    Main,

    /// <summary>启动工序。惰化、预热、装料这类一次性准备。</summary>
    Startup,

    /// <summary>收尾工序。降温、泄压、清洗这类一次性收尾。</summary>
    Shutdown
}

/// <summary>这条工序作用在什么上。</summary>
/// <remarks>
/// 批式与流动的根本差别就在这里，所以放进模型而不是靠约定。
///
/// 批式：容器不动，试剂来到容器。序列 = 这个反应位上依次发生的事。
/// 流动：没有离散的容器，物料持续通过。序列 = 这条流路的工况随时间的变化。
///
/// 两者能共用一个"有序步骤列表"的结构，但调度器对它们的资源占用推理完全不同：
/// 批式占的是反应位，流动占的是整条流路上的每一台设备。
/// </remarks>
public enum ProcessSubjectKind
{
    /// <summary>批式反应位 / 容器。</summary>
    Vessel,

    /// <summary>流动化学的流路。</summary>
    FlowPath
}

/// <summary>
/// 一条工序序列——流程页里的一列。
/// </summary>
/// <remarks>
/// 这是 GBG 的 Plate Process 在化学语境下的对应物。改名不是为了好听：
/// 「板流程」这个词会把"一次搬一块板"的假设带进每一处新代码，
/// 而化学里被加工的对象常常从头到尾待在原地。
/// </remarks>
public sealed class ProcessSequence
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "工序序列";

    private string _name;
    private string _vesselSpec = string.Empty;
    private ProcessSubjectKind _subject = ProcessSubjectKind.Vessel;
    private Guid? _targetInstrumentId;
    private string _targetZoneGroupId = string.Empty;

    public ProcessSequence(Guid id, string name, ProcessSequenceKind kind = ProcessSequenceKind.Main)
    {
        Id = id;
        _name = name;
        Kind = kind;

        Steps.CollectionChanged += OnStepsChanged;
    }

    public Guid Id { get; }

    public ProcessSequenceKind Kind { get; }

    /// <summary>列头显示的名字，例如「主反应」「淬灭与后处理」。</summary>
    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    /// <summary>批式还是流动。</summary>
    public ProcessSubjectKind Subject
    {
        get => _subject;
        set => Set(ref _subject, value);
    }

    /// <summary>
    /// 容器规格（批式）或流路标识（流动）。
    /// </summary>
    /// <remarks>
    /// 目前只是一个字符串。真正的容器库（材质、容积、耐压、耐温、可用配件）
    /// 要等驱动层接进来才有，在那之前不要造一个假的下拉——
    /// 用户会以为选了就生效，而实际上没有任何东西校验它。
    /// </remarks>
    public string VesselSpec
    {
        get => _vesselSpec;
        set => Set(ref _vesselSpec, value);
    }

    /// <summary>
    /// 这条工序落在哪台设备上。
    /// </summary>
    /// <remarks>
    /// 由批次展开时填进来——「第 3 行跑在反应块 A 的 03 位」。
    /// 手写的工序留空，由调度器按能力去挑（第三刀）。
    /// <b>存 GUID 不存名字</b>，和台面上的规矩一致。
    /// </remarks>
    public Guid? TargetInstrumentId
    {
        get => _targetInstrumentId;
        set => Set(ref _targetInstrumentId, value);
    }

    /// <summary>
    /// 落在设备上的哪一组位，对应 <c>ZoneGroup.Id</c>。位号本身在 <see cref="VesselSpec"/>。
    /// </summary>
    /// <remarks>
    /// 不带这一段的话，运行前检查只能拿位号去逐组碰运气。
    /// 一台设备上有两组位（上样位 01、收集位 01）时，碰运气会碰对——
    /// 而"碰对了"和"确实是那个位子"是两回事。
    /// </remarks>
    public string TargetZoneGroupId
    {
        get => _targetZoneGroupId;
        set => Set(ref _targetZoneGroupId, value);
    }

    public ObservableCollection<ProcessStep> Steps { get; } = new();

    /// <summary>这条序列里任何东西变了都会触发。往上一路冒到方法的标脏。</summary>
    public event EventHandler<ModelChangedEventArgs>? Changed;

    /// <summary>启动/收尾序列不能删，也不该显示删除入口。</summary>
    public bool IsRemovable => Kind == ProcessSequenceKind.Main;

    /// <summary>
    /// 这条序列里存在必须提前预留资源的步骤。
    /// </summary>
    /// <remarks>
    /// 只要有一步是硬时序，整条序列就不能"边跑边看"——
    /// 反应中的容器没法像板子那样挪去暂存位等资源，
    /// 所以可行性必须在开跑前验证完。
    /// </remarks>
    public bool RequiresReservation => Steps.Any(s => s.Timing.RequiresReservation);

    private void Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        var old = field;
        field = value;

        Raise(new ModelChange(
            AuditKind, Id, _name, property ?? string.Empty,
            ModelChange.Format(old), ModelChange.Format(value)));
    }

    private void Raise(ModelChange change)
        => Changed?.Invoke(this, new ModelChangedEventArgs(change));

    private void OnStepsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Reset 拿不到被移走的项，只能整表重挂。重复 -= 是安全的，不会累积订阅。
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var step in Steps)
            {
                step.Changed -= OnStepChanged;
                step.Changed += OnStepChanged;
            }

            Raise(new ModelChange(AuditKind, Id, _name, "步骤列表", null, "整体替换"));
            return;
        }

        foreach (ProcessStep step in e.OldItems ?? Array.Empty<object>())
        {
            step.Changed -= OnStepChanged;
            Raise(ModelChange.Remove(ProcessStep.AuditKind, step.Id, step.DisplayName));
        }

        foreach (ProcessStep step in e.NewItems ?? Array.Empty<object>())
        {
            step.Changed += OnStepChanged;
            Raise(ModelChange.Add(ProcessStep.AuditKind, step.Id, step.DisplayName));
        }
    }

    // 步骤自己的变更原样往上冒，不重新包装。
    private void OnStepChanged(object? sender, ModelChangedEventArgs e)
        => Changed?.Invoke(this, e);
}
