using System.Runtime.CompilerServices;
using BioFoundry.Next.Core.Audit;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 工序序列里的一步。
/// </summary>
/// <remarks>
/// 对应手册里的 Instrument Process（最低层的过程，会自动生成执行所需的 Procedure）。
/// 手册第 7 页：「These instrument and workflow processes are the tools the user drags
/// and drops to create the method」——用户在流程页拖的就是这个。
///
/// <b>引用仪器一律用 <see cref="InstrumentId"/>（GUID），不许用实例名。</b>
/// 和台面上的 PlacedInstrument 是同一条规矩：老代码把示教点、库存表全部按实例名索引，
/// 改个名字就断链，在机械臂场景下等于撞机。
/// </remarks>
public sealed class ProcessStep
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "步骤";

    private Guid? _instrumentId;
    private string _displayName = string.Empty;
    private StepTiming _timing = StepTiming.Unspecified;

    public ProcessStep(Guid id, string operationId)
    {
        Id = id;
        OperationId = operationId;
    }

    /// <summary>这一步自身的稳定标识。</summary>
    public Guid Id { get; }

    /// <summary>对应 <see cref="ProcessOperation.Id"/>，形如 <c>storage.get-from-hotel</c>。</summary>
    public string OperationId { get; }

    /// <summary>
    /// 由哪台仪器执行。工作流步骤（如"运行过程"）不绑定仪器，为 null。
    /// </summary>
    public Guid? InstrumentId
    {
        get => _instrumentId;
        set => Set(ref _instrumentId, value);
    }

    /// <summary>卡片上显示的一行字。默认取操作名，可以改成更贴近现场的说法。</summary>
    public string DisplayName
    {
        get => _displayName;
        set => Set(ref _displayName, value);
    }

    /// <summary>
    /// 这一步的时序要求。
    /// </summary>
    /// <remarks>
    /// 默认取操作自带的等级（滴加、淬灭这类默认就是硬时序），用户可以按现场调。
    /// <b>不要给一个"随便挪"的默认值</b>——那等于指望每个人都记得回来调高。
    /// </remarks>
    public StepTiming Timing
    {
        get => _timing;
        set => Set(ref _timing, value);
    }

    /// <summary>变了。载荷里带着改了哪个属性、旧值和新值。见 PlacedInstrument 上的同一条说明。</summary>
    public event EventHandler<ModelChangedEventArgs>? Changed;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        var old = field;
        field = value;

        Changed?.Invoke(this, new ModelChangedEventArgs(new ModelChange(
            AuditKind, Id, _displayName,
            name ?? string.Empty,
            ModelChange.Format(old),
            ModelChange.Format(value))));
    }
}
