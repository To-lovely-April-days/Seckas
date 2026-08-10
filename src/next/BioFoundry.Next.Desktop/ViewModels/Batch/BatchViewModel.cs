using System.Collections.ObjectModel;
using System.Text;
using BioFoundry.Next.Core.Batches;
using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Materials;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Scheduling;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Services;
using CoreBatch = BioFoundry.Next.Core.Batches.Batch;
using CoreRecipe = BioFoundry.Next.Core.Recipes.Recipe;

namespace BioFoundry.Next.Desktop.ViewModels.Batch;

/// <summary>
/// 批次页——把配方铺到具体的位置和具体的值上。
/// </summary>
/// <remarks>
/// 三栏，照原型：
///   左  目标反应位（按设备的区组分列）+ 展开方式 + 执行方式
///   中  变量矩阵：一行一个反应位，一列一个变量
///   右  排程预估 / 共享设备占用 / 物料总需求（还没接，见 ROADMAP）
///
/// <b>这一页是两层模型在界面上的兑现。</b>矩阵的列不是写死的表头，
/// 是配方里勾了「批次可覆盖」的那些变量——方法工程师在配方页勾掉一个，
/// 这里的列立刻少一列。操作员改不了别的，不是因为界面禁用了，
/// 是因为压根没有那一列。
///
/// 目标位来自<b>台面</b>，不是随便填的字符串：台面上摆了哪台设备、
/// 那台设备有哪几组位、每组有哪些位号，逐级列出来。台面上没有的位子
/// 在这里根本选不到，也就不会等到运行时机械臂扑空。
/// </remarks>
public sealed class BatchViewModel : ObservableObject
{
    private readonly IWorkcellSession _session;
    private readonly IInstrumentCatalog _instruments;
    private readonly IProcessOperationCatalog _operations;
    private readonly IFileDialogService _dialogs;

    /// <summary>
    /// 跳到配方页并把那一份选中。
    /// </summary>
    /// <remarks>
    /// 传一个回调，而不是往 <c>INavigator</c> 上加方法：只有这一处需要
    /// "跳过去并且选中某一份"，为它把导航接口撑大，往后每个页面都会往上加一条。
    /// 也不直接引用 RecipeViewModel——两个页面互相持有，谁先构造都成问题。
    /// </remarks>
    private readonly Action<Guid> _openRecipe;

    private readonly Dictionary<string, InstrumentDefinition> _definitions = new(StringComparer.Ordinal);

    /// <summary>
    /// 勾掉的位子留下的目标位记录。
    /// </summary>
    /// <remarks>
    /// <b>连 Id 一起留着，不是留一份副本。</b>每行单独填的值按目标位的 Id 存，
    /// 重新勾上时若换了个新 Id，用户刚才填的一行值就凭空没了——
    /// 而他做的动作只是"手滑取消了一下又勾回来"。
    /// </remarks>
    private readonly Dictionary<string, BatchTarget> _retired = new(StringComparer.Ordinal);

    private bool _loaded;
    private bool _syncing;

    private CoreBatch? _batch;
    private BatchRowViewModel? _selectedRow;
    private ScheduleEstimate _estimate = ScheduleEstimate.Empty;
    private MaterialPlan _materials = MaterialPlan.Empty;

    public BatchViewModel(
        IWorkcellSession session,
        IInstrumentCatalog instruments,
        IProcessOperationCatalog operations,
        IFileDialogService dialogs,
        Action<Guid> openRecipe)
    {
        _session = session;
        _instruments = instruments;
        _operations = operations;
        _dialogs = dialogs;
        _openRecipe = openRecipe;

        CheckCommand = new AsyncRelayCommand(CheckAsync, () => _batch is not null);
        // <b>能点，点了自己解释。</b>原来按"有没有行"禁用，而禁用的钮在
        // Avalonia 里收不到指针事件——挂在上面那句"为什么点不动"根本弹不出来，
        // 用户看到的只是一个死钮。没东西可导的时候，说清楚为什么比拦住更有用。
        ExportCsvCommand = new AsyncRelayCommand(ExportAsync, () => _batch is not null);
        ImportCsvCommand = new AsyncRelayCommand(ImportAsync, () => IsEditable);

        NewBatchCommand = new RelayCommand(NewBatch, () => Recipes().Any());
        CloneBatchCommand = new RelayCommand(CloneBatch, () => _batch is not null);
        DeleteBatchCommand = new RelayCommand(DeleteBatch, () => _batch is not null);

        AddRowCommand = new RelayCommand(AddRow, () => IsEditable && FirstFreeZone() is not null);
        DuplicateRowCommand = new RelayCommand(DuplicateRow, () => IsEditable && _selectedRow is not null);
        ResetRowCommand = new RelayCommand(ResetRow, () => IsEditable && _selectedRow is not null);

        // 已发布的批次不许删值（参数已经冻结）。但提示照样显示——
        // "为什么校核一直报错"这个问题，已发布的批次上同样要答得出来。
        ClearOrphansCommand = new RelayCommand(ClearOrphans, () => IsEditable && HasOrphans);
        ClearOrphanTargetsCommand = new RelayCommand(
            ClearOrphanTargets, () => IsEditable && HasOrphanTargets);

        GoToRecipeCommand = new RelayCommand(
            () => _openRecipe(_batch!.RecipeId), () => _batch is not null);

        _session.ProgramChanged += (_, _) =>
        {
            _loaded = false;
            _batch = null;
            _ = LoadAsync();
        };
    }

    // ── 顶部工具条 ────────────────────────────────────────────────

    public ObservableCollection<BatchPickViewModel> Batches { get; } = new();

    private BatchPickViewModel? _selectedBatch;

    public BatchPickViewModel? SelectedBatch
    {
        get => _selectedBatch;
        set
        {
            if (!Set(ref _selectedBatch, value) || _syncing)
            {
                return;
            }

            _batch = value is null ? null : _session.Program?.Batches.FirstOrDefault(b => b.Id == value.Id);
            Rebuild();
        }
    }

    /// <summary>配方名 + 版本。这里显示的是<b>快照</b>——配方后来改名了也不改这里。</summary>
    public string RecipeTitle => _batch is null
        ? "尚未选择批次"
        : $"{_batch.RecipeName} v{_batch.RecipeVersion}";

    /// <summary>规模：几个位、几步、一共多少个任务。</summary>
    public string ScaleText
    {
        get
        {
            if (_batch is null)
            {
                return string.Empty;
            }

            var positions = _batch.Targets.Count;
            var steps = FindRecipe()?.AllSteps.Count() ?? 0;

            return $"{positions} 个反应位 · {steps} 步 × {positions} = {steps * positions} 个任务";
        }
    }

