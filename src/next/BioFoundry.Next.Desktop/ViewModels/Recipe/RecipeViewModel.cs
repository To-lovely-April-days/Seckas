using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Desktop.Mvvm;
using CoreRecipe = BioFoundry.Next.Core.Recipes.Recipe;
using CoreRecipeStep = BioFoundry.Next.Core.Recipes.RecipeStep;
using CoreRecipeVariable = BioFoundry.Next.Core.Recipes.RecipeVariable;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>
/// 配方页——把 SOP 写成带变量的模板。
/// </summary>
/// <remarks>
/// 三栏，照原型：
///   左  动词库：全部 SOP 动词，点一下插到当前步骤之后
///   中  步骤表 + 底部参数面板（参数 / 校验两个页签）
///   右  变量表 + 变量编辑器
///
/// <b>这一页是整个产品的主战场。</b>目标是让客户的工程师能自己完成常见修改，
/// 而不是每次都请我们改。所以这一页上每一处都要回答"我能不能动这里"：
/// 变量上的「批次可覆盖」标签、参数里的变量胶囊、校验页签里的处置办法，
/// 说的都是同一件事。
///
/// 左栏<b>不按台面上的设备过滤</b>——配方是模板，要能拷到别的工作站去跑。
/// 台面上有没有设备能做，是运行前检查那一关的事（第三刀的 ReadinessValidator）。
/// </remarks>
public sealed class RecipeViewModel : ObservableObject
{
    private readonly IWorkcellSession _session;
    private readonly IProcessOperationCatalog _operations;

    private CoreRecipe? _recipe;
    private RecipeStepViewModel? _selectedStep;
    private RecipeVariableViewModel? _selectedVariable;
    private VariableEditorViewModel? _variableEditor;
    private bool _previewValues;
    private int _panelTab;

    private readonly EditStack _edits = new();

    public RecipeViewModel(IWorkcellSession session, IProcessOperationCatalog operations)
    {
        _session = session;
        _operations = operations;

        // 按"要不要设备"分成两组。SOP 动词回答"对物料做什么"，
        // 逻辑指令回答"接下来做什么"——混在一个库里很难找。
        // 判据用现成的 IsWorkflow（RequiredCapability 为空），不另设标志位。
        foreach (var operation in _operations.All)
        {
            var captured = operation;
            var item = new TaskLibraryItemViewModel(
                captured, new RelayCommand(() => AddStep(captured), () => _recipe is not null));

            (captured.IsWorkflow ? LogicTasks : Tasks).Add(item);
        }

        NewRecipeCommand = new RelayCommand(NewRecipe, () => HasProgram);
        DuplicateRecipeCommand = new RelayCommand(DuplicateRecipe, () => _recipe is not null);
        DeleteRecipeCommand = new RelayCommand(DeleteRecipe, () => _recipe is not null);

        RemoveStepCommand = new RelayCommand(RemoveStep, () => SelectedStep is not null);
        MoveStepUpCommand = new RelayCommand(() => MoveStep(-1), () => CanMoveStep(-1));
        MoveStepDownCommand = new RelayCommand(() => MoveStep(1), () => CanMoveStep(1));

        AddVariableCommand = new RelayCommand(AddVariable, () => _recipe is not null);
        RemoveVariableCommand = new RelayCommand(RemoveVariable, () => SelectedVariable is not null);

        SelectStepCommand = new RelayCommand(parameter =>
        {
            if (parameter is RecipeStepViewModel step)
            {
                SelectedStep = step;
            }
        });

        SelectVariableCommand = new RelayCommand(parameter =>
        {
            if (parameter is RecipeVariableViewModel variable)
            {
                SelectedVariable = variable;
            }
        });

        SelectTabCommand = new RelayCommand(parameter =>
        {
            if (parameter is string text && int.TryParse(text, out var index))
            {
                PanelTab = index;
            }
        });

        UndoCommand = new RelayCommand(_edits.Undo, () => _edits.CanUndo);
        RedoCommand = new RelayCommand(_edits.Redo, () => _edits.CanRedo);

        _edits.Changed += (_, _) =>
        {
            UndoCommand.RaiseCanExecuteChanged();
            RedoCommand.RaiseCanExecuteChanged();
            RaisePropertyChanged(nameof(UndoHint));
            RaisePropertyChanged(nameof(RedoHint));
        };

        _session.ProgramChanged += (_, _) => Rebuild();
    }

    public RelayCommand UndoCommand { get; }

    public RelayCommand RedoCommand { get; }

    /// <summary>按之前就告诉人会退回什么。「撤销」两个字本身不含信息量。</summary>
    public string UndoHint => _edits.UndoLabel is { } label ? $"撤销：{label}" : "没有可撤销的操作";

    public string RedoHint => _edits.RedoLabel is { } label ? $"重做：{label}" : "没有可重做的操作";

    public bool HasProgram => _session.Program is not null;

    /// <summary>顶部下拉：方法里的全部配方版本。</summary>
    public ObservableCollection<RecipeSummaryViewModel> Recipes { get; } = new();

