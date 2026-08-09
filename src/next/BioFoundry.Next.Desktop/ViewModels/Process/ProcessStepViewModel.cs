using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Process;

/// <summary>流程列里的一张步骤卡片。</summary>
public sealed class ProcessStepViewModel : ObservableObject
{
    private readonly ProcessStep _model;
    private bool _isSelected;

    public ProcessStepViewModel(
        ProcessStep model,
        ProcessOperation? operation,
        string? instrumentName,
        string categoryKey)
    {
        _model = model;
        Operation = operation;
        InstrumentName = instrumentName;
        CategoryKey = categoryKey;
    }

    public Guid Id => _model.Id;

    public ProcessStep Model => _model;

    /// <summary>对应的操作定义。目录里找不到时为 null——方法可能来自装了别的驱动的机器。</summary>
    public ProcessOperation? Operation { get; }

    /// <summary>
    /// 卡片正文。
    /// </summary>
    /// <remarks>
    /// 操作在目录里找不到时如实说出来，不要显示成空白卡片——
    /// 空白卡片会让人以为这一步没内容，实际是这台机器缺对应驱动。
    /// </remarks>
    public string Label => _model.DisplayName is { Length: > 0 } name
        ? name
        : Operation?.DisplayName ?? $"未知步骤（{_model.OperationId}）";

    /// <summary>竖排在卡片左侧的仪器名。工作流步骤没有仪器，为 null。</summary>
    public string? InstrumentName { get; }

    public bool HasInstrument => InstrumentName is { Length: > 0 };

    /// <summary>类别键，界面拼成 <c>Category.{0}</c> 取左侧色条颜色。</summary>
    public string CategoryKey { get; }

    /// <summary>操作在目录里找不到。界面要把这件事标出来。</summary>
    public bool IsUnknown => Operation is null;

    /// <summary>取料步骤。一条主工序通常以它开头。</summary>
    public bool IsEntry => Operation?.IsEntry ?? false;

    /// <summary>存回步骤。通常在结尾。</summary>
    public bool IsExit => Operation?.IsExit ?? false;

    /// <summary>
    /// 这一步是硬时序：排不进去就不许开跑。界面要把它标出来。
    /// </summary>
    /// <remarks>
    /// 滴加、淬灭、停留反应这类超时会毁批次或出危险，
    /// 不能和"搅拌两小时，早半小时也行"用同一种视觉呈现。
    /// </remarks>
    public bool IsTimingCritical => Model.Timing.Tolerance == TimingTolerance.Critical;

    /// <summary>失败时必须自动进入安全态，不能停下来等人。</summary>
    public bool NeedsSafeState => Operation?.RequiresSafeStateOnFault ?? false;

    public string ToolTipText => Operation?.Description ?? "这一步用到的操作不在当前的仪器目录里";

    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }
}