    public string StatusText => _batch?.Status == BatchStatus.Released ? "已发布" : "草稿";

    /// <summary>已发布的批次参数就此冻结。禁用只是提前告知，真正的拒绝在模型里。</summary>
    public bool IsEditable => _batch is { Status: BatchStatus.Draft };

    public bool HasBatch => _batch is not null;

    public RelayCommand NewBatchCommand { get; }

    public RelayCommand CloneBatchCommand { get; }

    public RelayCommand DeleteBatchCommand { get; }

    public RelayCommand GoToRecipeCommand { get; }

    /// <summary>校核。三个校验器一起跑，结果列在一个弹窗里。</summary>
    public AsyncRelayCommand CheckCommand { get; }

    public AsyncRelayCommand ExportCsvCommand { get; }

    public AsyncRelayCommand ImportCsvCommand { get; }

    // ── 左栏：目标位 + 展开 / 执行 ────────────────────────────────

    public ObservableCollection<ZoneGroupViewModel> ZoneGroups { get; } = new();

    public string ZoneCountText
    {
        get
        {
            var all = ZoneGroups.Sum(g => g.Zones.Count);
            var on = ZoneGroups.Sum(g => g.Zones.Count(z => z.IsChosen));

            return $"{on} / {all}";
        }
    }

    public bool HasZones => ZoneGroups.Count > 0;

    /// <summary>
    /// 展开方式的中文说法。顺序必须和 <see cref="BatchExpansion"/> 一一对应，转换靠下标。
    /// </summary>
    /// <remarks>
    /// 数组而不是 IReadOnlyList：后者没有 IndexOf。
    /// 也不要拿 <c>is string[]</c> 去反查——集合表达式生成什么类型是实现细节，
    /// 哪天它不再是数组，模式匹配会安静地失败，下拉从此选不动。
    /// </remarks>
    private static readonly string[] ExpansionNames =
        ["逐位映射（一位一行）", "全因子 DOE 展开", "从工作单导入"];

    public IReadOnlyList<string> ExpansionOptions => ExpansionNames;

    public string Expansion
    {
        get => ExpansionNames[(int)(_batch?.Expansion ?? BatchExpansion.Positional)];
        set
        {
            var index = Array.IndexOf(ExpansionNames, value ?? string.Empty);

            // 认不出来就什么都不做。找不到返回 −1，拿它去转枚举会落到
            // 第一个值——把「从工作单导入」悄悄变成「逐位映射」，
            // 而绑定在中间态传一次空值就够触发这件事。
            if (index < 0 || _batch is null || _batch.Expansion == (BatchExpansion)index)
            {
                return;
            }

            _batch.Expansion = (BatchExpansion)index;

            RaisePropertyChanged();
            RaisePropertyChanged(nameof(ExpansionHint));
            RaisePropertyChanged(nameof(IsPositional));
            Rebuild();
        }
    }

    public string ExpansionHint => _batch?.Expansion switch
    {
        BatchExpansion.FullFactorial => "挑几个变量各给一串取值，做笛卡尔积。还没接上，见 ROADMAP",
        BatchExpansion.Worklist => "从 LIMS 或 Excel 贴一张表进来。还没接上，见 ROADMAP",
        _ => "选中的每个位跑一行。矩阵里单独填过的位按填的来"
    };

    /// <summary>只有逐位映射能在矩阵里逐格改。另外两种的行是算出来的。</summary>
    public bool IsPositional => _batch?.Expansion is null or BatchExpansion.Positional;

    /// <summary>
    /// 并行 / 串行。<b>只认 true</b>——单选钮互斥时会往另一个写一次 false，
    /// 照着 false 也去改的话，刚选好的那个会被推回去。
    /// </summary>
    public bool IsParallel
    {
        get => _batch?.Execution is null or BatchExecution.Parallel;
        set
        {
            if (value)
            {
                SetExecution(BatchExecution.Parallel);
            }
        }
    }

    public bool IsSerial
    {
        get => _batch?.Execution == BatchExecution.Serial;
        set
        {
            if (value)
            {
                SetExecution(BatchExecution.Serial);
            }
        }
    }

    public string ExecutionHint => _batch?.Execution == BatchExecution.Serial
        ? "一位跑完再跑下一位，互不抢占"
        : "保温、静置期间共享设备让给别的位";

    // ── 中栏：变量矩阵 ────────────────────────────────────────────

    public ObservableCollection<BatchColumnViewModel> Columns { get; } = new();

    public ObservableCollection<BatchRowViewModel> Rows { get; } = new();

    public BatchRowViewModel? SelectedRow
    {
        get => _selectedRow;
        set
        {
            if (Set(ref _selectedRow, value))
            {
                foreach (var row in Rows)
                {
                    row.IsSelected = ReferenceEquals(row, value);
                }

                RaiseCommandStates();
            }
        }
    }

    public string ColumnsFromText => Columns.Count == 0
        ? "配方里还没有勾「批次可覆盖」的变量"
        : $"{Columns.Count} 列来自配方变量";

    public bool HasColumns => Columns.Count > 0;

    // ── 配方改了之后留下的够不着的取值 ────────────────────────────

    /// <summary>
    /// 批次里存着、但当前配方已经对不上的那些取值。
    /// </summary>
    /// <remarks>
    /// 矩阵的列是按配方<b>当前</b>开放的变量生成的，所以这些值一改完配方
    /// 就从界面上消失了——看不见，也就删不掉。而校核会把它们报成错误，
    /// 处置办法写的是"删掉这一项"。
    /// <b>一条让人去做界面上做不到的事的提示，比不提示更糟。</b>
    /// </remarks>
    private IReadOnlyList<OrphanValue> _orphans = Array.Empty<OrphanValue>();

    public bool HasOrphans => _orphans.Count > 0;

    public string OrphanSummary => _orphans.Count switch
    {
        0 => string.Empty,
        1 => "配方改过之后，有 1 项取值在这份批次里够不着了",
        _ => $"配方改过之后，有 {_orphans.Count} 项取值在这份批次里够不着了"
    };

    public string OrphanDetail => string.Join("\n", _orphans.Select(o => o.Describe()));

    public RelayCommand ClearOrphansCommand { get; }

