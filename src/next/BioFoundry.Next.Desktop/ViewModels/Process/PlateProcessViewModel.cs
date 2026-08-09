using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Process;

/// <summary>流程页里的一列板流程。</summary>
public sealed class PlateProcessViewModel : ObservableObject
{
    private readonly PlateProcess _model;

    public PlateProcessViewModel(PlateProcess model)
    {
        _model = model;
    }

    public Guid Id => _model.Id;

    public PlateProcess Model => _model;

    public PlateProcessKind Kind => _model.Kind;

    public string Name
    {
        get => _model.Name;
        set
        {
            if (_model.Name == value)
            {
                return;
            }

            _model.Name = value;
            RaisePropertyChanged();
        }
    }

    public string Labware
    {
        get => _model.Labware;
        set
        {
            if (_model.Labware == value)
            {
                return;
            }

            _model.Labware = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>启动/收尾流程不能删。</summary>
    public bool IsRemovable => _model.IsRemovable;

    public ObservableCollection<ProcessStepViewModel> Steps { get; } = new();

    /// <summary>这一列还没有任何步骤。</summary>
    public bool IsEmpty => Steps.Count == 0;

    /// <summary>
    /// 这条流程没有取板步骤。
    /// </summary>
    /// <remarks>
    /// 手册第 32 页讲板子从哪进入系统：一条板流程通常以取板步骤开头。
    /// 不满足不一定是错的（手册也说了「it is actually possible to design a run to
    /// start and end on essentially any instrument」），所以这里只是提示，不拦人。
    /// 启动/收尾流程本来就不搬板，不参与这个提示。
    /// </remarks>
    public bool LacksSource => Kind == PlateProcessKind.Plate
                               && Steps.Count > 0
                               && !Steps.Any(s => s.IsSource);

    public void RaiseStepsChanged()
    {
        RaisePropertyChanged(nameof(IsEmpty));
        RaisePropertyChanged(nameof(LacksSource));
    }
}