    /// <summary>左栏 SOP 动词库：对物料做什么。</summary>
    public ObservableCollection<TaskLibraryItemViewModel> Tasks { get; } = new();

    /// <summary>
    /// 左栏逻辑指令：接下来做什么。
    /// </summary>
    /// <remarks>
    /// 不绑定硬件的那些——标记、条件跳转、重复、进入安全态、报警、
    /// 抛出异常、等待放行、记录检查点、结束程序。
    ///
    /// <b>「重复」是块，装着它要重复的步骤。</b>原来靠标记 + 回跳表达，
    /// 那是汇编的写法：读的人得在脑子里把循环体拼回来，也没法把一步放进循环里。
    ///
    /// 条件分支还是标记 + 条件跳转，暂时没改成块。
    /// 化学流程里的分支绝大多数是"到终点就往下、没到就再等一轮"这种回跳，
    /// 而那种回跳用「重复 · 先做后判断」表达得更直白。
    /// 真出现需要 if / else 两条并行支路的场景，再把它也做成块。
    /// </remarks>
    public ObservableCollection<TaskLibraryItemViewModel> LogicTasks { get; } = new();

    /// <summary>
    /// 宏任务库——<b>本方法里其它的配方</b>。点一下插一步「运行过程」去调用它。
    /// </summary>
    /// <remarks>
    /// 原型里这是一份写死的名单（铃木偶联、还原胺化…）。落到我们的模型上，
    /// 一段"可以被别人调用的成套操作"就是一份配方，没有第二种东西。
    /// 另造一套宏定义等于让同一件事有两个来源，而两个来源迟早会不一致。
    ///
    /// 当前正在编的这一份不列出来：配方调用自己就是无限递归，
    /// 而它要到展开的时候才炸——那时候批次已经建好了。
    /// </remarks>
    public ObservableCollection<MacroLibraryItemViewModel> Macros { get; } = new();

    public bool HasMacros => Macros.Count > 0;

    /// <summary>中间的步骤表。</summary>
    public ObservableCollection<RecipeStepViewModel> Steps { get; } = new();

    /// <summary>右栏变量表。</summary>
    public ObservableCollection<RecipeVariableViewModel> Variables { get; } = new();

    /// <summary>底部「参数」分区：动词声明的参数。</summary>
    public ObservableCollection<StepParameterViewModel> Parameters { get; } = new();

    /// <summary>
    /// 底部「时序」分区：三个时长。
    /// </summary>
    /// <remarks>
    /// 和参数分开成两个分区，照原型 <c>.fs</c> 的做法——
    /// 「加多少料」和「多久加完」是两类不同的约束：前者是化学配比，
    /// 后者决定调度器能不能把这一步排进去。摆在一起填，人会把它们当成一回事。
    /// </remarks>
    public ObservableCollection<StepParameterViewModel> Timings { get; } = new();

    /// <summary>底部「校验」页签的内容。</summary>
    public ObservableCollection<RecipeIssueViewModel> Issues { get; } = new();

    public RelayCommand NewRecipeCommand { get; }

    public RelayCommand DuplicateRecipeCommand { get; }

    public RelayCommand DeleteRecipeCommand { get; }

    public RelayCommand RemoveStepCommand { get; }

    public RelayCommand MoveStepUpCommand { get; }

    public RelayCommand MoveStepDownCommand { get; }

    public RelayCommand AddVariableCommand { get; }

    public RelayCommand RemoveVariableCommand { get; }

    public RelayCommand SelectStepCommand { get; }

    public RelayCommand SelectVariableCommand { get; }

    public RelayCommand SelectTabCommand { get; }

    private RecipeSummaryViewModel? _selectedRecipe;

    public RecipeSummaryViewModel? SelectedRecipe
    {
        get => _selectedRecipe;
        set
        {
            if (!Set(ref _selectedRecipe, value))
            {
                return;
            }

            _recipe = value?.Model;

            // 换了配方就清栈：跨配方撤销退回去的是另一份配方的状态，那是错的。
            _edits.Clear();
            RebuildRecipe();
        }
    }

    public RecipeStepViewModel? SelectedStep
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

            // 换一步去编就是一次新的编辑，不再和上一格的连续输入合并。
            _edits.Break();