    /// <summary>
    /// 把够不着的那些值删掉。
    /// </summary>
    /// <remarks>
    /// <b>不自动删。</b>「这一批换用甲苯」被藏起来是麻烦事，但悄悄删掉是数据丢失，
    /// 而且多半发生在配方刚升版、人还没来得及看的时候。
    /// 摆出来、写清楚是哪几项、按一下再删。
    /// </remarks>
    private void ClearOrphans()
    {
        if (_batch is null || _orphans.Count == 0)
        {
            return;
        }

        AppLog.Info($"清掉批次「{_batch.Name}」里够不着的取值：{string.Join("、", _orphans.Select(o => o.Key))}");

        BatchDrift.Clear(_batch, _orphans);
        Rebuild();
    }

    private void RebuildOrphans()
    {
        _orphans = _batch is { } batch && FindRecipe() is { } recipe
            ? BatchDrift.Find(batch, recipe)
            : Array.Empty<OrphanValue>();

        _orphanTargets = _batch is { } b && _session.Program is { } program
            ? BatchDrift.FindTargets(
                b, new DeckCapabilityIndex(program.Deck, _definitions.Values.ToList()))
            : Array.Empty<OrphanTarget>();
    }

    // ── 台面改了之后找不到的目标位 ────────────────────────────────

    /// <summary>
    /// 批次选中的、但台面上已经找不到的位子。
    /// </summary>
    /// <remarks>
    /// 和上面那半是同一个毛病，只是这一头连着台面。左栏那棵位子树是按台面
    /// 现有设备生成的，所以这些位子在树上根本不出现——勾都勾不到，
    /// 自然也取消不了；而矩阵那一栏是照 <c>Targets</c> 列的，那几行照常显示。
    /// <b>看得见的删不掉，删得掉的看不见。</b>
    /// </remarks>
    private IReadOnlyList<OrphanTarget> _orphanTargets = Array.Empty<OrphanTarget>();

    public bool HasOrphanTargets => _orphanTargets.Count > 0;

    public string OrphanTargetSummary => _orphanTargets.Count switch
    {
        0 => string.Empty,
        1 => "台面改过之后，有 1 个目标位找不到了",
        _ => $"台面改过之后，有 {_orphanTargets.Count} 个目标位找不到了"
    };

    public string OrphanTargetDetail
        => string.Join("\n", _orphanTargets.Select(t => $"{t.Label}：{t.Reason}"));

    public RelayCommand ClearOrphanTargetsCommand { get; }

    /// <summary>
    /// 把找不到的目标位连同它们那几行的取值一起删掉。
    /// </summary>
    /// <remarks>
    /// <b>删掉的是几行实验，比清一个藏起来的值重得多</b>，所以更要摆出来让人先看。
    /// 设备只是被临时挪走、待会儿要摆回来的话，不该按这个钮——
    /// 提示里把这句话写出来了。
    /// </remarks>
    private void ClearOrphanTargets()
    {
        if (_batch is null || _orphanTargets.Count == 0)
        {
            return;
        }

        AppLog.Info($"清掉批次「{_batch.Name}」里找不到的目标位："
                    + string.Join("、", _orphanTargets.Select(t => t.Label)));

        BatchDrift.ClearTargets(_batch, _orphanTargets);
        Rebuild();
    }

    public bool HasRows => Rows.Count > 0;

    public RelayCommand AddRowCommand { get; }

    public RelayCommand DuplicateRowCommand { get; }

    public RelayCommand ResetRowCommand { get; }

    // ── 右栏：排程预估 / 共享设备占用 ─────────────────────────────

    /// <summary>估算算不出来（没批次、没配方、展不开）时右栏整个不显示。</summary>
    public bool HasEstimate => _estimate.Steps > 0;

    public int ExperimentCount => _estimate.Sequences;

    /// <summary>最长的那条工序。一条工序内部只能串着跑，所以它是硬下限。</summary>
    public string PerPositionText => Minutes(_estimate.LongestSequence);

    public string SerialText => Hours(_estimate.Serial);

    public string ParallelText => Hours(_estimate.Parallel);

    public string CompressionText => _estimate.Compression >= 1.005
        ? $"压缩 {_estimate.Compression:F2} ×"
        : "并行省不出时间";

    /// <summary>进度条用。串行占满，并行占它的一截。</summary>
    public double CompressionPercent => _estimate.Serial > TimeSpan.Zero
        ? Math.Clamp(_estimate.Parallel.TotalSeconds / _estimate.Serial.TotalSeconds * 100, 0, 100)
        : 0;

    /// <summary>
    /// 估算那一句必须说清楚它是下限。
    /// </summary>
    /// <remarks>
    /// 把下限当预测报出去，用户会照这个数排今晚的活，然后半夜发现没跑完——
    /// 而"软件说三小时"这句话比真实的延误更伤信任。
    /// </remarks>
    public string EstimateNote
    {
        get
        {
            var note = _estimate.Bottleneck is { } neck
                ? "并行那一栏是下限：再理想也快不过这个数。现在卡住整批的是"
                    + $"{LabelOf(neck.CapabilityId)}，不是工序本身"
                : "并行那一栏是下限：再理想也快不过这个数。现在卡住整批的是工序本身的长度，"
                    + "换设备也快不了";

            return _estimate.HasUnknownDurations
                ? note + $"。另有 {_estimate.StepsWithoutDuration} 步没写时长，估算里按 0 算了"
                : note;
        }
    }

    public ObservableCollection<CapabilityLoadViewModel> Loads { get; } = new();

    public bool HasLoads => Loads.Count > 0;

    /// <summary>物料需求。一种料一行，按用量从多到少。</summary>
    public ObservableCollection<MaterialDemandViewModel> Materials { get; } = new();

    public bool HasMaterials => Materials.Count > 0;

    /// <summary>
    /// 物料卡底下那句话。
    /// </summary>
    /// <remarks>
    /// <b>「库存还没接上」必须说出来。</b>一张只有用量没有库存的表，
    /// 看着像"够用"——而备料的人正是照着这张表去称的。
    /// 算不出量的动词（泵送那种）也要点名：一份全靠泵送的流动方法，
    /// 这张表会几乎是空的，而空表看起来像"不用料"。
    /// </remarks>
    public string MaterialNote
    {
        get
        {
            var parts = new List<string> { "这里只算用量，库存还没接上（要等 LIMS 或一张库存表）" };

            if (_materials.SkippedOperations.Count > 0)
            {
                parts.Add($"「{string.Join("」「", _materials.SkippedOperations)}」用了料但算不出量，"
                    + "没有计进来");
            }

            if (_materials.StepsWithoutAmount > 0)
            {
                parts.Add($"另有 {_materials.StepsWithoutAmount} 步填了料名但用量读不出数");
            }

            if (_materials.MixedUnits.Count > 0)
            {
                parts.Add($"「{string.Join("」「", _materials.MixedUnits)}」出现了两种单位，分开列，没有相加");
            }

            return string.Join("。", parts) + "。";
        }
    }

