using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 板流程里的一步。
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
public sealed class ProcessStep : INotifyPropertyChanged
{
    private Guid? _instrumentId;
    private string _displayName = string.Empty;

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

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