            RaisePropertyChanged(nameof(HasSelectedStep));
            RaisePropertyChanged(nameof(ParameterTabText));
            RaisePropertyChanged(nameof(SelectedStepTitle));
            RaisePropertyChanged(nameof(SelectedStepNote));
            RaisePropertyChanged(nameof(SelectedCapability));
            RaisePropertyChanged(nameof(ToleranceOptions));
            RaisePropertyChanged(nameof(SelectedTolerance));
            RebuildParameters();
            RaiseCommandStates();
        }
    }

    public RecipeVariableViewModel? SelectedVariable
    {
        get => _selectedVariable;
        set
        {
            var previous = _selectedVariable;
            if (!Set(ref _selectedVariable, value))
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

            VariableEditor = value is null || _recipe is null
                ? null
                : new VariableEditorViewModel(_recipe, value.Model, _edits, OnVariableEdited);

            RaisePropertyChanged(nameof(HasSelectedVariable));
            RaiseCommandStates();
        }
    }

    /// <summary>右栏下半部分的变量编辑器。没选中变量时为 null。</summary>
    public VariableEditorViewModel? VariableEditor
    {
        get => _variableEditor;
        private set
        {
            if (Set(ref _variableEditor, value))
            {
                RaisePropertyChanged(nameof(HasVariableEditor));
            }
        }
    }

    public bool HasVariableEditor => _variableEditor is not null;

    public bool HasSelectedStep => _selectedStep is not null;

    public bool HasSelectedVariable => _selectedVariable is not null;

    public bool HasRecipe => _recipe is not null;

    /// <summary>打开了方法但一份配方都还没建。</summary>
    public bool IsEmpty => HasProgram && Recipes.Count == 0;

    /// <summary>
    /// 代入默认值预览。
    /// </summary>
    /// <remarks>
    /// 关着的时候参数列显示 <c>{反应温度}</c>（蓝色胶囊），
    /// 开着的时候显示 <c>80</c>（绿色胶囊）。
    /// 两种视图各有用处：编模板时要看见引用，交付前要看见实际会跑成什么样。
    /// </remarks>
    public bool PreviewValues
    {
        get => _previewValues;
        set
        {
            if (Set(ref _previewValues, value))
            {
                RefreshSteps();
            }
        }
    }

    /// <summary>底部面板页签：0 参数，1 校验。</summary>
    public int PanelTab
    {
        get => _panelTab;
        set
        {
            if (Set(ref _panelTab, value))
            {
                RaisePropertyChanged(nameof(IsParameterTab));
                RaisePropertyChanged(nameof(IsIssueTab));
            }
        }
    }

    public bool IsParameterTab => PanelTab == 0;

    /// <summary>
    /// 参数页签的标题。
    /// </summary>
    /// <remarks>
    /// 原型上这里写的是动词名（「固体加料」），不是笼统的「参数」。
    /// 页签写着当前在编哪一步，比写「参数」多给一条信息，而且不占额外的地方。
    /// </remarks>
    public string ParameterTabText => _selectedStep?.OperationName ?? "参数";

    public bool IsIssueTab => PanelTab == 1;

    public string IssueTabText => Issues.Count == 0 ? "校验" : $"校验 {Issues.Count}";

    /// <summary>
    /// 有没有问题要报。
    /// </summary>
    /// <remarks>
    /// 单独一个布尔，不在 XAML 里写 <c>{Binding !Issues.Count}</c>——
    /// Avalonia 的 <c>!</c> 取反要的是布尔值，整数转不过去，
    /// 而转换失败在绑定层是<b>静默的</b>：那一块就永远不显示，也不会有任何提示。
    /// </remarks>
    public bool HasIssues => Issues.Count > 0;

    public bool HasErrors => Issues.Any(i => i.IsError);

    public string VariableSummary => _recipe is null
        ? string.Empty
        : $"{_recipe.Variables.Count} 个 · {_recipe.Variables.Count(v => v.IsBatchEditable)} 个批次可覆盖";

    public string SelectedStepTitle => _selectedStep?.OperationName ?? "没有选中步骤";

    public string SelectedStepNote
    {
        get => _selectedStep?.Model.Note ?? string.Empty;
        set
        {
            if (_selectedStep is { } step && !string.Equals(step.Model.Note, value, StringComparison.Ordinal))
            {
                step.Model.Note = value ?? string.Empty;
                RaisePropertyChanged();
                Revalidate();
            }
        }
    }

    /// <summary>这一步需要什么能力。<b>写能力，不写设备型号</b>——写死型号，换一台设备方法就得重写。</summary>
    public string SelectedCapability => _selectedStep?.Operation?.RequiredCapability ?? "不绑定硬件";

    public IReadOnlyList<string> ToleranceOptions { get; } = ["可随调度器安排", "有上下限，超了报警", "硬约束，排不进就不许开跑"];

    public string SelectedTolerance
    {
        get => _selectedStep is { } step ? ToleranceText(step.Model.Tolerance) : ToleranceOptions[1];
        set
        {
            if (_selectedStep is not { } step)
            {
                return;
            }

            var tolerance = ToleranceOf(value);
            if (step.Model.Tolerance == tolerance)
            {
                return;
            }

            step.Model.Tolerance = tolerance;
            RaisePropertyChanged();
            Revalidate();
        }
    }

    public Task LoadAsync()
    {
        Rebuild();
        return Task.CompletedTask;
    }

    // ==================== 重建 ====================

    private void Rebuild()
    {
        Recipes.Clear();

        if (_session.Program is { } program)
        {
            foreach (var recipe in program.Recipes)
            {
                Recipes.Add(new RecipeSummaryViewModel(recipe));
            }
        }

        SelectedRecipe = Recipes.FirstOrDefault();

        RaisePropertyChanged(nameof(HasProgram));
        RaisePropertyChanged(nameof(IsEmpty));
        RaiseCommandStates();
    }

    private void RebuildRecipe()
    {
        foreach (var step in Steps)
        {
            step.Detach();
        }

        foreach (var variable in Variables)
        {
            variable.Detach();
        }

        Steps.Clear();
        Variables.Clear();
        SelectedStep = null;
        SelectedVariable = null;

        if (_recipe is { } recipe)
        {
            AddStepRows(recipe.Steps, string.Empty, 0);

            foreach (var variable in recipe.Variables)
            {
                Variables.Add(new RecipeVariableViewModel(variable));
            }
        }

        RefreshSteps();
        SelectedStep = Steps.FirstOrDefault();

        RebuildMacros();

        RaisePropertyChanged(nameof(HasRecipe));
        RaisePropertyChanged(nameof(IsEmpty));
        RaisePropertyChanged(nameof(VariableSummary));
        Revalidate();
        RaiseCommandStates();
    }

    /// <summary>宏任务库 = 本方法里除当前配方之外的全部配方。</summary>
    private void RebuildMacros()
    {
        Macros.Clear();

        if (_session.Program is { } program)
        {
            foreach (var other in program.Recipes.Where(r => r != _recipe))
            {
                var captured = other;
                Macros.Add(new MacroLibraryItemViewModel(
                    captured, new RelayCommand(() => AddMacro(captured))));
            }
        }

        RaisePropertyChanged(nameof(HasMacros));
    }

    /// <summary>插一步「运行过程」，过程名填成被调用配方的名字。</summary>
    private void AddMacro(CoreRecipe called)
    {
        if (_operations.Find(MacroOperationId) is not { } operation)
        {
            AppLog.Warn($"动词目录里没有 {MacroOperationId}，宏任务插不进去");
            return;
        }

        AddStep(operation, step =>
        {
            step.SetArgument("过程名", called.Name);
            step.Note = $"调用配方 {called.Name} v{called.Version}";
        });
    }

    private const string MacroOperationId = "workflow.run-procedure";

    /// <summary>重算每一步的参数列。变量改了、预览开关变了、值改了都要走这里。</summary>
    private void RefreshSteps()
    {
        var values = PreviewValues ? DefaultValues() : null;

        foreach (var step in Steps)
        {
            step.Refresh(FindVariable, values);
        }
    }

    /// <summary>预览用的取值：全部取变量的默认值。必填的没有默认值，显示成空。</summary>
    private IReadOnlyDictionary<string, string> DefaultValues()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        if (_recipe is { } recipe)
        {
            foreach (var variable in recipe.Variables)
            {
                values[variable.Key] = ValueCheck.Normalize(variable, variable.DefaultValue);
            }
        }

        return values;
    }

    private CoreRecipeVariable? FindVariable(string key) => _recipe?.FindVariable(key);

    // ==================== 底部参数面板 ====================

    private void RebuildParameters()
    {
        Parameters.Clear();
        Timings.Clear();

        if (_selectedStep is not { } view || view.Operation is not { } operation)
        {
            RaisePropertyChanged(nameof(HasParameters));
            return;
        }

        var step = view.Model;
        var options = VariableTokens();

        // 只摆当前走法下用得上的格子。「重复」按固定次数走时，
        // 条件和位号组不该出现——五个格子一起摆出来，填的人得先猜哪几个和自己有关，
        // 而猜错的那几个会被真的填上值，之后谁也说不清这一步按什么跑。
        foreach (var parameter in operation.Parameters.Where(p => p.AppliesTo(step.Arguments)))
        {
            var key = parameter.Key;

            Parameters.Add(new StepParameterViewModel(
                key,
                parameter.DisplayName,
                parameter.Kind,
                parameter.Unit,
                parameter.IsRequired,
                parameter.Note,
                parameter.Choices ?? Array.Empty<string>(),
                options,
                () => step.Arguments.TryGetValue(key, out var value) ? value : string.Empty,
                value =>
                {
                    var before = step.Arguments.TryGetValue(key, out var old) ? old : string.Empty;
                    step.SetArgument(key, value);

                    _edits.Push($"改「{parameter.DisplayName}」",
                        () => { step.SetArgument(key, before); ReloadAfterUndo(); },
                        () => { step.SetArgument(key, value); ReloadAfterUndo(); },
                        $"arg:{step.Id}:{key}");

                    OnStepEdited();

                    // 有别的参数依赖这一项的取值（「重复」的方式决定摆哪几个格子），
                    // 就把面板重新摆一遍。不重摆的话，切到「先判断后做」之后
                    // 条件那一格不会出现，人只会以为这个走法没法填条件。
                    if (operation.Parameters.Any(o =>
                            string.Equals(o.OnlyWhenKey, key, StringComparison.Ordinal)))
                    {
                        RebuildParameters();
                    }
                }));
        }

        Timings.Add(Duration("目标时长", () => step.Duration, v => step.Duration = v, options,
            "整段可以是一个变量，例如 {滴加时间}"));
        Timings.Add(Duration("时长下限", () => step.MinimumDuration, v => step.MinimumDuration = v, options, null));
        Timings.Add(Duration("时长上限", () => step.MaximumDuration, v => step.MaximumDuration = v, options, null));

        RaisePropertyChanged(nameof(HasParameters));
    }

    /// <summary>这个动词有要填的参数。没有的话那一块分区整个不显示，而不是留一个空框。</summary>
    public bool HasParameters => Parameters.Count > 0;

    private StepParameterViewModel Duration(
        string label, Func<string> read, Action<string> write, IReadOnlyList<string> options, string? note)
        => new(label, label, ValueKind.Duration, null, false, note,
            Array.Empty<string>(), options, read,
            value =>
            {
                var before = read();
                write(value);

                _edits.Push($"改「{label}」",
                    () => { write(before); ReloadAfterUndo(); },
                    () => { write(value); ReloadAfterUndo(); },
                    $"dur:{label}");

                OnStepEdited();
            });

    /// <summary>可以插进参数里的变量引用。</summary>
    private IReadOnlyList<string> VariableTokens()
        => _recipe is null
            ? Array.Empty<string>()
            : _recipe.Variables.Select(v => "{" + v.Key + "}").ToList();

    /// <summary>
    /// 撤销/重做改的是模型，界面上的输入框拿不到通知，要主动重读。
    /// </summary>
    /// <remarks>
    /// 不重读的话，撤销之后模型已经退回去了、格子里还显示着旧文字——
    /// 而下一次编辑会以格子里那个值为准，把刚撤销掉的改动又写回去。
    /// </remarks>
    private void ReloadAfterUndo()
    {
        foreach (var parameter in Parameters)
        {
            parameter.Reload();
        }

        foreach (var timing in Timings)
        {
            timing.Reload();
        }

        RefreshSteps();
        Revalidate();
    }

    private void OnStepEdited()
    {
        RefreshSteps();
        Revalidate();
    }

    /// <summary>
    /// 变量的某个属性改了。
    /// </summary>
    /// <remarks>
    /// <b>不重建变量列表，也不重建变量编辑器。</b>
    /// 重建会把视图上绑在 <see cref="VariableEditor"/> 的整棵子树换掉，
    /// 于是在「显示名」里每打一个字，输入框就失焦一次——这一栏根本没法用。
    ///
    /// 行不用重建：<see cref="RecipeVariableViewModel"/> 订阅了模型的
    /// <c>Changed</c>，自己会更新。要重建的只有增删两种情况，
    /// 那两处各自维护集合（见 <see cref="RebuildVariableRows"/>）。
    /// </remarks>
    private void OnVariableEdited()
    {
        // 改名之后步骤模板里的引用已经被 Recipe.RenameVariable 一起改过，
        // 这里把参数列重算一遍就够了。
        RefreshSteps();
        RebuildParameters();
        RaisePropertyChanged(nameof(VariableSummary));
        Revalidate();
    }

    /// <summary>增删变量之后重建行。只有集合本身变了才需要走这条路。</summary>
    private void RebuildVariableRows()
    {
        foreach (var variable in Variables)
        {
            variable.Detach();
        }

        Variables.Clear();

        if (_recipe is { } recipe)
        {
            foreach (var variable in recipe.Variables)
            {
                Variables.Add(new RecipeVariableViewModel(variable));
            }
        }

        // 重建之后原来那个选中项已经不在列表里了，按 Id 找回来。
        var selectedId = _selectedVariable?.Model.Id;
        _selectedVariable = null;
        SelectedVariable = Variables.FirstOrDefault(v => v.Model.Id == selectedId);

        OnVariableEdited();
        RaiseCommandStates();
    }

    // ==================== 校验 ====================

    private void Revalidate()
    {
        Issues.Clear();

        if (_recipe is { } recipe)
        {
            foreach (var issue in RecipeValidator.Validate(recipe, _operations))
            {
                Issues.Add(new RecipeIssueViewModel(issue, RevealCommandFor(issue)));
            }
        }

        RaisePropertyChanged(nameof(IssueTabText));
        RaisePropertyChanged(nameof(HasIssues));
        RaisePropertyChanged(nameof(HasErrors));
    }

    /// <summary>点一条问题就跳到出问题的地方。跳不过去的返回 null，界面上不显示"定位"。</summary>
    private RelayCommand? RevealCommandFor(RecipeIssue issue)
    {
        if (issue.StepId is { } stepId)
        {
            return new RelayCommand(() =>
            {
                if (Steps.FirstOrDefault(s => s.Model.Id == stepId) is { } step)
                {
                    SelectedStep = step;
                    PanelTab = 0;
                }
            });
        }

        if (issue.VariableKey is { } key && !string.IsNullOrWhiteSpace(key))
        {
            return new RelayCommand(() =>
            {
                if (Variables.FirstOrDefault(v => v.Key == key) is { } variable)
                {
                    SelectedVariable = variable;
                }
            });
        }

        return null;
    }

    // ==================== 编辑 ====================

    private void NewRecipe()
    {
        if (_session.Program is not { } program)
        {
            return;
        }

        var id = Guid.NewGuid();
        var recipe = new CoreRecipe(id, Guid.NewGuid(), SuggestName(program));

        program.Recipes.Add(recipe);

        var summary = new RecipeSummaryViewModel(recipe);
        Recipes.Add(summary);
        SelectedRecipe = summary;

        RaisePropertyChanged(nameof(IsEmpty));
        RaiseCommandStates();
    }

    private static string SuggestName(Core.Programs.WorkcellProgram program)
    {
        const string baseName = "新配方";

        if (program.Recipes.All(r => r.Name != baseName))
        {
            return baseName;
        }

        for (var n = 2; ; n++)
        {
            var candidate = $"{baseName} {n}";
            if (program.Recipes.All(r => r.Name != candidate))
            {
                return candidate;
            }
        }
    }

    /// <summary>
    /// 另存为下一个版本。
    /// </summary>
    /// <remarks>
    /// 已批准的配方要改就走这条路——直接改会让签名对不上。
    /// 变量与步骤的 Id 原样保留，好让两个版本能摆在一起逐条对比。
    /// </remarks>
    private void DuplicateRecipe()
    {
        if (_session.Program is not { } program || _recipe is not { } source)
        {
            return;
        }

        var next = source.CreateNextVersion(Guid.NewGuid());
        program.Recipes.Add(next);

        var summary = new RecipeSummaryViewModel(next);
        Recipes.Add(summary);
        SelectedRecipe = summary;

        RaiseCommandStates();
    }

    /// <summary>
    /// 删除配方。
    /// </summary>
    /// <remarks>
    /// 被批次引用着的不能删——删了之后那个批次就说不清是按什么跑的。
    /// 这里只是不做，界面上按钮的 ToolTip 会说明原因。
    /// </remarks>
    private void DeleteRecipe()
    {
        if (_session.Program is not { } program || _recipe is not { } recipe)
        {
            return;
        }

        if (program.Batches.Any(b => b.RecipeId == recipe.Id))
        {
            return;
        }

        program.Recipes.Remove(recipe);

        if (Recipes.FirstOrDefault(r => r.Model == recipe) is { } summary)
        {
            Recipes.Remove(summary);
        }

        SelectedRecipe = Recipes.FirstOrDefault();
        RaisePropertyChanged(nameof(IsEmpty));
        RaiseCommandStates();
    }

    /// <summary>配方被批次引用着，删不了。界面据此给出说明而不是一个点了没反应的按钮。</summary>
    public string? DeleteRecipeHint
    {
        get
        {
            if (_session.Program is not { } program || _recipe is not { } recipe)
            {
                return null;
            }

            var count = program.Batches.Count(b => b.RecipeId == recipe.Id);
            return count == 0 ? null : $"被 {count} 个批次引用，不能删除";
        }
    }

    private void AddStep(ProcessOperation operation, Action<CoreRecipeStep>? customize = null)
    {
        if (_recipe is not { } recipe)
        {
            return;
        }

        var step = new CoreRecipeStep(Guid.NewGuid(), operation.Id)
        {
            // 时序等级取动词自带的默认。滴加、淬灭这类默认就是硬约束——
            // 指望用户自己想起来去调高，等于指望没人会忘。
            Tolerance = operation.DefaultTolerance
        };

        // 参数里有缺省值的先填上，省得每一步都从空白开始。
        // <b>分两趟。</b>条件参数是否适用，取决于它依赖的那一项的取值——
        // 一趟走完的话，「次数」在「方式」还没填上时就被判成不适用，
        // 于是新插入的重复块连缺省的 3 轮都没有。
        var withDefault = operation.Parameters
            .Where(p => !string.IsNullOrWhiteSpace(p.DefaultValue))
            .ToList();

        foreach (var parameter in withDefault.Where(p => p.OnlyWhenKey is null))
        {
            step.SetArgument(parameter.Key, parameter.DefaultValue!);
        }

        foreach (var parameter in withDefault.Where(p => p.OnlyWhenKey is not null))
        {
            if (parameter.AppliesTo(step.Arguments))
            {
                step.SetArgument(parameter.Key, parameter.DefaultValue!);
            }
        }

        customize?.Invoke(step);

        // 插到哪一层，取决于选中的是什么：
        //   选中一个块  -> 插到块<b>里面</b>的末尾。"我要在重复里面放一个过滤"
        //                  应该是一个动作，不是先插到外面再想办法搬进去。
        //   选中块里的一步 -> 插到它后面，仍然在块里
        //   没选中     -> 顶层末尾
        var (list, at) = InsertTarget(recipe);
        list.Insert(at, step);

        _edits.Push($"插入「{operation.DisplayName}」",
            () => { list.Remove(step); RenumberSteps(); },
            () => { list.Insert(at, step); RenumberSteps(); });

        RenumberSteps();
        SelectedStep = Steps.FirstOrDefault(s => s.Model == step);
        PanelTab = 0;
    }

    private void RemoveStep()
    {
        if (_recipe is not { } recipe || _selectedStep is not { } step)
        {
            return;
        }

        // 在它自己那一层里删。用 recipe.Steps 的话，块里的步骤根本找不到，
        // IndexOf 返回 -1、Remove 什么也不做，界面上按了删除毫无反应。
        var model = step.Model;
        var parent = recipe.FindParent(model);          // 删之前拿，删完就找不到了
        var siblings = recipe.SiblingsOf(model);
        var index = siblings.IndexOf(model);
        siblings.Remove(model);

        _edits.Push($"删除「{step.OperationName}」",
            () => { siblings.Insert(index, model); RenumberSteps(); },
            () => { siblings.Remove(model); RenumberSteps(); });

        RenumberSteps();

        // 删完选谁：同一层里顶上来的那一个；这一层空了就退到它所在的块。
        //
        // <b>不能拿 index 去 Steps 里取。</b>index 是它在<b>兄弟列表</b>里的位置，
        // 而 Steps 是摊平之后的显示行——嵌套之后这两个下标早就不是一回事了。
        // 删掉块里的一步会跳去选中一个毫不相干的行，而那一步看起来完全正常。
        var next = siblings.ElementAtOrDefault(Math.Min(index, siblings.Count - 1))
                   ?? parent;

        SelectedStep = next is null
            ? Steps.FirstOrDefault()
            : Steps.FirstOrDefault(s => s.Model == next);
    }

    private bool CanMoveStep(int delta)
    {
        if (_recipe is not { } recipe || _selectedStep is not { } step)
        {
            return false;
        }

        // 只在同一层里上下移。跨层移动（拖进 / 拖出块）是拖拽的事，
        // 用箭头做的话，按一下"上移"突然掉进一个循环里，没人预料得到。
        var siblings = recipe.SiblingsOf(step.Model);
        var target = siblings.IndexOf(step.Model) + delta;
        return target >= 0 && target < siblings.Count;
    }

    private void MoveStep(int delta)
    {
        if (_recipe is not { } recipe || _selectedStep is not { } step)
        {
            return;
        }

        var siblings = recipe.SiblingsOf(step.Model);
        var index = siblings.IndexOf(step.Model);
        var target = index + delta;
        var model = step.Model;

        siblings.RemoveAt(index);
        siblings.Insert(target, model);

        _edits.Push(delta < 0 ? "上移步骤" : "下移步骤",
            () => { siblings.RemoveAt(target); siblings.Insert(index, model); RenumberSteps(); },
            () => { siblings.RemoveAt(index); siblings.Insert(target, model); RenumberSteps(); });

        RenumberSteps();
        SelectedStep = Steps.FirstOrDefault(s => s.Model == step.Model);
    }

    /// <summary>序号跟着顺序走，所以重排之后整表重建。步骤数是几十的量级，不值得做增量。</summary>
    /// <summary>
    /// 把步骤树摊平成一串行，带上层级编号和缩进深度。
    /// </summary>
    /// <remarks>
    /// <b>界面上仍然是一张平表，不是 TreeView。</b>步骤表要能一眼从头读到尾，
    /// 而树控件的默认姿势是"折起来"——把循环体折起来，正是把方法读不懂的那一半藏起来。
    /// 层级靠编号和缩进表达，展开与否不给选择。
    /// </remarks>
    private void AddStepRows(IEnumerable<CoreRecipeStep> steps, string prefix, int depth)
    {
        var number = 1;

        foreach (var step in steps)
        {
            var label = prefix.Length == 0 ? number.ToString() : $"{prefix}.{number}";
            number++;

            Steps.Add(new RecipeStepViewModel(
                step, _operations.Find(step.OperationId), label, depth));

            if (step.Children.Count > 0)
            {
                AddStepRows(step.Children, label, depth + 1);
            }
        }
    }

    /// <summary>新步骤插到哪一层的哪个位置。</summary>
    private (IList<CoreRecipeStep> List, int At) InsertTarget(CoreRecipe recipe)
    {
        if (_selectedStep is not { } selected)
        {
            return (recipe.Steps, recipe.Steps.Count);
        }

        // 选中的是块：插到块里面的末尾。这一条就是"在重复里面放一个过滤"。
        if (selected.IsContainer)
        {
            return (selected.Model.Children, selected.Model.Children.Count);
        }

        var siblings = recipe.SiblingsOf(selected.Model);
        return (siblings, siblings.IndexOf(selected.Model) + 1);
    }

    private void RenumberSteps()
    {
        foreach (var step in Steps)
        {
            step.Detach();
        }

        Steps.Clear();
        _selectedStep = null;

        if (_recipe is { } recipe)
        {
            AddStepRows(recipe.Steps, string.Empty, 0);
        }

        RefreshSteps();
        Revalidate();
        RaiseCommandStates();
    }

    private void AddVariable()
    {
        if (_recipe is not { } recipe)
        {
            return;
        }

        var key = SuggestVariableKey(recipe);
        var variable = new CoreRecipeVariable(Guid.NewGuid(), key, key, ValueKind.Number);

        recipe.Variables.Add(variable);

        _edits.Push($"新增变量「{key}」",
            () => { recipe.Variables.Remove(variable); RebuildVariableRows(); },
            () => { recipe.Variables.Add(variable); RebuildVariableRows(); });

        var view = new RecipeVariableViewModel(variable);
        Variables.Add(view);
        SelectedVariable = view;

        RaisePropertyChanged(nameof(VariableSummary));
        Revalidate();
        RaiseCommandStates();
    }

    private static string SuggestVariableKey(CoreRecipe recipe)
    {
        for (var n = 1; ; n++)
        {
            var candidate = $"变量{n}";
            if (recipe.FindVariable(candidate) is null)
            {
                return candidate;
            }
        }
    }

    /// <summary>
    /// 删除变量。
    /// </summary>
    /// <remarks>
    /// 还被步骤引用着的不删——删了之后那些步骤会指向一个不存在的变量，
    /// 而且要到展开成批次时才看得出来。界面上会说清楚被几个步骤用着。
    /// </remarks>
    private void RemoveVariable()
    {
        if (_recipe is not { } recipe || _selectedVariable is not { } variable)
        {
            return;
        }

        if (UsageCount(recipe, variable.Key) > 0)
        {
            return;
        }

        var model = variable.Model;
        var index = recipe.Variables.IndexOf(model);
        recipe.Variables.Remove(model);

        _edits.Push($"删除变量「{model.Key}」",
            () => { recipe.Variables.Insert(index, model); RebuildVariableRows(); },
            () => { recipe.Variables.Remove(model); RebuildVariableRows(); });

        variable.Detach();
        Variables.Remove(variable);

        SelectedVariable = null;
        RaisePropertyChanged(nameof(VariableSummary));
        RebuildParameters();
        Revalidate();
        RaiseCommandStates();
    }

    /// <summary>选中的变量被几个步骤引用着。删不掉时界面据此说明原因。</summary>
    public string? RemoveVariableHint
    {
        get
        {
            if (_recipe is not { } recipe || _selectedVariable is not { } variable)
            {
                return null;
            }

            var count = UsageCount(recipe, variable.Key);
            return count == 0 ? null : $"被 {count} 个步骤引用，不能删除";
        }
    }

    private static int UsageCount(CoreRecipe recipe, string key)
        => recipe.Steps.Count(s => s.References.Contains(key, StringComparer.Ordinal));

    private static string ToleranceText(TimingTolerance tolerance) => tolerance switch
    {
        TimingTolerance.Flexible => "可随调度器安排",
        TimingTolerance.Critical => "硬约束，排不进就不许开跑",
        _ => "有上下限，超了报警"
    };

    private static TimingTolerance ToleranceOf(string text) => text switch
    {
        "可随调度器安排" => TimingTolerance.Flexible,
        "硬约束，排不进就不许开跑" => TimingTolerance.Critical,
        _ => TimingTolerance.Bounded
    };

    private void RaiseCommandStates()
    {
        NewRecipeCommand.RaiseCanExecuteChanged();
        DuplicateRecipeCommand.RaiseCanExecuteChanged();
        DeleteRecipeCommand.RaiseCanExecuteChanged();
        RemoveStepCommand.RaiseCanExecuteChanged();
        MoveStepUpCommand.RaiseCanExecuteChanged();
        MoveStepDownCommand.RaiseCanExecuteChanged();
        AddVariableCommand.RaiseCanExecuteChanged();
        RemoveVariableCommand.RaiseCanExecuteChanged();

        // 三个库都要刷。拆成三个集合之后只刷 Tasks 的话，
        // 新建配方之后逻辑指令和宏任务永远是灰的——CanExecute 从来没被重新问过。
        foreach (var task in Tasks.Concat(LogicTasks))
        {
            task.AddCommand.RaiseCanExecuteChanged();
        }

        foreach (var macro in Macros)
        {
            macro.AddCommand.RaiseCanExecuteChanged();
        }

        RaisePropertyChanged(nameof(DeleteRecipeHint));
        RaisePropertyChanged(nameof(RemoveVariableHint));
    }
}

