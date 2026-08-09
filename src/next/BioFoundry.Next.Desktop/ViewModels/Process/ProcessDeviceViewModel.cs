using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Process;

/// <summary>
/// 左侧列表里的一台仪器（或"工作流"那一组），展开后是它能提供的操作。
/// </summary>
/// <remarks>
/// 手册第 2 页：「At left, you will see all available processes for each instrument.」
/// 注意是**台面上已经放了的仪器**，不是整个仪器目录——
/// 没摆到台面上的仪器不该出现在这里，否则用户能拖出一个根本不存在的设备的步骤。
/// </remarks>
public sealed class ProcessDeviceViewModel : ObservableObject
{
    private bool _isExpanded;

    public ProcessDeviceViewModel(
        Guid? instrumentId, string displayName, string categoryKey,
        IReadOnlyList<ProcessOperationViewModel> operations)
    {
        InstrumentId = instrumentId;
        DisplayName = displayName;
        CategoryKey = categoryKey;
        Operations = new ObservableCollection<ProcessOperationViewModel>(operations);
    }

    /// <summary>台面上那台仪器的 ID。"工作流"那一组不绑定仪器，为 null。</summary>
    public Guid? InstrumentId { get; }

    public string DisplayName { get; }

    /// <summary>类别键，界面拼成 <c>Category.{0}</c> 取左侧色条颜色。</summary>
    public string CategoryKey { get; }

    public ObservableCollection<ProcessOperationViewModel> Operations { get; }

    /// <summary>这台仪器一个操作都不提供。多半是驱动还没接进来。</summary>
    public bool HasNoOperations => Operations.Count == 0;

    public bool IsExpanded
    {
        get => _isExpanded;
        set => Set(ref _isExpanded, value);
    }
}

/// <summary>仪器展开后的一条操作。点一下把它追加到当前选中的流程列。</summary>
public sealed class ProcessOperationViewModel
{
    public ProcessOperationViewModel(ProcessOperation operation, RelayCommand addCommand)
    {
        Operation = operation;
        AddCommand = addCommand;
    }

    public ProcessOperation Operation { get; }

    public string DisplayName => Operation.DisplayName;

    public string Description => Operation.Description;

    public RelayCommand AddCommand { get; }
}