    // ── 加载 ──────────────────────────────────────────────────────

    /// <summary>按需加载。自己做幂等，重复导航不会重复加载。</summary>
    public async Task LoadAsync()
    {
        if (_loaded)
        {
            Rebuild();
            return;
        }

        if (_definitions.Count == 0)
        {
            try
            {
                foreach (var definition in await _instruments.GetAllAsync().ConfigureAwait(true))
                {
                    _definitions[definition.Id] = definition;
                }
            }
            catch (Exception ex)
            {
                // 目录读不出来不该让整页白掉：批次本身还在，只是选不了新位子。
                AppLog.Warn("仪器目录加载失败，目标位列表将为空", ex);
            }
        }

        _loaded = true;
        Rebuild();
    }

    // ── 重建 ──────────────────────────────────────────────────────

    private void Rebuild()
    {
        _syncing = true;

        RebuildBatchList();
        RebuildZones();
        RebuildColumns();
        RebuildRows();
        RebuildOrphans();
        RebuildEstimate();

        _syncing = false;

        RaisePropertyChanged(nameof(RecipeTitle));
        RaisePropertyChanged(nameof(ScaleText));
        RaisePropertyChanged(nameof(StatusText));
        RaisePropertyChanged(nameof(IsEditable));
        RaisePropertyChanged(nameof(HasBatch));
        RaisePropertyChanged(nameof(ZoneCountText));
        RaisePropertyChanged(nameof(HasZones));
        RaisePropertyChanged(nameof(Expansion));
        RaisePropertyChanged(nameof(ExpansionHint));
        RaisePropertyChanged(nameof(IsPositional));
        RaisePropertyChanged(nameof(IsParallel));
        RaisePropertyChanged(nameof(IsSerial));
        RaisePropertyChanged(nameof(ExecutionHint));
        RaisePropertyChanged(nameof(ColumnsFromText));
        RaisePropertyChanged(nameof(HasColumns));
        RaisePropertyChanged(nameof(HasOrphans));
        RaisePropertyChanged(nameof(OrphanSummary));
        RaisePropertyChanged(nameof(OrphanDetail));
        RaisePropertyChanged(nameof(HasOrphanTargets));
        RaisePropertyChanged(nameof(OrphanTargetSummary));
        RaisePropertyChanged(nameof(OrphanTargetDetail));
        RaisePropertyChanged(nameof(HasRows));
        RaisePropertyChanged(nameof(HasEstimate));
        RaisePropertyChanged(nameof(ExperimentCount));
        RaisePropertyChanged(nameof(PerPositionText));
        RaisePropertyChanged(nameof(SerialText));
        RaisePropertyChanged(nameof(ParallelText));
        RaisePropertyChanged(nameof(CompressionText));
        RaisePropertyChanged(nameof(CompressionPercent));
        RaisePropertyChanged(nameof(EstimateNote));
        RaisePropertyChanged(nameof(HasLoads));
        RaisePropertyChanged(nameof(HasMaterials));
        RaisePropertyChanged(nameof(MaterialNote));

        RaiseCommandStates();
    }

    private void RebuildBatchList()
    {
        Batches.Clear();

        foreach (var batch in _session.Program?.Batches ?? Enumerable.Empty<CoreBatch>())
        {
            Batches.Add(new BatchPickViewModel(batch.Id, batch.Name));
        }

        // 当前批次没了（删了、或者换了方法），退回第一个。
        _batch ??= _session.Program?.Batches.FirstOrDefault();

        if (_batch is not null && !Batches.Any(b => b.Id == _batch.Id))
        {
            _batch = _session.Program?.Batches.FirstOrDefault();
        }

        _selectedBatch = _batch is null ? null : Batches.FirstOrDefault(b => b.Id == _batch.Id);
        RaisePropertyChanged(nameof(SelectedBatch));
    }

    /// <summary>
    /// 目标位树：台面上每台设备的每一组位。
    /// </summary>
    /// <remarks>
    /// 顺序跟着台面上的摆放走，不排序——用户在台面页从左到右摆的那个顺序，
    /// 就是他脑子里的顺序。按字母重排会让"左起第三台"对不上。
    /// </remarks>
    private void RebuildZones()
    {
        ZoneGroups.Clear();

        if (_session.Program is not { } program)
        {
            return;
        }

        var chosen = _batch is null
            ? new HashSet<string>(StringComparer.Ordinal)
            : _batch.Targets.Select(Key).ToHashSet(StringComparer.Ordinal);

        var order = 0;

        foreach (var placed in program.Deck.Instruments)
        {
            if (!_definitions.TryGetValue(placed.DefinitionId, out var definition))
            {
                continue;
            }

            foreach (var group in definition.ZoneGroups)
            {
                var title = definition.ZoneGroups.Count > 1
                    ? $"{placed.InstanceName} · {group.DisplayName}"
                    : placed.InstanceName;

                var view = new ZoneGroupViewModel(title, group.Zones.Count, order);
                var accent = view.Accent;

                order++;

                foreach (var zone in group.Zones)
                {
                    var key = Key(placed.Id, group.Id, zone.Address);

                    view.Zones.Add(new ZoneItemViewModel(
                        placed.Id,
                        group.Id,
                        zone.Address,
                        zone.Label,
                        accent,
                        chosen.Contains(key),
                        on => ToggleZone(placed.Id, group.Id, zone.Address, placed.InstanceName, on)));
                }

                ZoneGroups.Add(view);
            }
        }
    }

    /// <summary>
    /// 矩阵的列 = 配方里勾了「批次可覆盖」的变量。
    /// </summary>
    /// <remarks>
    /// <b>这是整个两层模型在界面上的落点。</b>不是一张写死的表头：
    /// 方法工程师在配方页取消一个变量的「批次可覆盖」，这里立刻少一列，
    /// 操作员就再也改不到它——不是被禁用，是根本没有那个格子。
    /// </remarks>
    private void RebuildColumns()
    {
        Columns.Clear();

        if (FindRecipe() is not { } recipe)
        {
            return;
        }

        foreach (var variable in recipe.Variables.Where(v => v.IsBatchEditable))
        {
            Columns.Add(new BatchColumnViewModel(
                variable.Key,
                variable.DisplayName,
                variable.Unit,
                variable.Choices));
        }
    }