/// <summary>顶部下拉里的一项。</summary>
public sealed class RecipeSummaryViewModel
{
    public RecipeSummaryViewModel(CoreRecipe model) => Model = model;

    public CoreRecipe Model { get; }

    /// <summary>「铃木偶联 v2 · 已批准」。<b>版本号必须显示</b>——同一族的几个版本只看名字分不出来。</summary>
    public string DisplayName => $"{Model.Name} v{Model.Version} · {StatusText}";

    public string StatusText => Model.Status switch
    {
        RecipeStatus.Draft => "草稿",
        RecipeStatus.InReview => "复核中",
        RecipeStatus.Approved => Model.ApprovalBroken ? "已批准（内容被改过）" : "已批准",
        RecipeStatus.Retired => "已停用",
        _ => Model.Status.ToString()
    };
}

/// <summary>宏任务库里的一项：本方法里另一份配方。</summary>
public sealed class MacroLibraryItemViewModel
{
    public MacroLibraryItemViewModel(CoreRecipe recipe, RelayCommand addCommand)
    {
        Recipe = recipe;
        AddCommand = addCommand;
    }

    public CoreRecipe Recipe { get; }

    public string DisplayName => Recipe.Name;

    public string Tooltip => $"{Recipe.Name} v{Recipe.Version}\n插一步「运行过程」调用它";

    public RelayCommand AddCommand { get; }
}
