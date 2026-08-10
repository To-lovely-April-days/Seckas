using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Conditions;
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
    private readonly IQuantityCatalog _quantities = new BuiltInQuantityCatalog();

    private CoreRecipe? _recipe;
    private RecipeStepViewModel? _selectedStep;
    private RecipeVariableViewModel? _selectedVariable;
    private VariableEditorViewModel? _variableEditor;
    private bool _previewValues;
    private int _panelTab;

    private readonly EditStack _edits = new();

    /// <summary>
    /// 折起来的块。
    /// </summary>
    /// <remarks>
    /// <b>只存在于界面，不进配方文件。</b>折叠是"我现在想看什么"，
    /// 不是方法本身的属性——存进文件的话，另一个人打开会看到一份
    /// 按我的阅读习惯折好的方法，而他要找的东西恰好被折起来了。
    ///
    /// 默认展开。折叠是用户主动要求的动作，不是默认姿势——
    /// 一份打开就折着的方法，等于把最容易读错的那一半藏起来。
    /// </remarks>
    private readonly HashSet<Guid> _collapsed = new();

    public RecipeViewModel(IWorkcellSession session, IProcessOperationCatalog operations)
    {
        _session = session;
        _operations = operations;

        // 按"要不要设备"分成两组。SOP 动词回答"对物料做什么"，
        // 逻辑指令回答"接下来做什么"——混在一个库里很难找。
        // 判据用现成的 IsWorkflow（RequiredCapabilities 为空），不另设标志位。
        foreach (var operation in _operations.All)
        {
            var captured = operation;
            var item = new TaskLibraryItemViewModel(
                captured, new RelayCommand(() => AddStep(captured), () => _recipe is not null));

            // 「否则」不摆进库里：它不是"做一件事"，而是分支块的形状的一部分，
            // 由「否则」那个参数自动增删。摆出来的话，用户会把它拖到分支外面去，
            // 然后收到一条自己也不知道怎么惹来的错误。
            if (string.Equals(captured.Id, BlockOperations.Otherwise, StringComparison.Ordinal))
            {
                continue;
            }

            (captured.IsWorkflow ? LogicTasks : Tasks).Add(item);
        }

        NewRecipeCommand = new RelayCommand(NewRecipe, () => HasProgram);
        DuplicateRecipeCommand = new RelayCommand(DuplicateRecipe, () => _recipe is not null);
        DeleteRecipeCommand = new RelayCommand(DeleteRecipe, () => _recipe is not null);

        RemoveStepCommand = new RelayCommand(RemoveStep, () => SelectedStep is not null);
        MoveStepUpCommand = new RelayCommand(() => MoveStep(-1), () => CanMoveStep(-1));
        MoveStepDownCommand = new RelayCommand(() => MoveStep(1), () => CanMoveStep(1));
        MoveStepOutCommand = new RelayCommand(MoveStepOut, () => CanMoveStepOut);
        MoveStepIntoCommand = new RelayCommand(MoveStepInto, () => CanMoveStepInto);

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

    /// <summary>把选中的步骤挪出它所在的块，落到块的后面。</summary>
    public RelayCommand MoveStepOutCommand { get; }

    /// <summary>把选中的步骤挪进它<b>上面那个</b>块里。</summary>
    public RelayCommand MoveStepIntoCommand { get; }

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
            _collapsed.Clear();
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
                // 走撤销栈。<b>部分可撤比不能撤更糟</b>——用户改完说明按 Ctrl+Z，
                // 退回去的是上一次的参数编辑，而说明纹丝不动。
                // 连续打字合并成一条，键同参数编辑。
                var before = step.Model.Note;
                var after = value ?? string.Empty;
                var model = step.Model;

                model.Note = after;
                RaisePropertyChanged();
                Revalidate();

                _edits.Push("改步骤说明",
                    () => { model.Note = before; ReloadAfterUndo(); },
                    () => { model.Note = after; ReloadAfterUndo(); },
                    $"note:{model.Id}");
            }
        }
    }

    /// <summary>这一步需要什么能力。<b>写能力，不写设备型号</b>——写死型号，换一台设备方法就得重写。</summary>
    public string SelectedCapability => _selectedStep?.Operation?.DescribeCapabilities() ?? "不绑定硬件";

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

            var before = step.Model.Tolerance;
            var model = step.Model;

            model.Tolerance = tolerance;
            RaisePropertyChanged();
            Revalidate();

            // 不合并：换时序等级是一次结构性的决定，不是连续输入。
            _edits.Push("改超时后果",
                () => { model.Tolerance = before; ReloadAfterUndo(); },
                () => { model.Tolerance = tolerance; ReloadAfterUndo(); });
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

                    // 选「走另一支」就把那条分隔线一并放进去，不让用户自己去库里找。
                    var arms = SyncBranchArms(step, key);

                    if (arms is not null)
                    {
                        // 结构变了就不和上一次编辑合并：合并之后撤销只会退回参数值，
                        // 而那条分隔线还留在块里，两者对不上。
                        _edits.Break();
                    }

                    _edits.Push($"改「{parameter.DisplayName}」",
                        () =>
                        {
                            arms?.Undo();
                            step.SetArgument(key, before);
                            ReloadAfterUndo();
                            if (arms is not null) { RenumberSteps(); }
                        },
                        () =>
                        {
                            step.SetArgument(key, value);
                            arms?.Redo();
                            ReloadAfterUndo();
                            if (arms is not null) { RenumberSteps(); }
                        },
                        arms is null ? $"arg:{step.Id}:{key}" : null);

                    OnStepEdited();

                    if (arms is not null)
                    {
                        RenumberSteps();
                        SelectedStep = Steps.FirstOrDefault(s => s.Model == step);
                    }

                    // 有别的参数依赖这一项的取值（「重复」的方式决定摆哪几个格子），
                    // 就把不再适用的那些值清掉，再把面板重新摆一遍。
                    //
                    // <b>清值是必须的，不只是好看。</b>留着的话，上一个走法填的
                    // 「条件」在界面上彻底看不见，却照样进 References（于是那个变量
                    // 删不掉）、进 ToCanonicalString（于是签名对不上，而没人看得出
                    // 哪里变了）。看不见又有效的状态，是最难查的一类问题。
                    if (operation.Parameters.Any(o =>
                            string.Equals(o.OnlyWhenKey, key, StringComparison.Ordinal)))
                    {
                        foreach (var stale in operation.Parameters.Where(o =>
                                     string.Equals(o.OnlyWhenKey, key, StringComparison.Ordinal)
                                     && !o.AppliesTo(step.Arguments)))
                        {
                            step.SetArgument(stale.Key, null);
                        }

                        RebuildParameters();
                    }
                }));

            // 判据类的参数换成行编辑器。挂在这里而不是构造函数里，
            // 是因为编辑器要拿这一行的读写通道，那两个委托到这一步才凑齐。
            if (parameter.Kind == ValueKind.Condition)
            {
                Parameters[^1].AttachCondition(_quantities);
            }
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
        // 同样走属性清空：变量被删掉时找不回来，写字段会让下面这句被
        // "值没变"挡掉，右栏编辑器继续读写一个已经从配方里移除的变量。
        var selectedId = _selectedVariable?.Model.Id;
        SelectedVariable = null;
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

    /// <summary>
    /// 把挡着某一步的折叠全部展开。展开过就返回 true。
    /// </summary>
    /// <remarks>
    /// 不能只顺着父链找：挡住它的可能是同层前面那条折起来的「否则」，
    /// 而那条线根本不是它的祖先。改成问"谁藏着它"，两种情况一起覆盖。
    /// </remarks>
    private bool RevealAncestorsOf(Guid stepId)
    {
        if (_recipe is not { } recipe
            || _collapsed.Count == 0
            || recipe.FindStep(stepId) is not { } target)
        {
            return false;
        }

        var opened = false;

        foreach (var id in _collapsed.ToList())
        {
            if (recipe.FindStep(id) is { } holder && HiddenBy(holder).Contains(target))
            {
                opened |= _collapsed.Remove(id);
            }
        }

        return opened;
    }

    /// <summary>点一条问题就跳到出问题的地方。跳不过去的返回 null，界面上不显示"定位"。</summary>
    private RelayCommand? RevealCommandFor(RecipeIssue issue)
    {
        if (issue.StepId is { } stepId)
        {
            return new RelayCommand(() =>
            {
                // 先把它外面折着的块一层层展开。
                // 只在可见行里找的话，问题出在折起来的块里时，
                // 「定位」按钮是亮的、点下去什么也不发生——
                // 比不给这个按钮更糟：用户会以为软件卡了。
                if (RevealAncestorsOf(stepId))
                {
                    RenumberSteps();
                }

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

        // 插进折着的地方就把它展开。不展开的话新步骤没有行对象，
        // 既看不见也选不上，用户只会觉得"点了没反应"。
        // 两种情况：插进折着的块里，或者插在折起来的「否则」下面。
        if (_selectedStep is { } target
            && (ReferenceEquals(list, target.Model.Children)
                || string.Equals(target.Model.OperationId, BlockOperations.Otherwise,
                    StringComparison.Ordinal)))
        {
            _collapsed.Remove(target.Model.Id);
        }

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
    /// <b>界面上仍然是一张平表，不是 TreeView。</b>层级靠编号和缩进表达，
    /// 折叠是可选的，且默认展开——树控件的默认姿势是折起来，
    /// 那等于把方法里最容易读错的那一半先藏了。
    /// </remarks>
    private void AddStepRows(IList<CoreRecipeStep> steps, string prefix, int depth)
    {
        var number = 1;

        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            var isDivider = string.Equals(
                step.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal);

            // 谁能折：块要装着东西；<b>「否则」要后面还有步骤</b>——
            // 它是"否则那一支"的标题行，收起来收的是它下面这一段。
            var foldable = isDivider ? i < steps.Count - 1 : step.Children.Count > 0;

            // 条件不再成立就顺手把 id 摘掉。留着的话，一个折叠状态下被清空的块
            // （或者最后一步被删光的分支）永远展不开——没有折叠钮，就没人能展开它，
            // 而往里插的步骤连行对象都不会生成。这里是唯一必然走到的地方。
            if (!foldable)
            {
                _collapsed.Remove(step.Id);
            }

            var collapsed = _collapsed.Contains(step.Id);
            var label = prefix.Length == 0 ? number.ToString() : $"{prefix}.{number}";
            number++;

            Steps.Add(new RecipeStepViewModel(
                step, _operations.Find(step.OperationId), label, depth,
                foldable, collapsed, new RelayCommand(() => ToggleCollapse(step))));

            // 「否则」折起来 = 本层剩下的都不显示。那一段正好就是它这一支。
            if (isDivider && collapsed)
            {
                break;
            }

            if (step.Children.Count > 0 && !collapsed)
            {
                AddStepRows(step.Children, label, depth + 1);
            }
        }
    }

    /// <summary>一次结构性改动的互逆动作。</summary>
    private sealed record ArmChange(Action Undo, Action Redo);

    /// <summary>
    /// 「条件分支」的两支跟着「否则」这个参数走，分隔线自动增删。
    /// </summary>
    /// <remarks>
    /// <b>不让用户自己去库里找那条分隔线。</b>手动放的话，流程是：
    /// 插入分支 → 把「否则」改成走另一支 → 收到一条校验错误 → 才知道
    /// 还得去库里找一个叫「否则」的东西塞进块里。
    /// 用一条错误消息当说明书，正是这个产品要消掉的那种体验。
    ///
    /// 反过来改回「跳过」时，<b>只在另一支是空的才收掉分隔线</b>：
    /// 下面还有步骤的话，删掉分隔线等于把那几步悄悄并进"成立"那一支——
    /// 它们会从"条件不成立时做"变成"条件成立时做"，语义正好反过来，
    /// 而屏幕上只是少了一根线。这种情况留给校验器出声，由人来决定怎么办。
    /// </remarks>
    private ArmChange? SyncBranchArms(CoreRecipeStep step, string key)
    {
        if (!string.Equals(step.OperationId, BlockOperations.Branch, StringComparison.Ordinal)
            || !string.Equals(key, BranchModes.Keys.Otherwise, StringComparison.Ordinal))
        {
            return null;
        }

        step.Arguments.TryGetValue(BranchModes.Keys.Otherwise, out var mode);
        var wantsArm = string.Equals(mode, BranchModes.OtherArm, StringComparison.Ordinal);

        var divider = step.Children.FirstOrDefault(c =>
            string.Equals(c.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal));

        if (wantsArm && divider is null)
        {
            // 放在末尾：已经写好的那些步骤本来就是"条件成立时做的"，
            // 新开的这一支从这里往下。放在开头会把它们整段变成另一支。
            var added = new CoreRecipeStep(Guid.NewGuid(), BlockOperations.Otherwise);
            var at = step.Children.Count;

            step.Children.Add(added);

            return new ArmChange(
                () => step.Children.Remove(added),
                () => step.Children.Insert(Math.Min(at, step.Children.Count), added));
        }

        if (!wantsArm && divider is not null)
        {
            var at = step.Children.IndexOf(divider);

            if (at < step.Children.Count - 1)
            {
                return null;
            }

            step.Children.Remove(divider);

            return new ArmChange(
                () => step.Children.Insert(Math.Min(at, step.Children.Count), divider),
                () => step.Children.Remove(divider));
        }

        return null;
    }

    /// <summary>拖动松手时，落到目标行的哪一侧。</summary>
    public enum StepDrop
    {
        /// <summary>落在目标行前面，和它同层。</summary>
        Before,

        /// <summary>落在目标行后面，和它同层。</summary>
        After,

        /// <summary>落进目标块里面（目标必须是块）。</summary>
        Inside
    }

    /// <summary>
    /// 这一拖能不能放。
    /// </summary>
    /// <remarks>
    /// <b>最要紧的一条是"块不能拖进自己肚子里"。</b>那会把整棵子树从配方上摘下来——
    /// 它既不在顶层也不在任何祖先的孩子里，只剩自己指着自己。
    /// 界面上表现为一批步骤凭空消失，而撤销栈里那一条也还原不回来。
    /// 这种结构性损坏必须在动手之前拦住，不能靠事后校验。
    /// </remarks>
    public bool CanDropStep(RecipeStepViewModel dragged, RecipeStepViewModel target, StepDrop where)
    {
        // 按<b>模型</b>比，不按行对象比：行对象每次重建都是新的，
        // 比引用会让"拖到自己身上"在某些时刻漏过去，白走一遍搬家流程。
        if (_recipe is null || ReferenceEquals(dragged.Model, target.Model))
        {
            return false;
        }

        if (where == StepDrop.Inside && !target.IsContainer)
        {
            return false;
        }

        // 目标是自己的后代 —— 拖进去等于把自己从树上摘掉。
        return !dragged.Model.SelfAndDescendants().Contains(target.Model);
    }

    /// <summary>把拖动的那一步放到目标位置。</summary>
    public void DropStep(RecipeStepViewModel dragged, RecipeStepViewModel target, StepDrop where)
    {
        if (_recipe is not { } recipe || !CanDropStep(dragged, target, where))
        {
            return;
        }

        var from = recipe.SiblingsOf(dragged.Model);

        if (where == StepDrop.Inside)
        {
            _collapsed.Remove(target.Model.Id);
            Relocate(dragged.Model, from, target.Model.Children, 0, "拖进块里");
            return;
        }

        var to = recipe.SiblingsOf(target.Model);
        var at = to.IndexOf(target.Model) + (where == StepDrop.After ? 1 : 0);

        Relocate(dragged.Model, from, to, at, "拖动步骤");
    }

    /// <summary>
    /// 上下箭头只在同层走，进出块靠这两个。
    /// </summary>
    /// <remarks>
    /// <b>不把跨层并进上下箭头。</b>按一下"下移"突然掉进一个循环里，
    /// 没人预料得到——而循环里外差的是"做一次"还是"做三轮"，
    /// 这种误操作不会当场露馅，要等跑出来才发现。
    /// 进出是另一件事，就给另外两个按钮。
    /// </remarks>
    public bool CanMoveStepOut
        => _recipe is { } recipe
        && _selectedStep is { } step
        && recipe.FindParent(step.Model) is not null;

    private void MoveStepOut()
    {
        if (_recipe is not { } recipe
            || _selectedStep is not { } step
            || recipe.FindParent(step.Model) is not { } parent)
        {
            return;
        }

        // 落到块的正后面，而不是块所在层的末尾——
        // 挪出来的那一步在流程上紧跟着这个循环，位置要对得上人的预期。
        var outer = recipe.SiblingsOf(parent);
        Relocate(step.Model, parent.Children, outer, outer.IndexOf(parent) + 1, "移出块");
    }

    /// <summary>上面紧挨着的同层步骤是个块，才能挪进去。</summary>
    public bool CanMoveStepInto => PrecedingContainer() is not null;

    private void MoveStepInto()
    {
        if (_recipe is not { } recipe
            || _selectedStep is not { } step
            || PrecedingContainer() is not { } target)
        {
            return;
        }

        var siblings = recipe.SiblingsOf(step.Model);
        _collapsed.Remove(target.Id);
        Relocate(step.Model, siblings, target.Children, target.Children.Count, "移入块");
    }

    /// <summary>选中项上面紧挨着的那个同层步骤，如果它是块。</summary>
    private CoreRecipeStep? PrecedingContainer()
    {
        if (_recipe is not { } recipe || _selectedStep is not { } step)
        {
            return null;
        }

        var siblings = recipe.SiblingsOf(step.Model);
        var index = siblings.IndexOf(step.Model);

        if (index <= 0)
        {
            return null;
        }

        var previous = siblings[index - 1];
        return _operations.Find(previous.OperationId)?.IsContainer == true ? previous : null;
    }

    /// <summary>
    /// 把一步从一个列表挪到另一个列表。所有跨层移动的唯一出口。
    /// </summary>
    /// <remarks>
    /// <b>先删后插，而且撤销要按相反顺序还原。</b>同一个列表内部移动时，
    /// 删掉之后目标下标可能已经左移一位——这里统一走"删了再算"的路子，
    /// 调用方给的下标是删除<b>之前</b>的语义，由这里负责修正。
    /// </remarks>
    private void Relocate(
        CoreRecipeStep model,
        IList<CoreRecipeStep> from,
        IList<CoreRecipeStep> to,
        int at,
        string label)
    {
        var origin = from.IndexOf(model);
        if (origin < 0)
        {
            return;
        }

        from.RemoveAt(origin);

        // 同一个列表里往后挪：删掉那一格之后，目标位置整体左移一位。
        var target = ReferenceEquals(from, to) && at > origin ? at - 1 : at;
        target = Math.Clamp(target, 0, to.Count);
        to.Insert(target, model);

        _edits.Push(label,
            () =>
            {
                to.RemoveAt(target);
                from.Insert(origin, model);
                RenumberSteps();
                SelectedStep = Steps.FirstOrDefault(s => s.Model == model);
            },
            () =>
            {
                from.RemoveAt(origin);
                to.Insert(target, model);
                RenumberSteps();
                SelectedStep = Steps.FirstOrDefault(s => s.Model == model);
            });

        RenumberSteps();
        SelectedStep = Steps.FirstOrDefault(s => s.Model == model);
    }

    /// <summary>
    /// 折起 / 展开一个块。
    /// </summary>
    /// <remarks>
    /// <b>不进撤销栈。</b>撤销退回的应该是"我改了方法"，
    /// 折叠没有改任何会被跑出来的东西。混进去的话，用户按 Ctrl+Z
    /// 想退回上一次编辑，得先按掉好几次展开折叠。
    ///
    /// 折起来时，如果当前选中的步骤正好在这个块里面，把选中挪到块本身——
    /// 否则选中项从表里消失了，而底部的参数面板还显示着它，
    /// 在那儿改值会改到一步看不见的步骤上。
    /// </remarks>
    private void ToggleCollapse(CoreRecipeStep step)
    {
        var nowCollapsed = _collapsed.Add(step.Id);
        if (!nowCollapsed)
        {
            _collapsed.Remove(step.Id);
        }

        var keep = _selectedStep?.Model;

        if (nowCollapsed && keep is not null && HiddenBy(step).Contains(keep))
        {
            keep = step;
        }

        RenumberSteps();
        SelectedStep = keep is null ? null : Steps.FirstOrDefault(s => s.Model == keep);
    }

    /// <summary>
    /// 折起这一行会藏掉哪些步骤。
    /// </summary>
    /// <remarks>
    /// 两种折叠头藏的东西不一样：块藏的是自己的孩子，
    /// 「否则」藏的是<b>它后面的同层步骤</b>——那一段就是它这一支。
    /// 收在一处，是因为下游有三个：折叠时要不要挪选中项、
    /// 「定位」要展开谁、以及往里插步骤时要展开谁。
    /// 三处各写一份判断，迟早有一处只认得其中一种。
    /// </remarks>
    private IEnumerable<CoreRecipeStep> HiddenBy(CoreRecipeStep step)
    {
        if (_recipe is not { } recipe)
        {
            yield break;
        }

        if (string.Equals(step.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal))
        {
            var siblings = recipe.SiblingsOf(step);

            for (var i = siblings.IndexOf(step) + 1; i < siblings.Count; i++)
            {
                foreach (var node in siblings[i].SelfAndDescendants())
                {
                    yield return node;
                }
            }

            yield break;
        }

        foreach (var child in step.Children)
        {
            foreach (var node in child.SelfAndDescendants())
            {
                yield return node;
            }
        }
    }

    /// <summary>
    /// 新步骤插到哪一层的哪个位置。
    /// </summary>
    /// <remarks>
    /// 规矩只有一条：<b>插到选中那一步的后面，和它同一层</b>。
    ///
    /// 上一版多了一条"选中的是块就插到块里面"，结果是加完一个「重复」之后，
    /// 后面选什么都掉进那个块里，而且出不来——因为块里的步骤被选中之后，
    /// 它的同层就是块内，于是一直往里加。<b>一条会传染的特例，比没有特例更糟。</b>
    ///
    /// 只留一个例外：<b>空块</b>。空块后面插一步是没有意义的动作——
    /// 建它就是为了往里面放东西，而这时"里面"是唯一说得通的去处。
    /// 块里一旦有了步骤，就回到那条唯一的规矩：选中块内某一步，往它后面加。
    /// </remarks>
    private (IList<CoreRecipeStep> List, int At) InsertTarget(CoreRecipe recipe)
    {
        if (_selectedStep is not { } selected)
        {
            return (recipe.Steps, recipe.Steps.Count);
        }

        if (selected.IsContainer && selected.Model.Children.Count == 0)
        {
            return (selected.Model.Children, 0);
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

        var keep = _selectedStep?.Model;

        Steps.Clear();

        // <b>走属性，不写字段。</b>直接写字段的话，重建之后如果选不回任何一行
        // （删掉了最后一步、或者那一步被折进了块里），下面这句
        // SelectedStep = null 会被"值没变"挡掉直接返回——
        // 于是 RebuildParameters 不跑、HasSelectedStep 不发通知，
        // 底部参数面板继续挂在一个已经不在配方里的步骤上。
        // 在那儿改一个值，会写进一个孤儿对象，存盘时静默丢失；
        // 而那次改动还会顺手清掉重做分支，连撤都撤不回来。
        SelectedStep = null;

        if (_recipe is { } recipe)
        {
            AddStepRows(recipe.Steps, string.Empty, 0);
        }

        // 原来选中的那一步还在树上就选回去。调用方想选别的，随后覆盖即可。
        SelectedStep = keep is null ? null : Steps.FirstOrDefault(s => s.Model == keep);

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

    /// <summary>
    /// 有几步引用了这个变量。删除保护的唯一判据。
    /// </summary>
    /// <remarks>
    /// <b>必须走 AllSteps。</b>只数顶层的话，只在循环块里用到的变量会被算成
    /// "没人用"，于是从引用它的步骤脚下被删掉——那些步骤的参数从此指向一个
    /// 不存在的变量，而症状要到展开批次时才出现。
    /// </remarks>
    private static int UsageCount(CoreRecipe recipe, string key)
        => recipe.AllSteps.Count(s => s.References.Contains(key, StringComparer.Ordinal));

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
        MoveStepOutCommand.RaiseCanExecuteChanged();
        MoveStepIntoCommand.RaiseCanExecuteChanged();
        AddVariableCommand.RaiseCanExecuteChanged();
        RemoveVariableCommand.RaiseCanExecuteChanged();

        // 动词库和逻辑指令库都要刷：它们的插入命令带 CanExecute（要有配方才能插），
        // 拆成两个集合之后只刷前一个的话，新建配方之后逻辑指令永远是灰的。
        // 宏任务的命令没有断言、永远可执行，刷它只是为了少一条特例。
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