    private void RebuildRows()
    {
        Rows.Clear();
        _selectedRow = null;

        if (_batch is null || FindRecipe() is not { } recipe)
        {
            return;
        }

        var index = 1;

        foreach (var target in _batch.Targets)
        {
            var row = new BatchRowViewModel(
                index++, target.Id, target.Address, target.Label, AccentOf(target));

            foreach (var column in Columns)
            {
                var variable = recipe.FindVariable(column.Key);
                var captured = target.Id;
                var key = column.Key;

                row.Cells.Add(new BatchCellViewModel(
                    column,
                    // 全批统一的那个值当占位符显示。格子空着不是"没有值"，
                    // 是"跟着全批走"——写成占位符，用户一眼看得出差别。
                    Shared(recipe, key),
                    () => _batch.RowOverride(captured, key) ?? string.Empty,
                    value => _batch.SetRowOverride(captured, key, value),
                    () => IsEditable && IsPositional));
            }

            Rows.Add(row);
        }

        RaisePropertyChanged(nameof(SelectedRow));
    }

    /// <summary>
    /// 重算排程估算。
    /// </summary>
    /// <remarks>
    /// 每次重建都算一遍。物化一次 8 行 × 12 步不到一百个对象，
    /// 而这张卡的价值全在"改完立刻看见方向"——加两个位、把保温从
    /// 30 分钟改成 60 分钟，时间往哪边走。慢一步就不看了。
    ///
    /// 展不开（有错误）时给空估算而不是上一次的数：留着旧数比没有数更糟，
    /// 用户会以为那是当前这份批次的。
    /// </remarks>
    private void RebuildEstimate()
    {
        Loads.Clear();
        Materials.Clear();

        _estimate = ScheduleEstimate.Empty;
        _materials = MaterialPlan.Empty;

        if (_batch is not { } batch || FindRecipe() is not { } recipe
            || _session.Program is not { } program)
        {
            return;
        }

        var materialized = BatchMaterializer.Materialize(batch, recipe, _operations, Guid.NewGuid());

        if (materialized.Process is not { } process)
        {
            return;
        }

        var index = new DeckCapabilityIndex(program.Deck, _definitions.Values.ToList());

        _estimate = ScheduleEstimator.Estimate(process, index, _operations, batch.Execution);

        foreach (var load in _estimate.Loads)
        {
            Loads.Add(new CapabilityLoadViewModel(
                load.CapabilityId,
                LabelOf(load.CapabilityId),
                load.Steps,
                load.Capacity,
                load.Utilisation(_estimate.Parallel)));
        }

        _materials = MaterialCalculator.Calculate(process, _operations);

        foreach (var demand in _materials.Items)
        {
            Materials.Add(new MaterialDemandViewModel(
                demand.Material, $"{demand.Amount:F2}", demand.Unit, demand.Steps));
        }
    }

    /// <summary>
    /// 一项能力叫什么。
    /// </summary>
    /// <remarks>
    /// 从<b>用到它的动词</b>反推，不做 id → 中文的对照表。能力是开放字符串，
    /// 驱动可以声明我们从没听说过的能力；写死一张表等于把白名单从后门放回来。
    /// 反推不出来就用 id 本身——那正是插件声明的能力该有的样子。
    /// </remarks>
    private string LabelOf(string capabilityId)
    {
        var names = _operations.All
            .Where(o => o.RequiredCapabilities.Contains(capabilityId, StringComparer.Ordinal))
            .Select(o => o.DisplayName)
            .Distinct(StringComparer.Ordinal)
            .Take(2)
            .ToList();

        return names.Count == 0 ? capabilityId : string.Join(" / ", names);
    }

    private static string Minutes(TimeSpan value)
        => value <= TimeSpan.Zero ? "—" : $"{value.TotalMinutes:F0}";

    private static string Hours(TimeSpan value)
    {
        if (value <= TimeSpan.Zero)
        {
            return "—";
        }

        var total = (int)Math.Round(value.TotalMinutes);

        return total < 60 ? $"{total} min" : $"{total / 60} h {total % 60:D2} min";
    }

    // ── 动作 ──────────────────────────────────────────────────────

    private void ToggleZone(Guid instrumentId, string groupId, string address, string label, bool on)
    {
        if (_batch is null || !IsEditable)
        {
            return;
        }

        var key = Key(instrumentId, groupId, address);
        var existing = _batch.Targets.FirstOrDefault(t => string.Equals(Key(t), key, StringComparison.Ordinal));

        if (on)
        {
            if (existing is not null)
            {
                return;
            }

            // 之前勾掉过的，把原来那条原样放回去——连 Id 一起。
            // 换个新 Id 的话，那一行单独填过的值会凭空消失。
            var target = _retired.TryGetValue(key, out var retired)
                ? retired
                : new BatchTarget(Guid.NewGuid(), instrumentId, groupId, address, label);

            _retired.Remove(key);
            _batch.Targets.Add(target);
        }
        else
        {
            if (existing is null)
            {
                return;
            }

            _retired[key] = existing;
            _batch.Targets.Remove(existing);
        }

        Rebuild();
    }

    private void AddRow()
    {
        if (FirstFreeZone() is not { } zone)
        {
            return;
        }

        zone.IsChosen = true;
    }

    /// <summary>
    /// 把选中行的值复制到下一个空闲位。
    /// </summary>
    /// <remarks>
    /// 复制的是<b>单独填过的那几项</b>，不是解析后的整行：
    /// 复制整行会把跟着全批走的那些值就地钉死，之后改全批统一值时
    /// 这一行不再跟着变——而用户以为自己只是复制了一行。
    /// </remarks>
    private void DuplicateRow()
    {
        if (_batch is null || _selectedRow is null || FirstFreeZone() is not { } zone)
        {
            return;
        }

        var source = _selectedRow.TargetId;
        zone.IsChosen = true;

        var added = _batch.Targets.LastOrDefault();

        if (added is null || !_batch.RowOverrides.TryGetValue(source, out var values))
        {
            return;
        }

        foreach (var pair in values)
        {
            _batch.SetRowOverride(added.Id, pair.Key, pair.Value);
        }

        Rebuild();
    }

    private void ResetRow()
    {
        if (_batch is null || _selectedRow is null)
        {
            return;
        }

        _batch.ClearRowOverrides(_selectedRow.TargetId);
        Rebuild();
    }

