using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using CoreWorkcellProcess = BioFoundry.Next.Core.Processes.WorkcellProcess;

namespace BioFoundry.Next.Desktop.ViewModels.Process;

/// <summary>
/// Process 页——把 SOP 里的动作串成调度器能跑的工序。
/// </summary>
/// <remarks>
/// 手册第 13 页把这一页称作「some of the most vital time saving features for
/// laboratories that do method development in house」，并且强调
/// 「Many methods can be fully developed with fewer than a dozen drop commands」。
/// 这一页就是"降低方法编辑门槛"的主战场。
///
/// 三层结构照手册第 7 页：
///   工作站流程（顶部下拉切换）
///     ├─ 启动流程   一次性，运行开始时跑
///     ├─ 主工序 ×N  中间那些列，绝大部分工作在这里
///     └─ 收尾流程   一次性，运行结束时跑
/// </remarks>
public sealed class ProcessViewModel : ObservableObject
{
    private readonly IWorkcellSession _session;
    private readonly IProcessOperationCatalog _operations;
    private readonly IInstrumentCatalog _instruments;

    private readonly Dictionary<string, InstrumentDefinition> _definitionsById = new(StringComparer.Ordinal);

    private WorkcellProcessViewModel? _selectedProcess;
    private ProcessSequenceViewModel? _selectedLane;
    private ProcessStepViewModel? _selectedStep;
    private bool _definitionsLoaded;

    public ProcessViewModel(
        IWorkcellSession session,
        IProcessOperationCatalog operations,
        IInstrumentCatalog instruments)
    {
        _session = session;
        _operations = operations;
        _instruments = instruments;

        AddWorkcellProcessCommand = new RelayCommand(AddWorkcellProcess, () => HasProgram);
        AddLaneCommand = new RelayCommand(AddLane, () => SelectedProcess is not null);
        RemoveLaneCommand = new RelayCommand(RemoveLane, () => SelectedLane?.IsRemovable == true);
        RemoveStepCommand = new RelayCommand(RemoveStep, () => SelectedStep is not null);
        MoveStepUpCommand = new RelayCommand(() => MoveStep(-1), () => CanMoveStep(-1));
        MoveStepDownCommand = new RelayCommand(() => MoveStep(1), () => CanMoveStep(1));

        // 这两个走参数：模板里点的是哪一项，由 CommandParameter 传进来。
        // 让每个条目自带一个闭包命令也行，但那样每次重建列表都要重新造几十个命令对象。
        ToggleDeviceCommand = new RelayCommand(parameter =>
        {
            if (parameter is ProcessDeviceViewModel device)
            {
                device.IsExpanded = !device.IsExpanded;
            }
        });

        SelectStepCommand = new RelayCommand(parameter =>
        {
            if (parameter is ProcessStepViewModel step)
            {
                SelectedStep = step;
                SelectedLane = FindLaneOf(step) ?? SelectedLane;
            }
        });

        _session.ProgramChanged += (_, _) => Rebuild();
    }

    public bool HasProgram => _session.Program is not null;

    /// <summary>方法里的工作站流程，顶部下拉的数据源。</summary>
    public ObservableCollection<WorkcellProcessViewModel> Processes { get; } = new();

    /// <summary>左侧仪器列表。来自**台面上已放置的仪器**，外加一组不绑定仪器的工作流步骤。</summary>
    public ObservableCollection<ProcessDeviceViewModel> Devices { get; } = new();

    /// <summary>中间的主工序列（不含启动/收尾，那两条在侧边竖栏里）。</summary>
    public ObservableCollection<ProcessSequenceViewModel> Lanes { get; } = new();

    public RelayCommand AddWorkcellProcessCommand { get; }

    public RelayCommand AddLaneCommand { get; }

    public RelayCommand RemoveLaneCommand { get; }

    public RelayCommand RemoveStepCommand { get; }

    public RelayCommand MoveStepUpCommand { get; }

    public RelayCommand MoveStepDownCommand { get; }

    /// <summary>展开/收起左侧一台仪器。参数是 <see cref="ProcessDeviceViewModel"/>。</summary>
    public RelayCommand ToggleDeviceCommand { get; }

    /// <summary>选中一张步骤卡片。参数是 <see cref="ProcessStepViewModel"/>。</summary>
    public RelayCommand SelectStepCommand { get; }

    public WorkcellProcessViewModel? SelectedProcess
    {
        get => _selectedProcess;
        set
        {
            if (!Set(ref _selectedProcess, value))
            {
                return;
            }

            RebuildLanes();
            RaiseCommandStates();
        }
    }

