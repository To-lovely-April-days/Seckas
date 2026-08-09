using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Process;

/// <summary>流程页里的一列工序序列。</summary>
public sealed class ProcessSequenceViewModel : ObservableObject
{
    private readonly ProcessSequence _model;

    public ProcessSequenceViewModel(ProcessSequence model)
    {
        _model = model;
    }

    public Guid Id => _model.Id;

    public ProcessSequence Model => _model;

    public ProcessSequenceKind Kind => _model.Kind;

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

    public string VesselSpec
    {
        get => _model.VesselSpec;
        set
        {
            if (_model.VesselSpec == value)
            {
                return;
            }

            _model.VesselSpec = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>启动/收尾序列不能删。</summary>
    public bool IsRemovable => _model.IsRemovable;

    public ObservableCollection<ProcessStepViewModel> Steps { get; } = new();

    /// <summary>这一列还没有任何步骤。</summary>
    public bool IsEmpty => Steps.Count == 0;

    /// <summary>
    /// 这条序列没有取料步骤。
    /// </summary>
    /// <remarks>
    /// 一条主工序通常以「取料」开头，交代物料从哪来。
    /// 不满足不一定是错的——物料也可能是上一条序列交接过来的，
    /// 所以这里只提示，不拦人。启动/收尾本来就不取料，不参与这个提示。
    /// </remarks>
    public bool LacksEntry => Kind == ProcessSequenceKind.Main
                               && Steps.Count > 0
                               && !Steps.Any(s => s.IsEntry);

    public void RaiseStepsChanged()
    {
        RaisePropertyChanged(nameof(IsEmpty));
        RaisePropertyChanged(nameof(LacksSource));
    }
}