    private void NewBatch()
    {
        if (_session.Program is not { } program || Recipes().FirstOrDefault() is not { } recipe)
        {
            return;
        }

        var batch = new CoreBatch(
            Guid.NewGuid(),
            NextBatchName(program),
            recipe.Id,
            recipe.Name,
            recipe.Version);

        program.Batches.Add(batch);
        _batch = batch;

        Rebuild();
    }

    private void CloneBatch()
    {
        if (_session.Program is not { } program || _batch is not { } source)
        {
            return;
        }

        var copy = new CoreBatch(
            Guid.NewGuid(),
            NextBatchName(program),
            source.RecipeId,
            source.RecipeName,
            source.RecipeVersion)
        {
            Expansion = source.Expansion,
            Execution = source.Execution,
            Note = source.Note,
            Overrides = source.Overrides
        };

        // 目标位换一批新 Id：两个批次共用同一个目标位记录的话，
        // 改其中一个的每行取值会改到另一个身上——它们按 Id 索引。
        var remap = new Dictionary<Guid, Guid>();

        foreach (var target in source.Targets)
        {
            var fresh = target with { Id = Guid.NewGuid() };
            remap[target.Id] = fresh.Id;
            copy.Targets.Add(fresh);
        }

        foreach (var pair in source.RowOverrides)
        {
            if (!remap.TryGetValue(pair.Key, out var id))
            {
                continue;
            }

            foreach (var value in pair.Value)
            {
                copy.SetRowOverride(id, value.Key, value.Value);
            }
        }

        program.Batches.Add(copy);
        _batch = copy;

        Rebuild();
    }

    private void DeleteBatch()
    {
        if (_session.Program is not { } program || _batch is not { } batch)
        {
            return;
        }

        program.Batches.Remove(batch);
        _batch = null;
        _retired.Clear();

        Rebuild();
    }

    private void SetExecution(BatchExecution execution)
    {
        if (_batch is null || _batch.Execution == execution)
        {
            return;
        }

        _batch.Execution = execution;

        RaisePropertyChanged(nameof(IsParallel));
        RaisePropertyChanged(nameof(IsSerial));
        RaisePropertyChanged(nameof(ExecutionHint));
    }

    // ── 校核 ──────────────────────────────────────────────────────

    /// <summary>
    /// 把三个校验器的结果凑成一张单子。
    /// </summary>
    /// <remarks>
    /// <b>三个一起跑，不是挑一个跑。</b>它们回答的是三个不同的问题：
    /// 配方本身写对没有（RecipeValidator）、这批展不展得开
    /// （BatchMaterializer，含 BatchExpander）、展开出来的活这个台面
    /// 跑不跑得了（ReadinessValidator）。
    ///
    /// 只跑其中一个的话，用户改完再点一次又蹦出另一类问题，来回三趟——
    /// 而每一趟他都以为自己已经改完了。
    ///
    /// 顺序是有讲究的：配方错了就没必要细看批次，所以配方那一类排在最前。
    /// 台面那一类只有在物化成功时才有得查——物化失败时 Process 是 null，
    /// 没有活可以拿去比对。
    /// </remarks>
    private async Task CheckAsync()
    {
        if (_batch is not { } batch)
        {
            return;
        }

        var found = new List<DialogIssue>();

        if (FindRecipe() is not { } recipe)
        {
            found.Add(new DialogIssue(
                DialogIssueLevel.Error,
                $"找不到这个批次引用的配方（{batch.RecipeName} v{batch.RecipeVersion}）",
                "批次钉的是配方的某一个版本。那一版可能被删掉了——"
                    + "要么把它找回来，要么按新版本另建一个批次"));

            await _dialogs.ShowIssuesAsync($"批次校核 — {batch.Name}", found).ConfigureAwait(true);
            return;
        }

        foreach (var issue in RecipeValidator.Validate(recipe, _operations))
        {
            found.Add(Map(issue.Severity, issue.Message, issue.Remedy));
        }

        var materialized = BatchMaterializer.Materialize(batch, recipe, _operations, Guid.NewGuid());

        foreach (var issue in materialized.Issues)
        {
            found.Add(Map(issue.Severity, issue.Message, issue.Remedy));
        }

        if (materialized.Process is { } process && _session.Program is { } program)
        {
            var index = new DeckCapabilityIndex(program.Deck, _definitions.Values.ToList());

            foreach (var issue in ReadinessValidator.Validate(process, index, _operations))
            {
                found.Add(Map(issue.Severity, issue.Message, issue.Remedy));
            }
        }

        var issues = Condense(found);

        if (issues.All(i => i.Level != DialogIssueLevel.Error))
        {
            var capabilities = recipe.AllSteps
                .SelectMany(s => _operations.Find(s.OperationId)?.RequiredCapabilities
                    ?? Array.Empty<string>())
                .Distinct(StringComparer.Ordinal)
                .Count();

            issues.Insert(0, new DialogIssue(
                DialogIssueLevel.Ok,
                "配方与台面匹配",
                $"配方所需的 {capabilities} 项能力，台面上都有设备提供；"
                    + $"这一批展开成 {materialized.Plan.Rows.Count} 行活"));
        }

        await _dialogs.ShowIssuesAsync($"批次校核 — {batch.Name}", issues).ConfigureAwait(true);
    }

    private static DialogIssue Map(IssueSeverity severity, string message, string remedy)
        => new(
            severity == IssueSeverity.Error ? DialogIssueLevel.Error : DialogIssueLevel.Warning,
            message,
            remedy);

    /// <summary>
    /// 重复的合成一条，后面缀上处数。
    /// </summary>
    /// <remarks>
    /// <b>一份八个位的批次，同一个毛病会被报八遍。</b>台面校验是逐工序逐步走的，
    /// 八行活就是八条一模一样的提示——而人对重复提示只有一种反应：
    /// 学会不看这个弹窗，连同里面唯一那条真正致命的一起。
    ///
    /// 缀上处数而不是直接丢掉重复的：一处和八处是不同的事，
    /// "八个位全中"和"只有一个位有问题"该让人一眼看出来。
    /// </remarks>
    private static List<DialogIssue> Condense(List<DialogIssue> issues)
    {
        var order = new List<DialogIssue>();
        var counts = new Dictionary<DialogIssue, int>();

        foreach (var issue in issues)
        {
            if (counts.TryGetValue(issue, out var seen))
            {
                counts[issue] = seen + 1;
                continue;
            }

            counts[issue] = 1;
            order.Add(issue);
        }

        return order
            .Select(i => counts[i] > 1 ? i with { Title = $"{i.Title}（{counts[i]} 处）" } : i)
            .ToList();
    }