    public ProcessSequenceViewModel? SelectedLane
    {
        get => _selectedLane;
        set
        {
            if (Set(ref _selectedLane, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public ProcessStepViewModel? SelectedStep
    {
        get => _selectedStep;
        set
        {
            var previous = _selectedStep;
            if (!Set(ref _selectedStep, value))
            {
                return;
            }

            if (previous is not null)
            {
                previous.IsSelected = false;
            }

            if (value is not null)
            {
                value.IsSelected = true;
            }

            RaisePropertyChanged(nameof(HasSelectedStep));
            RaiseCommandStates();
        }
    }

    public bool HasSelectedStep => SelectedStep is not null;

    /// <summary>打开了方法但一个工作站流程都还没建。</summary>
    public bool IsEmpty => HasProgram && Processes.Count == 0;

    public async Task LoadAsync()
    {
        if (!_definitionsLoaded)
        {
            try
            {
                foreach (var definition in await _instruments.GetAllAsync().ConfigureAwait(true))
                {
                    _definitionsById[definition.Id] = definition;
                }
            }
            catch (Exception ex)
            {
                AppLog.Error("加载仪器目录失败", ex);
            }
            finally
            {
                _definitionsLoaded = true;
            }
        }

        Rebuild();
    }

    // ==================== 重建 ====================

    private void Rebuild()
    {
        Processes.Clear();

        if (_session.Program is { } program)
        {
            foreach (var process in program.Processes)
            {
                Processes.Add(new WorkcellProcessViewModel(process));
            }
        }

        // 选回第一条。没有就置空，下面的重建会走空分支。
        SelectedProcess = Processes.FirstOrDefault();

        RebuildDevices();

        RaisePropertyChanged(nameof(HasProgram));
        RaisePropertyChanged(nameof(IsEmpty));
        RaiseCommandStates();
    }

    /// <summary>按台面上现有的仪器重建左侧列表。</summary>
    private void RebuildDevices()
    {
        Devices.Clear();

        if (_session.Program is not { } program)
        {
            return;
        }

        // 每次重建一个快照，不订阅台面事件。让它跟着台面增量更新，
        // 等于再造一份需要同步的状态，而这类"影子状态"不同步时不会报错，
        // 只会安静地给出过时的答案。
        var index = new DeckCapabilityIndex(program.Deck, _definitionsById.Values.ToList());

        foreach (var placed in program.Deck.Instruments)
        {
            if (!_definitionsById.TryGetValue(placed.DefinitionId, out var definition))
            {
                // 台面上有这台仪器但目录里没有它的型号。台面页已经报过一次，
                // 这里不再刷屏，但也不能凭空造一个空组出来。
                continue;
            }

            // 按**能力**列动词，不按类别。按类别列的话，一台声明了控温能力的
            // 反应块会因为类别是 Reactor 而列不出"保温"，而它明明做得到。
            var operations = index.OperationsFor(placed.Id, _operations.All)
                .Select(op => new ProcessOperationViewModel(
                    op, new RelayCommand(() => AddStep(op, placed.Id))))
                .ToList();

            Devices.Add(new ProcessDeviceViewModel(
                placed.Id, placed.InstanceName, definition.Category.ToString(), operations));
        }

        // 不绑定仪器的工作流步骤单列一组，永远在最后。
        var workflow = _operations.GetWorkflowOperations()
            .Select(op => new ProcessOperationViewModel(
                op, new RelayCommand(() => AddStep(op, instrumentId: null))))
            .ToList();

        if (workflow.Count > 0)
        {
            Devices.Add(new ProcessDeviceViewModel(
                null, "工作流", InstrumentCategory.Misc.ToString(), workflow));
        }
    }

    private void RebuildLanes()
    {
        Lanes.Clear();
        SelectedStep = null;

        if (SelectedProcess is not { } process)
        {
            SelectedLane = null;
            return;
        }

        foreach (var lane in process.Model.Sequences)
        {
            Lanes.Add(BuildLane(lane));
        }

        SelectedLane = Lanes.FirstOrDefault();
        RaisePropertyChanged(nameof(IsEmpty));
    }

    private ProcessSequenceViewModel BuildLane(ProcessSequence model)
    {
        var lane = new ProcessSequenceViewModel(model);

        foreach (var step in model.Steps)
        {
            lane.Steps.Add(BuildStep(step));
        }

        lane.RaiseStepsChanged();
        return lane;
    }

    private ProcessStepViewModel BuildStep(ProcessStep step)
    {
        var operation = _operations.Find(step.OperationId);

        string? instrumentName = null;
        var categoryKey = InstrumentCategory.Misc.ToString();

        if (step.InstrumentId is { } instrumentId
            && _session.Program?.Deck.Find(instrumentId) is { } placed)
        {
            instrumentName = placed.InstanceName;

            if (_definitionsById.TryGetValue(placed.DefinitionId, out var definition))
            {
                categoryKey = definition.Category.ToString();
            }
        }
        else if (operation is not null)
        {
            categoryKey = operation.Category.ToString();
        }

        return new ProcessStepViewModel(step, operation, instrumentName, categoryKey);
    }

    // ==================== 编辑 ====================

    private void AddWorkcellProcess()
    {
        if (_session.Program is not { } program)
        {
            return;
        }

        var name = $"工作站流程 {program.Processes.Count + 1}";
        var process = new CoreWorkcellProcess(Guid.NewGuid(), name);

        // 新建的流程先给一条空的主工序。一个连列都没有的流程页无从下手。
        process.Sequences.Add(new ProcessSequence(Guid.NewGuid(), "主工序 1"));

        program.Processes.Add(process);

        var viewModel = new WorkcellProcessViewModel(process);
        Processes.Add(viewModel);
        SelectedProcess = viewModel;

        RaisePropertyChanged(nameof(IsEmpty));
        AppLog.Info($"新建工作站流程 {name}");
    }

    private void AddLane()
    {
        if (SelectedProcess is not { } process)
        {
            return;
        }

        var model = new ProcessSequence(
            Guid.NewGuid(), process.Model.SuggestSequenceName("主工序"));

        process.Model.Sequences.Add(model);

        var lane = BuildLane(model);
        Lanes.Add(lane);
        SelectedLane = lane;
    }

    private void RemoveLane()
    {
        if (SelectedLane is not { IsRemovable: true } lane || SelectedProcess is not { } process)
        {
            return;
        }

        process.Model.Sequences.Remove(lane.Model);
        Lanes.Remove(lane);

        SelectedStep = null;
        SelectedLane = Lanes.FirstOrDefault();
    }

    /// <summary>把一个操作追加到当前选中的列。</summary>
    private void AddStep(ProcessOperation operation, Guid? instrumentId)
    {
        if (SelectedLane is not { } lane)
        {
            // 没有选中的列时不静默丢弃——说清楚为什么没反应。
            AppLog.Warn($"没有选中的流程列，{operation.DisplayName} 没有添加");
            return;
        }

        var model = new ProcessStep(Guid.NewGuid(), operation.Id)
        {
            InstrumentId = instrumentId,
            DisplayName = operation.DisplayName,

            // 时序等级取操作自带的默认。滴加、淬灭这类默认就是硬时序——
            // 指望用户自己记得回来调高，等于指望没人会忘。
            Timing = StepTiming.Unspecified with { Tolerance = operation.DefaultTolerance }
        };

        lane.Model.Steps.Add(model);

        var step = BuildStep(model);
        lane.Steps.Add(step);
        lane.RaiseStepsChanged();

        SelectedStep = step;
        AppLog.Info($"在「{lane.Name}」追加步骤 {operation.DisplayName}");
    }

    private void RemoveStep()
    {
        if (SelectedStep is not { } step || FindLaneOf(step) is not { } lane)
        {
            return;
        }

        var model = lane.Model.Steps.FirstOrDefault(s => s.Id == step.Id);
        if (model is not null)
        {
            lane.Model.Steps.Remove(model);
        }

        lane.Steps.Remove(step);
        lane.RaiseStepsChanged();

        SelectedStep = null;
    }

    private bool CanMoveStep(int delta)
    {
        if (SelectedStep is not { } step || FindLaneOf(step) is not { } lane)
        {
            return false;
        }

        var index = lane.Steps.IndexOf(step) + delta;
        return index >= 0 && index < lane.Steps.Count;
    }

    /// <summary>
    /// 在列内上下移动选中的步骤。
    /// </summary>
    /// <remarks>
    /// 顺序就是板子经历的顺序，所以模型和视图两边必须同步移动，
    /// 只动一边会让界面上看到的顺序和实际跑的顺序不一致——这类不一致最难查。
    /// </remarks>
    private void MoveStep(int delta)
    {
        if (SelectedStep is not { } step || FindLaneOf(step) is not { } lane)
        {
            return;
        }

        var from = lane.Steps.IndexOf(step);
        var to = from + delta;

        if (from < 0 || to < 0 || to >= lane.Steps.Count)
        {
            return;
        }

        lane.Steps.Move(from, to);

        var model = lane.Model.Steps.FirstOrDefault(s => s.Id == step.Id);
        if (model is not null)
        {
            lane.Model.Steps.Move(lane.Model.Steps.IndexOf(model), to);
        }

        RaiseCommandStates();
    }

    private ProcessSequenceViewModel? FindLaneOf(ProcessStepViewModel step)
        => Lanes.FirstOrDefault(l => l.Steps.Contains(step));

    private void RaiseCommandStates()
    {
        AddWorkcellProcessCommand.RaiseCanExecuteChanged();
        AddLaneCommand.RaiseCanExecuteChanged();
        RemoveLaneCommand.RaiseCanExecuteChanged();
        RemoveStepCommand.RaiseCanExecuteChanged();
        MoveStepUpCommand.RaiseCanExecuteChanged();
        MoveStepDownCommand.RaiseCanExecuteChanged();
    }
}

/// <summary>顶部下拉里的一条工作站流程。</summary>
public sealed class WorkcellProcessViewModel
{
    public WorkcellProcessViewModel(CoreWorkcellProcess model) => Model = model;

    public CoreWorkcellProcess Model { get; }

    public string Name => Model.Name;

    public override string ToString() => Name;
}