    // ── 导入 / 导出 ───────────────────────────────────────────────

    /// <summary>位置那一列的列名。导出写它，导入按它认行。</summary>
    private const string PositionColumn = "位置";

    /// <summary>
    /// 把矩阵导成 CSV。
    /// </summary>
    /// <remarks>
    /// <b>写的是解析之后的值，不是单独填过的那几项。</b>
    /// 只写单独填过的，导出来是一张千疮百孔的表，拿到 Excel 里没法用——
    /// 而这张表存在的理由正是"拿去 Excel 里改"。
    ///
    /// 代价是往返时要小心：导回来时凡是和全批统一值相同的格子一律不记成
    /// 单独取值（见 <see cref="ImportAsync"/>）。不这么做的话，
    /// 导出再导入一次，整张表的每一格都从"跟着全批走"变成"就地钉死"，
    /// 而用户做的动作只是"我导出看了一眼又导回来"。
    ///
    /// 带 BOM 的 UTF-8：不带的话 Excel 按本地代码页读，中文全是乱码。
    /// 这一条对 Notepad 之类无所谓，但这张表就是给 Excel 用的。
    /// </remarks>
    private async Task ExportAsync()
    {
        if (_batch is not { } batch || FindRecipe() is not { } recipe)
        {
            return;
        }

        if (Columns.Count == 0)
        {
            await _dialogs.ShowIssuesAsync("导出变量矩阵", [new DialogIssue(
                DialogIssueLevel.Error,
                "这份配方没有任何「批次可覆盖」的变量，导出来只有一列位置",
                "先请方法工程师在配方页把该让批次改的变量勾上「批次可覆盖」")])
                .ConfigureAwait(true);

            return;
        }

        var columns = new List<string> { PositionColumn };
        columns.AddRange(Columns.Select(c => c.Key));

        var rows = _batch.Targets.Select(t =>
        {
            var row = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [PositionColumn] = t.Describe()
            };

            foreach (var column in Columns)
            {
                row[column.Key] = batch.RowOverride(t.Id, column.Key)
                    ?? Shared(recipe, column.Key);
            }

            return (IReadOnlyDictionary<string, string>)row;
        }).ToList();

        var path = await _dialogs
            .PickSaveCsvAsync("导出变量矩阵", $"{batch.Name} 变量矩阵.csv")
            .ConfigureAwait(true);

        if (path is null)
        {
            return;
        }

        try
        {
            await File.WriteAllTextAsync(
                path, WorklistText.Format(columns, rows), new UTF8Encoding(true))
                .ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            AppLog.Warn($"导出变量矩阵失败：{path}", ex);

            await _dialogs.ShowIssuesAsync("导出变量矩阵", [new DialogIssue(
                DialogIssueLevel.Error, "写不出这个文件", $"{path}：{ex.Message}")])
                .ConfigureAwait(true);
        }
    }

    /// <summary>
    /// 从 CSV 读回矩阵。
    /// </summary>
    /// <remarks>
    /// 按<b>位置</b>认行，不按行号。行号会因为表里换了顺序、少了一行而整体串位，
    /// 而串位之后每一行看起来都还是合法的——这是这一页从头到尾的同一条规矩。
    ///
    /// 表里没提到的位子保持原样，不清空：一张只改了两行的表，
    /// 不该把其余六行的值一并抹掉。
    ///
    /// 读不懂的列、认不出的位置逐条报出来，不是"导入失败"了事——
    /// 一张二十列的表说一句"格式不对"，用户只能一列一列试。
    /// </remarks>
    private async Task ImportAsync()
    {
        if (_batch is not { } batch || FindRecipe() is not { } recipe)
        {
            return;
        }

        // 按位置认行，没有位子就没有东西可对。先说清楚，别让人挑完文件才发现。
        if (_batch.Targets.Count == 0)
        {
            await _dialogs.ShowIssuesAsync("导入变量矩阵", [new DialogIssue(
                DialogIssueLevel.Error,
                "这个批次还没有选任何反应位",
                "导入是按「位置」那一列认行的，没有位子就对不上任何一行。"
                    + "先在左边勾几个位子")])
                .ConfigureAwait(true);

            return;
        }

        if (Columns.Count == 0)
        {
            await _dialogs.ShowIssuesAsync("导入变量矩阵", [new DialogIssue(
                DialogIssueLevel.Error,
                "这份配方没有任何「批次可覆盖」的变量",
                "矩阵一列都没有，导进来的值没有地方放。"
                    + "先请方法工程师在配方页把该让批次改的变量勾上「批次可覆盖」")])
                .ConfigureAwait(true);

            return;
        }

        var path = await _dialogs.PickCsvAsync("导入变量矩阵").ConfigureAwait(true);

        if (path is null)
        {
            return;
        }

        string text;

        try
        {
            text = await File.ReadAllTextAsync(path).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            AppLog.Warn($"读取变量矩阵失败：{path}", ex);

            await _dialogs.ShowIssuesAsync("导入变量矩阵", [new DialogIssue(
                DialogIssueLevel.Error, "读不了这个文件", $"{path}：{ex.Message}")])
                .ConfigureAwait(true);

            return;
        }

        var parsed = WorklistText.Parse(text);
        var found = parsed.Issues
            .Select(i => Map(i.Severity, i.Message, i.Remedy))
            .ToList();

        // 不是 UTF-8 的文件，.NET 会把认不出的字节换成 U+FFFD 就继续往下走——
        // <b>于是中文列名全成了问号，而报出来的是"配方里没有这个变量"</b>，
        // 用户对着一个明明写着「硼酸」的表找不出哪里错了。
        // 中文版 Excel 另存 CSV 默认走本地代码页，这条路很常走。
        if (text.Contains('�'))
        {
            found.Insert(0, new DialogIssue(
                DialogIssueLevel.Error,
                "这个文件不是 UTF-8，中文已经读成乱码了",
                "在 Excel 里「另存为」时选「CSV UTF-8（逗号分隔）」再导一次。"
                    + "下面报的列名对不上，多半都是这一条引起的"));
        }

        if (parsed.Rows.Count == 0)
        {
            await _dialogs.ShowIssuesAsync("导入变量矩阵", Condense(found)).ConfigureAwait(true);
            return;
        }

        // 列名先查一遍，不逐行查：一张两百行的表列名写错，
        // 逐行报会刷出两百条一模一样的提示。
        var known = Columns.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        var usable = new List<string>();

        foreach (var column in parsed.Columns.Where(c => !string.IsNullOrWhiteSpace(c)))
        {
            if (string.Equals(column, PositionColumn, StringComparison.Ordinal))
            {
                continue;
            }

            if (known.Contains(column))
            {
                usable.Add(column);
                continue;
            }

            found.Add(new DialogIssue(
                DialogIssueLevel.Warning,
                $"表里有一列叫「{column}」，这一批改不了它",
                recipe.FindVariable(column) is null
                    ? $"配方 {recipe.Name} v{recipe.Version} 里没有这个变量。这一列被跳过了"
                    : "这个变量没有勾「批次可覆盖」，只能由方法工程师在配方里改。这一列被跳过了"));
        }

        if (!parsed.Columns.Any(c => string.Equals(c, PositionColumn, StringComparison.Ordinal)))
        {
            found.Add(new DialogIssue(
                DialogIssueLevel.Error,
                $"表里没有「{PositionColumn}」这一列",
                $"按位置认行，没有这一列就不知道哪一行对应哪个反应位。"
                    + $"先导出一份看看格式"));

            await _dialogs.ShowIssuesAsync("导入变量矩阵", Condense(found)).ConfigureAwait(true);
            return;
        }

        var byPosition = _batch.Targets.ToDictionary(t => t.Describe(), t => t, StringComparer.Ordinal);
        var changed = 0;

        foreach (var row in parsed.Rows)
        {
            if (!row.TryGetValue(PositionColumn, out var position)
                || !byPosition.TryGetValue(position, out var target))
            {
                found.Add(new DialogIssue(
                    DialogIssueLevel.Warning,
                    $"表里的「{(row.TryGetValue(PositionColumn, out var p) ? p : "（空）")}」"
                        + "不在这个批次的目标位里",
                    "这一行被跳过了。在左边勾上那个位子，或者把这一行删掉再导一次"));

                continue;
            }

            foreach (var column in usable)
            {
                var value = row.TryGetValue(column, out var v) ? v : string.Empty;

                // <b>和全批统一值相同的格子不记成单独取值。</b>
                // 记下来的话，导出再导入一次就把整张表就地钉死了——
                // 之后改全批统一值，这些位一个都不跟着变。
                var next = string.Equals(value, Shared(recipe, column), StringComparison.Ordinal)
                    ? null
                    : value;

                if (string.Equals(batch.RowOverride(target.Id, column) ?? string.Empty,
                        next ?? string.Empty, StringComparison.Ordinal))
                {
                    continue;
                }

                batch.SetRowOverride(target.Id, column, next);
                changed++;
            }
        }

        found.Insert(0, new DialogIssue(
            changed > 0 ? DialogIssueLevel.Ok : DialogIssueLevel.Warning,
            changed > 0 ? $"导入完成，改了 {changed} 个格子" : "导入完成，没有一个格子需要改",
            changed > 0
                ? "和全批统一取值相同的格子不记成单独取值——那样导出再导入一次，"
                    + "整张表就会从「跟着全批走」变成「就地钉死」"
                : "表里的值和现在的完全一致。表里没提到的位子保持原样，没有被清空"));

        Rebuild();

        await _dialogs.ShowIssuesAsync("导入变量矩阵", Condense(found)).ConfigureAwait(true);
    }

    // ── 小工具 ────────────────────────────────────────────────────

    private CoreRecipe? FindRecipe()
        => _batch is null ? null : _session.Program?.FindRecipe(_batch.RecipeId);

    private IEnumerable<CoreRecipe> Recipes()
        => _session.Program?.Recipes ?? Enumerable.Empty<CoreRecipe>();

    /// <summary>矩阵行的色标跟着左边那棵树走，两边靠颜色对得上。</summary>
    private Avalonia.Media.IBrush AccentOf(BatchTarget target)
    {
        var key = Key(target);

        foreach (var group in ZoneGroups)
        {
            foreach (var zone in group.Zones)
            {
                if (string.Equals(Key(zone.InstrumentId, zone.GroupId, zone.Address), key, StringComparison.Ordinal))
                {
                    return group.Accent;
                }
            }
        }

        // 台面上已经没有这个位子了（设备被换掉）。矩阵里那一行还在，
        // 给个中性色而不是拿第一组的颜色顶上——顶上去等于说"它属于第一组"。
        return Avalonia.Media.Brushes.Gray;
    }

    private ZoneItemViewModel? FirstFreeZone()
        => ZoneGroups.SelectMany(g => g.Zones).FirstOrDefault(z => !z.IsChosen);

    /// <summary>
    /// 起一个不重名的批次号。
    /// </summary>
    /// <remarks>
    /// 重名的批次在排程和运行页上分不开，而那两个页面正是出事时要翻的地方。
    /// 不用时间戳：同一秒里连点两下「新建」就撞号了，而那种撞号只在
    /// 手快的时候出现，测的时候基本碰不上。
    /// </remarks>
    private static string NextBatchName(WorkcellProgram program)
    {
        var used = program.Batches.Select(b => b.Name).ToHashSet(StringComparer.Ordinal);

        for (var i = program.Batches.Count + 1; ; i++)
        {
            var name = $"批次 {i:D3}";

            if (used.Add(name))
            {
                return name;
            }
        }
    }

    private static string Shared(CoreRecipe recipe, string key)
        => recipe.FindVariable(key)?.DefaultValue ?? string.Empty;

    private static string Key(BatchTarget target)
        => Key(target.InstrumentId ?? Guid.Empty, target.GroupId, target.Address);

    private static string Key(Guid instrumentId, string groupId, string address)
        => $"{instrumentId:N}/{groupId}/{address}";

    private void RaiseCommandStates()
    {
        NewBatchCommand.RaiseCanExecuteChanged();
        CloneBatchCommand.RaiseCanExecuteChanged();
        DeleteBatchCommand.RaiseCanExecuteChanged();
        AddRowCommand.RaiseCanExecuteChanged();
        DuplicateRowCommand.RaiseCanExecuteChanged();
        ResetRowCommand.RaiseCanExecuteChanged();
        GoToRecipeCommand.RaiseCanExecuteChanged();
        CheckCommand.RaiseCanExecuteChanged();
        ExportCsvCommand.RaiseCanExecuteChanged();
        ImportCsvCommand.RaiseCanExecuteChanged();
        ClearOrphansCommand.RaiseCanExecuteChanged();
        ClearOrphanTargetsCommand.RaiseCanExecuteChanged();
    }
}
