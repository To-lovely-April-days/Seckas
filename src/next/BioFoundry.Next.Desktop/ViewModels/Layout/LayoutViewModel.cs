using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Services;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>Layout 页——台面布局。</summary>
/// <remarks>
/// 台面属于当前打开的方法，不属于这个页面。没打开方法时页面显示空状态，
/// 而不是给一个凭空存在、保存不了的台面。
/// </remarks>
public sealed class LayoutViewModel : ObservableObject
{
    /// <summary>台面四周留白（像素）。取 0：台面要贴住视口边缘。</summary>
    private const double StagePaddingInPixels = 0;

    /// <summary>还不知道视口大小时的兜底缩放，第一次 SetViewport 后就会被替换。</summary>
    private const double FallbackScale = 0.3;

    public const double MinZoom = 0.25;
    public const double MaxZoom = 8.0;

    /// <summary>
    /// 吸附容差，单位是**屏幕像素**。
    /// </summary>
    /// <remarks>
    /// 定在像素而不是毫米：用户感知的是"指针离那条线还有多远"，
    /// 这个距离在屏幕上应该恒定。定成毫米的话，放大到 400% 时容差会大得
    /// 满台面乱吸，缩小到 25% 时又几乎吸不上。
    /// </remarks>
    private const double SnapToleranceInPixels = 10;

    /// <summary>
    /// 网格步长（毫米）。没吸上基准线时坐标退到网格上。
    /// </summary>
    /// <remarks>
    /// 这才是吸附里真正天天生效的那一半。基准线（台面边、中线、其他仪器的边）
    /// 在台面上只有寥寥十几条，只有一两台仪器时随手拖能吸上的位置不到 6%，
    /// 用户的体感就是"点了没用"。有网格之后，拖完的坐标一定是 10 的整数倍。
    /// </remarks>
    private const double SnapGridInMillimeters = 10;

    /// <summary>网格线在屏幕上的最小间距。低于这个值就换更粗的档，否则画出来是一片灰。</summary>
    private const double MinGridSpacingInPixels = 22;

    /// <summary>网格可选档位（毫米）。全都是吸附步长的整数倍，格线永远落在吸附点上。</summary>
    private static readonly double[] GridStepsInMillimeters = [10, 20, 50, 100, 200, 500, 1000];

    /// <summary>方向键单步（毫米）。</summary>
    public const double FineStepInMillimeters = 1;

    /// <summary>Shift + 方向键的粗调步长（毫米）。</summary>
    public const double CoarseStepInMillimeters = 10;

    private readonly IInstrumentCatalog _catalog;

    private readonly IProcessOperationCatalog _operations;
    private readonly DeviceImageStore _images;
    private readonly IFileDialogService _dialogs;
    private readonly IWorkcellSession _session;
    private readonly Dictionary<string, InstrumentDefinition> _definitionsById = new(StringComparer.Ordinal);

    private double _fitScale = FallbackScale;
    private double _zoom = 1.0;
    private bool _followViewport = true;
    private bool _fillViewport = true;
    private bool _snapEnabled = true;
    private bool _issuePanelOpen;
    private bool _showGrid;
    private double _gridStepInMillimeters = SnapGridInMillimeters;
    private Deck? _watchedDeck;
    private string _lastIssueSignature = string.Empty;
    private double _viewportWidth;
    private double _viewportHeight;
    private PlacedInstrumentViewModel? _selected;
    private bool _catalogLoaded;

    public LayoutViewModel(
        IInstrumentCatalog catalog,
        IWorkcellSession session,
        IProcessOperationCatalog operations,
        DeviceImageStore images,
        IFileDialogService dialogs)
    {
        _catalog = catalog;
        _session = session;
        _operations = operations;
        _images = images;
        _dialogs = dialogs;

        CheckImagesCommand = new AsyncRelayCommand(CheckImagesAsync);
        CheckDeckCommand = new AsyncRelayCommand(CheckDeckAsync);

        DeleteSelectedCommand = new RelayCommand(DeleteSelected, () => Selected is not null);
        ZoomInCommand = new RelayCommand(() => Zoom *= 1.25);
        ZoomOutCommand = new RelayCommand(() => Zoom /= 1.25);
        ZoomResetCommand = new RelayCommand(ResetZoom);
        ToggleFillModeCommand = new RelayCommand(ToggleFillMode);
        ToggleSnapCommand = new RelayCommand(() => SnapEnabled = !SnapEnabled);
        // 没有问题时点了不展开——面板里没有内容，弹一个空白框只会让人以为坏了。
        ToggleIssuePanelCommand = new RelayCommand(
            () => IsIssuePanelOpen = !IsIssuePanelOpen,
            () => Issues.Count > 0);

        ToggleGridCommand = new RelayCommand(() => ShowGrid = !ShowGrid);
        ClearSelectionCommand = new RelayCommand(() => Selected = null);

        // 只订阅 ProgramChanged，不订阅 Changed。
        // Changed 连"内容改脏了"也会触发，而拖动过程中每动一下模型就会变脏——
        // 订阅 Changed 会导致拖第一下就把 PlacedInstruments 清空重建，拖动对象半路消失。
        _session.ProgramChanged += (_, _) => RebuildFromSession();
    }

    /// <summary>当前方法的台面。没打开方法时为 null。</summary>
    public Deck? Deck => _session.Program?.Deck;

    public bool HasProgram => _session.Program is not null;

    /// <summary>
    /// 仪器库，<b>按功能分组</b>。原型左栏就是这个形态：一条分组栏，下面三列网格。
    /// </summary>
    /// <remarks>
    /// 平铺成一长列的话，十几台设备就是十几屏滚动；而人找设备时脑子里想的是
    /// "我要一个加料的"，不是"它排第几"。
    /// </remarks>
    public ObservableCollection<InstrumentLibraryGroupViewModel> Library { get; } = new();

    public ObservableCollection<PlacedInstrumentViewModel> PlacedInstruments { get; } = new();

    /// <summary>拖动过程中命中的对齐参考线。松手即清空。</summary>
    public ObservableCollection<AlignmentGuideViewModel> Guides { get; } = new();

    /// <summary>当前布局的问题。台面一变就重算。</summary>
    public ObservableCollection<LayoutIssueViewModel> Issues { get; } = new();

    /// <summary>台面底纹网格。只在打开时有内容。</summary>
    public ObservableCollection<AlignmentGuideViewModel> GridLines { get; } = new();

    public RelayCommand ToggleGridCommand { get; }

    /// <summary>是否显示台面网格底纹。</summary>
    public bool ShowGrid
    {
        get => _showGrid;
        set
        {
            if (Set(ref _showGrid, value))
            {
                RebuildGrid();
            }
        }
    }

    public string GridTip => _showGrid
        ? $"隐藏网格（当前每格 {_gridStepInMillimeters:0} mm）"
        : "显示网格底纹";

    /// <summary>
    /// 重建网格线。
    /// </summary>
    /// <remarks>
    /// 步长不是固定的：10mm 的格子在常见缩放下只有 4px 宽，画出来是一片灰。
    /// 这里从吸附网格的整数倍里挑出第一个"在屏幕上不小于 22px"的，
    /// 所以缩放变化时格子疏密会跟着换档，但永远落在吸附点上。
    /// </remarks>
    private void RebuildGrid()
    {
        GridLines.Clear();

        if (!_showGrid || Deck is not { } deck || Scale <= 0)
        {
            RaisePropertyChanged(nameof(GridTip));
            return;
        }

        var step = SnapGridInMillimeters;
        foreach (var candidate in GridStepsInMillimeters)
        {
            step = candidate;
            if (candidate * Scale >= MinGridSpacingInPixels)
            {
                break;
            }
        }

        _gridStepInMillimeters = step;

        var width = deck.WidthInMillimeters * Scale;
        var height = deck.DepthInMillimeters * Scale;

        for (var x = step; x < deck.WidthInMillimeters; x += step)
        {
            GridLines.Add(new AlignmentGuideViewModel(isVertical: true, x * Scale, height));
        }

        for (var y = step; y < deck.DepthInMillimeters; y += step)
        {
            GridLines.Add(new AlignmentGuideViewModel(isVertical: false, y * Scale, width));
        }

        RaisePropertyChanged(nameof(GridTip));
    }

    /// <summary>设备图片自检：每台的两份图在不在、多大。</summary>
    public AsyncRelayCommand CheckImagesCommand { get; }

    /// <summary>台面检查：这个台面接好了没有、能做哪些动词。</summary>
    public AsyncRelayCommand CheckDeckCommand { get; }

    public RelayCommand DeleteSelectedCommand { get; }

    public RelayCommand ZoomInCommand { get; }

    public RelayCommand ZoomOutCommand { get; }

    public RelayCommand ZoomResetCommand { get; }

    public RelayCommand ToggleFillModeCommand { get; }

    public RelayCommand ToggleSnapCommand { get; }

    public RelayCommand ClearSelectionCommand { get; }

    /// <summary>拖动时是否吸附对齐。</summary>
    public bool SnapEnabled
    {
        get => _snapEnabled;
        set
        {
            if (!Set(ref _snapEnabled, value))
            {
                return;
            }

            ClearGuides();
            RaisePropertyChanged(nameof(SnapModeText));
            RaisePropertyChanged(nameof(SnapModeTip));
        }
    }

    public string SnapModeText => _snapEnabled ? "吸附" : "自由";

    public string SnapModeTip => _snapEnabled
        ? $"已开启吸附：坐标落在 {SnapGridInMillimeters:0} mm 网格上；" +
          "靠近台面边缘、中线或其他仪器时改为对齐它们并画出参考线。按住 Alt 可临时关闭"
        : "已关闭吸附：拖到哪就是哪，坐标不取整";

    public RelayCommand ToggleIssuePanelCommand { get; }

    /// <summary>问题列表是否展开。默认收起，只显示一行摘要。</summary>
    public bool IsIssuePanelOpen
    {
        get => _issuePanelOpen;
        set => Set(ref _issuePanelOpen, value);
    }

    public bool HasIssues => Issues.Count > 0;

    public bool HasErrors => Issues.Any(i => i.IsError);

    /// <summary>
    /// 悬浮钮的等级附加类：<c>ok</c> / <c>warn</c> / <c>err</c>。
    /// </summary>
    /// <remarks>
    /// 只给出等级名，颜色由样式表里的 <c>.issueFab.ok/.warn/.err</c> 决定。
    /// ViewModel 不返回画刷——那是老代码 <c>Instrument.ColorBrush</c> 的开端。
    /// </remarks>
    public string IssueLevel => Issues.Count == 0 ? "ok" : HasErrors ? "err" : "warn";

    // 三个等级各给一个独立的布尔，而不是让视图去组合 !HasIssues / HasErrors。
    // 组合写法要靠样式表的声明顺序来决定谁赢，那是隐式依赖，改动样式顺序就会静默出错。
    public bool IsIssueOk => IssueLevel == "ok";

    public bool IsIssueWarning => IssueLevel == "warn";

    public bool IsIssueError => IssueLevel == "err";

    /// <summary>徽标上的条数。</summary>
    public string IssueCountText => Issues.Count.ToString();

    /// <summary>右上角徽标只在有问题时出现。</summary>
    public bool ShowIssueBadge => Issues.Count > 0;

    /// <summary>没有问题时圆钮里画对勾，有问题时画感叹号。</summary>
    public bool ShowIssueCheck => Issues.Count == 0;

    /// <summary>面板抬头右侧的计数。</summary>
    public string IssueCaptionCount => $"{Issues.Count} 项";

    /// <summary>
    /// 悬浮钮的提示语。
    /// </summary>
    /// <remarks>
    /// 没问题时也要说出来——"检查过了、没发现问题"和"根本没检查"对用户是两回事。
    /// 绿色对勾加这句提示，两者合起来才说全。
    /// </remarks>
    public string IssueSummaryText
    {
        get
        {
            if (Issues.Count == 0)
            {
                return "台面配置没有发现问题";
            }

            var errors = Issues.Count(i => i.IsError);
            var warnings = Issues.Count - errors;

            return (errors, warnings) switch
            {
                (0, _) => $"{warnings} 条提示",
                (_, 0) => $"{errors} 个问题",
                _ => $"{errors} 个问题 · {warnings} 条提示"
            };
        }
    }

    /// <summary>缩放倍数。1.0 表示台面正好铺满视口。</summary>
    public double Zoom
    {
        get => _zoom;
        set
        {
            var clamped = Math.Clamp(value, MinZoom, MaxZoom);
            if (!Set(ref _zoom, clamped))
            {
                return;
            }

            // 手动缩放过就不再跟随窗口大小，否则一改窗口用户的缩放就被冲掉。
            _followViewport = false;
            ApplyScale();
        }
    }

    /// <summary>像素每毫米。由「铺满视口的比例 × 缩放倍数」得出。</summary>
    public double Scale => _fitScale * _zoom;

    public double DeckWidth => (Deck?.WidthInMillimeters ?? 0) * Scale;

    public double DeckHeight => (Deck?.DepthInMillimeters ?? 0) * Scale;

    public string DeckSizeText => Deck is { } deck
        ? $"{deck.WidthInMillimeters:0} × {deck.DepthInMillimeters:0} mm"
        : "—";

    public string ZoomPercentText => $"{_zoom * 100:0}%";

    public string FillModeText => _fillViewport ? "完整" : "铺满";

    public string FillModeTip => _fillViewport
        ? "切换到完整显示：一屏看全整个台面，宽高比不同处会有留白"
        : "切换到铺满视口：短边贴边，长边溢出可滚动";

    /// <summary>台面宽度（毫米）。工作站的真实物理尺寸，由用户按自己的台子填。</summary>
    public double DeckWidthInMillimeters
    {
        get => Deck?.WidthInMillimeters ?? 0;
        set
        {
            if (Deck is not { } deck)
            {
                return;
            }

            var clamped = Math.Clamp(value, 100, 20000);
            if (Math.Abs(deck.WidthInMillimeters - clamped) < 1e-6)
            {
                return;
            }

            deck.WidthInMillimeters = clamped;
            OnDeckSizeChanged();
        }
    }

    /// <summary>台面进深（毫米）。</summary>
    public double DeckDepthInMillimeters
    {
        get => Deck?.DepthInMillimeters ?? 0;
        set
        {
            if (Deck is not { } deck)
            {
                return;
            }

            var clamped = Math.Clamp(value, 100, 20000);
            if (Math.Abs(deck.DepthInMillimeters - clamped) < 1e-6)
            {
                return;
            }

            deck.DepthInMillimeters = clamped;
            OnDeckSizeChanged();
        }
    }

    public PlacedInstrumentViewModel? Selected
    {
        get => _selected;
        set
        {
            var previous = _selected;
            if (!Set(ref _selected, value))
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

            DeleteSelectedCommand.RaiseCanExecuteChanged();
            RaisePropertyChanged(nameof(HasSelection));
            RaisePropertyChanged(nameof(ShowDeckProperties));
        }
    }

    public bool HasSelection => Selected is not null;

    /// <summary>右栏显示台面自身的属性：打开了方法、且没选中任何仪器。</summary>
    public bool ShowDeckProperties => HasProgram && !HasSelection;

    /// <summary>打开了方法但台面上还没有仪器。</summary>
    public bool IsEmpty => HasProgram && PlacedInstruments.Count == 0;

    public async Task LoadAsync()
    {
        if (!_catalogLoaded)
        {
            try
            {
                var definitions = await _catalog.GetAllAsync().ConfigureAwait(true);

                Library.Clear();
                _definitionsById.Clear();

                var items = new List<InstrumentLibraryItemViewModel>();

                foreach (var definition in definitions)
                {
                    var captured = definition;
                    _definitionsById[captured.Id] = captured;
                    items.Add(new InstrumentLibraryItemViewModel(
                        captured,
                        new RelayCommand(() => Place(captured)),
                        _images));
                }

                foreach (var group in InstrumentLibraryGroups.Build(items))
                {
                    Library.Add(group);
                }
            }
            catch (Exception ex)
            {
                AppLog.Error("加载仪器目录失败", ex);
            }
            finally
            {
                _catalogLoaded = true;
            }
        }

        RebuildFromSession();
    }

    /// <summary>换了方法之后，按新台面重建画布上的仪器。</summary>
    private void RebuildFromSession()
    {
        Selected = null;
        ClearGuides();

        // 换台面就把校验的订阅挪过去。忘了退订的话，旧方法的台面
        // 还会继续触发校验，报的却是新方法的问题。
        if (_watchedDeck is not null)
        {
            _watchedDeck.Changed -= OnDeckChanged;
        }

        _watchedDeck = Deck;

        if (_watchedDeck is not null)
        {
            _watchedDeck.Changed += OnDeckChanged;
        }

        // 先断订阅再清空。模型比这些视图模型活得久，不断开就会越切页面挂得越多。
        foreach (var stale in PlacedInstruments)
        {
            stale.Detach();
        }

        PlacedInstruments.Clear();

        // 目录还没加载完就先不铺仪器。这时 _definitionsById 是空的，
        // 硬铺只会给每台仪器刷一条"型号不在目录中"的假警告。
        // 用户第一次进 Layout 页时 LoadAsync 会再调一次这里，那时才是真的。
        if (_catalogLoaded && Deck is { } deck)
        {
            foreach (var model in deck.Instruments)
            {
                if (_definitionsById.TryGetValue(model.DefinitionId, out var definition))
                {
                    PlacedInstruments.Add(new PlacedInstrumentViewModel(model, definition, Scale)
                    {
                        Photo = _images.Thumbnail(definition.Id),
                        LargePhoto = _images.Large(definition.Id)
                    });
                }
                else
                {
                    // 目录里没有这个型号——多半是方法来自装了别的驱动的机器。
                    // 如实记下来，不要静默丢掉一台仪器。
                    AppLog.Warn($"方法里的仪器型号不在目录中，已跳过: {model.DefinitionId} ({model.InstanceName})");
                }
            }
        }

        RecomputeFit();
        RaiseDeckPropertiesChanged();
        Validate();
    }

    private void OnDeckChanged(object? sender, ModelChangedEventArgs e) => Validate();

    /// <summary>重算布局问题。</summary>
    /// <remarks>
    /// 拖动过程中每动一下都会走到这里。仪器数量在几十的量级，
    /// 两两比较的开销可以忽略；真正要防的是每次都重建列表导致界面抖动，
    /// 所以先比对一个签名，结果没变就不动集合。
    /// </remarks>
    private void Validate()
    {
        var items = new List<PlacedFootprint>(PlacedInstruments.Count);
        foreach (var instrument in PlacedInstruments)
        {
            items.Add(new PlacedFootprint(
                instrument.Id,
                instrument.InstanceName,
                new FootprintRect(
                    instrument.LeftInMillimeters, instrument.TopInMillimeters,
                    instrument.WidthInMillimeters, instrument.DepthInMillimeters)));
        }

        var found = Deck is { } deck
            ? LayoutValidator.Validate(items, deck.WidthInMillimeters, deck.DepthInMillimeters)
            : Array.Empty<LayoutIssue>();

        var signature = string.Join('\n', found.Select(i => $"{i.Severity}|{i.Message}"));
        if (signature == _lastIssueSignature)
        {
            return;
        }

        _lastIssueSignature = signature;

        Issues.Clear();
        foreach (var issue in found)
        {
            Issues.Add(new LayoutIssueViewModel(issue, BuildRevealCommand(issue)));
        }

        // 没有问题时面板没有内容可看，收起来，免得留一个空白框。
        if (Issues.Count == 0)
        {
            IsIssuePanelOpen = false;
        }

        ToggleIssuePanelCommand.RaiseCanExecuteChanged();

        RaisePropertyChanged(nameof(HasIssues));
        RaisePropertyChanged(nameof(HasErrors));
        RaisePropertyChanged(nameof(IssueLevel));
        RaisePropertyChanged(nameof(IsIssueOk));
        RaisePropertyChanged(nameof(IsIssueWarning));
        RaisePropertyChanged(nameof(IsIssueError));
        RaisePropertyChanged(nameof(IssueCountText));
        RaisePropertyChanged(nameof(ShowIssueBadge));
        RaisePropertyChanged(nameof(ShowIssueCheck));
        RaisePropertyChanged(nameof(IssueCaptionCount));
        RaisePropertyChanged(nameof(IssueSummaryText));
    }

    /// <summary>让"点一条问题就选中那台仪器"成立。找不到对应仪器时不给命令，按钮就不可点。</summary>
    private RelayCommand? BuildRevealCommand(LayoutIssue issue)
    {
        if (issue.InstrumentId is not { } id)
        {
            return null;
        }

        var target = PlacedInstruments.FirstOrDefault(i => i.Id == id);
        return target is null ? null : new RelayCommand(() => Selected = target);
    }

    /// <summary>把一个型号放到台面中心。</summary>
    public void Place(InstrumentDefinition definition)
    {
        if (Deck is not { } deck)
        {
            return;
        }

        var left = (deck.WidthInMillimeters - definition.WidthInMillimeters) / 2;
        var top = (deck.DepthInMillimeters - definition.DepthInMillimeters) / 2;

        const double stepInMillimeters = 40;
        while (deck.Instruments.Any(i =>
                   Math.Abs(i.LeftInMillimeters - left) < 1 && Math.Abs(i.TopInMillimeters - top) < 1))
        {
            left += stepInMillimeters;
            top += stepInMillimeters;
        }

        // 这里刻意不吸附：上面那个 while 就是为了错开已有仪器，
        // 吸附会把它又拉回中心，变成一堆仪器叠在一起。
        PlaceAt(definition, left, top, allowSnap: false);
    }

    /// <summary>把一个型号放到指定毫米坐标（拖拽落点走这里）。</summary>
    /// <param name="centerOnPoint">true 表示传入的是希望的中心点，会换算成左上角。</param>
    /// <param name="allowSnap">落点是否吸附对齐。</param>
    public PlacedInstrumentViewModel? PlaceAt(
        InstrumentDefinition definition, double leftInMillimeters, double topInMillimeters,
        bool centerOnPoint = false, bool allowSnap = true)
    {
        if (Deck is not { } deck)
        {
            return null;
        }

        if (centerOnPoint)
        {
            leftInMillimeters -= definition.WidthInMillimeters / 2;
            topInMillimeters -= definition.DepthInMillimeters / 2;
        }

        if (allowSnap && _snapEnabled)
        {
            // 新仪器还不在列表里，用 Guid.Empty 当"排除谁都不排除"。
            // Guid.NewGuid 不会产出 Empty，不会误伤已有仪器。
            (leftInMillimeters, topInMillimeters) = ApplySnap(
                Guid.Empty, leftInMillimeters, topInMillimeters,
                definition.WidthInMillimeters, definition.DepthInMillimeters);
        }

        var (left, top) = deck.Clamp(
            leftInMillimeters, topInMillimeters,
            definition.WidthInMillimeters, definition.DepthInMillimeters);

        var model = new PlacedInstrument(Guid.NewGuid(), definition.Id)
        {
            InstanceName = deck.SuggestInstanceName(definition.Model),

            // 保留 0.1mm：吸附到别人的中线时落点可能是半毫米，
            // 取整会把刚对齐上的边又推开一点点。
            LeftInMillimeters = Math.Round(left, 1),
            TopInMillimeters = Math.Round(top, 1)
        };

        deck.Instruments.Add(model);

        var viewModel = new PlacedInstrumentViewModel(model, definition, Scale)
        {
            Photo = _images.Thumbnail(definition.Id),
            LargePhoto = _images.Large(definition.Id)
        };
        PlacedInstruments.Add(viewModel);
        Selected = viewModel;

        // 放完就把参考线收掉：它是拖动过程中的反馈，不是放置结果的一部分。
        ClearGuides();

        // Deck.Changed 在上面 deck.Instruments.Add 的那一刻就触发过一次校验了，
        // 但那时 PlacedInstruments 里还没有这台新仪器，校验看到的是旧列表。
        // 这里补一次，让结果对得上。
        Validate();

        RaisePropertyChanged(nameof(IsEmpty));
        AppLog.Info($"放置仪器 {model.InstanceName} ({definition.Id}) @ {model.LeftInMillimeters},{model.TopInMillimeters} mm");

        return viewModel;
    }

    /// <summary>按 Id 找型号定义。拖放时从数据里拿到的是 Id。</summary>
    public InstrumentDefinition? FindDefinition(string definitionId)
        => _definitionsById.GetValueOrDefault(definitionId);

    /// <summary>把一台仪器移到指定毫米坐标，自动约束在台面内。</summary>
    /// <param name="allowSnap">
    /// 拖动时传 true（吸附对齐），键盘微调传 false——
    /// 微调要的就是精确的 1mm/10mm，被吸附拽走就没法用它做精细调整了。
    /// </param>
    public void MoveTo(PlacedInstrumentViewModel instrument, double leftInMillimeters, double topInMillimeters,
        bool allowSnap = true)
    {
        if (Deck is not { } deck)
        {
            return;
        }

        if (allowSnap && _snapEnabled)
        {
            (leftInMillimeters, topInMillimeters) = ApplySnap(
                instrument.Id, leftInMillimeters, topInMillimeters,
                instrument.WidthInMillimeters, instrument.DepthInMillimeters);
        }
        else
        {
            ClearGuides();
        }

        var (left, top) = deck.Clamp(
            leftInMillimeters, topInMillimeters,
            instrument.WidthInMillimeters, instrument.DepthInMillimeters);

        instrument.LeftInMillimeters = Math.Round(left, 1);
        instrument.TopInMillimeters = Math.Round(top, 1);
    }

    /// <summary>键盘微调选中的仪器。</summary>
    public void NudgeSelected(double deltaXInMillimeters, double deltaYInMillimeters)
    {
        if (Selected is not { } target)
        {
            return;
        }

        MoveTo(
            target,
            target.LeftInMillimeters + deltaXInMillimeters,
            target.TopInMillimeters + deltaYInMillimeters,
            allowSnap: false);
    }

    /// <summary>拖动结束时由视图调用。</summary>
    public void ClearGuides()
    {
        if (Guides.Count > 0)
        {
            Guides.Clear();
        }
    }

    /// <summary>算出吸附后的落点，并把命中的参考线放进 <see cref="Guides"/>。</summary>
    private (double Left, double Top) ApplySnap(
        Guid movingId, double left, double top, double width, double depth)
    {
        ClearGuides();

        if (Deck is not { } deck || Scale <= 0)
        {
            return (left, top);
        }

        var others = new List<FootprintRect>(PlacedInstruments.Count);
        foreach (var item in PlacedInstruments)
        {
            if (item.Id == movingId)
            {
                continue;
            }

            others.Add(new FootprintRect(
                item.LeftInMillimeters, item.TopInMillimeters,
                item.WidthInMillimeters, item.DepthInMillimeters));
        }

        var outcome = DeckSnapper.Snap(
            new FootprintRect(left, top, width, depth),
            others,
            deck.WidthInMillimeters,
            deck.DepthInMillimeters,
            SnapToleranceInPixels / Scale,
            SnapGridInMillimeters);

        var deckWidthInPixels = deck.WidthInMillimeters * Scale;
        var deckDepthInPixels = deck.DepthInMillimeters * Scale;

        if (outcome.VerticalGuideInMillimeters is { } verticalGuide)
        {
            Guides.Add(new AlignmentGuideViewModel(
                isVertical: true,
                InsideDeck(verticalGuide * Scale, deckWidthInPixels),
                deckDepthInPixels));
        }

        if (outcome.HorizontalGuideInMillimeters is { } horizontalGuide)
        {
            Guides.Add(new AlignmentGuideViewModel(
                isVertical: false,
                InsideDeck(horizontalGuide * Scale, deckDepthInPixels),
                deckWidthInPixels));
        }

        return (outcome.LeftInMillimeters, outcome.TopInMillimeters);
    }

    /// <summary>
    /// 把参考线的像素位置收进台面范围内。
    /// </summary>
    /// <remarks>
    /// 吸附到台面右边缘/下边缘时，线正好落在 extent 处——那已经在台面矩形之外，
    /// 一条 1px 的线会整根看不见。往回收 1px 让它贴着边框内侧。
    /// </remarks>
    private static double InsideDeck(double positionInPixels, double extentInPixels)
        => Math.Clamp(positionInPixels, 0, Math.Max(0, extentInPixels - 1));

    /// <summary>设置旋转角，归一化到 [0, 360)。</summary>
    public void Rotate(PlacedInstrumentViewModel instrument, double degrees)
    {
        var normalized = degrees % 360;
        if (normalized < 0)
        {
            normalized += 360;
        }

        instrument.RotationInDegrees = Math.Round(normalized);
    }

    /// <summary>像素增量换算成毫米增量。拖动时用。</summary>
    public double PixelsToMillimeters(double pixels) => Scale > 0 ? pixels / Scale : 0;

    /// <summary>视口尺寸变化时由视图调用，重算「铺满」对应的比例。</summary>
    public void SetViewport(double widthInPixels, double heightInPixels)
    {
        _viewportWidth = widthInPixels;
        _viewportHeight = heightInPixels;
        RecomputeFit();
    }

    private void RecomputeFit()
    {
        if (Deck is not { } deck)
        {
            return;
        }

        var usableWidth = _viewportWidth - StagePaddingInPixels * 2;
        var usableHeight = _viewportHeight - StagePaddingInPixels * 2;

        if (usableWidth <= 0 || usableHeight <= 0
            || deck.WidthInMillimeters <= 0 || deck.DepthInMillimeters <= 0)
        {
            return;
        }

        // 覆盖模式取两个方向缩放比的较大值，台面四边都铺满，长边溢出交给滚动。
        // 仍然是等比缩放：毫米比例精确，不是拉伸。
        var widthRatio = usableWidth / deck.WidthInMillimeters;
        var heightRatio = usableHeight / deck.DepthInMillimeters;
        _fitScale = _fillViewport
            ? Math.Max(widthRatio, heightRatio)
            : Math.Min(widthRatio, heightRatio);

        ApplyScale();
    }

    private void ResetZoom()
    {
        _followViewport = true;
        Set(ref _zoom, 1.0);
        RecomputeFit();
    }

    private void ToggleFillMode()
    {
        _fillViewport = !_fillViewport;
        _followViewport = true;
        Set(ref _zoom, 1.0);

        RaisePropertyChanged(nameof(FillModeText));
        RaisePropertyChanged(nameof(FillModeTip));

        RecomputeFit();
    }

    private void ApplyScale()
    {
        // 参考线存的是算好的像素坐标，缩放一变就不对了。
        // 它只在拖动过程中有意义，直接收掉，不去重算。
        ClearGuides();

        var scale = Scale;
        foreach (var instrument in PlacedInstruments)
        {
            instrument.ApplyScale(scale);
        }

        RaisePropertyChanged(nameof(Scale));
        RaisePropertyChanged(nameof(DeckWidth));
        RaisePropertyChanged(nameof(DeckHeight));
        RaisePropertyChanged(nameof(ZoomPercentText));

        // 网格线存的是算好的像素坐标，缩放一变全都不对了，整体重画。
        RebuildGrid();
    }

    private void OnDeckSizeChanged()
    {
        RaiseDeckPropertiesChanged();
        RecomputeFit();
    }

    private void RaiseDeckPropertiesChanged()
    {
        RaisePropertyChanged(nameof(Deck));
        RaisePropertyChanged(nameof(HasProgram));
        RaisePropertyChanged(nameof(ShowDeckProperties));
        RaisePropertyChanged(nameof(IsEmpty));
        RaisePropertyChanged(nameof(DeckWidthInMillimeters));
        RaisePropertyChanged(nameof(DeckDepthInMillimeters));
        RaisePropertyChanged(nameof(DeckSizeText));
        RaisePropertyChanged(nameof(DeckWidth));
        RaisePropertyChanged(nameof(DeckHeight));
    }

    private void DeleteSelected()
    {
        if (Selected is not { } target || Deck is not { } deck)
        {
            return;
        }

        var model = deck.Find(target.Id);
        if (model is not null)
        {
            deck.Instruments.Remove(model);
        }

        PlacedInstruments.Remove(target);
        target.Detach();
        Selected = null;

        // 同 PlaceAt：删除时 Deck.Changed 先于 PlacedInstruments 更新触发，
        // 那一次校验看到的还是删之前的列表。
        Validate();

        RaisePropertyChanged(nameof(IsEmpty));
    }

    /// <summary>
    /// 逐台报设备图片在不在。
    /// </summary>
    /// <remarks>
    /// <b>缺图不会让界面裂</b>——回落到矢量图标照样能摆能拖。正因为不裂，
    /// 用户看着一堆通用图标时分不出是"我文件名写错了"还是"这台本来就没图"。
    /// 逐台报出来，连尺寸一起：把 @2x 放成 64×64 这种事，光看界面看不出来。
    ///
    /// 复用校核那个弹窗，不另做一个：一个列一串结果的窗子，
    /// 做两个迟早会长成两个样子。
    /// </remarks>
    private async Task CheckImagesAsync()
    {
        var definitions = Library.SelectMany(g => g.Items).Select(i => i.Definition).ToList();

        if (definitions.Count == 0)
        {
            await _dialogs.ShowIssuesAsync("设备图片自检", [new DialogIssue(
                DialogIssueLevel.Warning, "仪器目录还没加载完", "稍等一下再试")])
                .ConfigureAwait(true);

            return;
        }

        var audit = _images.Audit(definitions.Select(d => d.Id));
        var byId = definitions.ToDictionary(d => d.Id, d => d.DisplayName, StringComparer.Ordinal);

        var issues = new List<DialogIssue>
        {
            new(DialogIssueLevel.Ok,
                $"图片放在 {_images.Folder}",
                "文件名就是驱动 id：pump-1.png 是列表和台面上的缩略图，"
                    + "pump-1@2x.png 是属性面板那张大图")
        };

        foreach (var item in audit.Where(a => a.Thumbnail is null || a.Large is null))
        {
            var name = byId.TryGetValue(item.Id, out var display) ? display : item.Id;

            issues.Add(new DialogIssue(
                DialogIssueLevel.Warning,
                $"{name}（{item.Id}）缺图：{Missing(item)}",
                $"放一张 {item.Id}.png 进去就行。缺着也能用，只是回落成通用矢量图标，"
                    + "认得出大类但认不出具体型号"));
        }

        if (issues.Count == 1)
        {
            issues.Add(new DialogIssue(
                DialogIssueLevel.Ok,
                $"{audit.Count} 台设备的两份图都在",
                string.Join("、", audit.Take(3).Select(a => $"{a.Id} {a.Thumbnail} / {a.Large}"))
                    + (audit.Count > 3 ? " …" : string.Empty)));
        }

        await _dialogs.ShowIssuesAsync("设备图片自检", issues).ConfigureAwait(true);
    }

    /// <summary>
    /// 台面检查。
    /// </summary>
    /// <remarks>
    /// <b>不需要配方就能问。</b>装机那天顺序就是这样：先摆设备、填 IP、
    /// 确认驱动认得它们，然后才开始写方法。要是只有"配着方法才能检查"这一条路，
    /// 那天没有任何东西能告诉工程师"你还差什么"。
    ///
    /// 结果分两截：先说问题（型号不在目录里、连接参数没填），
    /// 再说这个台面能做什么、做不了什么。<b>做不了的那截是 Ok 级</b>——
    /// 一个只做流动化学的台面做不了旋蒸，那是事实不是故障，
    /// 标成警告只会让人学会跳过整个弹窗。
    /// </remarks>
    private async Task CheckDeckAsync()
    {
        if (Deck is not { } deck)
        {
            await _dialogs.ShowIssuesAsync("台面检查", [new DialogIssue(
                DialogIssueLevel.Warning, "还没有打开方法", "台面属于方法。先在起始页新建或打开一份")])
                .ConfigureAwait(true);

            return;
        }

        var definitions = _definitionsById.Values.ToList();
        if (definitions.Count == 0)
        {
            await _dialogs.ShowIssuesAsync("台面检查", [new DialogIssue(
                DialogIssueLevel.Warning, "仪器目录还没加载完", "稍等一下再试")])
                .ConfigureAwait(true);

            return;
        }

        var result = DeckReadiness.Check(deck, definitions, _operations.All);
        var issues = new List<DialogIssue>();

        foreach (var finding in result.Findings)
        {
            issues.Add(new DialogIssue(
                finding.Severity == IssueSeverity.Error ? DialogIssueLevel.Error : DialogIssueLevel.Warning,
                finding.Message,
                finding.Remedy));
        }

        issues.Add(new DialogIssue(
            DialogIssueLevel.Ok,
            $"台面上 {result.DeviceCount} 台设备"
                + (result.WareCount > 0 ? $" + {result.WareCount} 件器皿" : string.Empty)
                + $"，一共覆盖 {result.Capabilities.Count} 项能力",
            result.Capabilities.Count == 0
                ? "一项能力都没有，任何一步都派不出去"
                : string.Join("、", result.Capabilities)));

        var total = result.Runnable.Count + result.Blocked.Count;
        issues.Add(new DialogIssue(
            DialogIssueLevel.Ok,
            $"{total} 个硬件动词里做得了 {result.Runnable.Count} 个",
            result.Runnable.Count == 0
                ? "一个都做不了。先确认设备的驱动有没有报出能力"
                : string.Join("、", result.Runnable.Select(o => o.DisplayName))));

        if (result.Blocked.Count > 0)
        {
            // 这里刻意用 Ok 级而不是警告：台面只要覆盖你要跑的方法就够了，
            // 不必覆盖全部动词。列出来是为了让人知道"想做这件事还缺什么"，
            // 不是为了判它不合格。
            issues.Add(new DialogIssue(
                DialogIssueLevel.Ok,
                $"做不了的有 {result.Blocked.Count} 个",
                string.Join("；", result.Blocked.Select(
                    b => $"{b.Operation.DisplayName} 缺 {string.Join(" + ", b.MissingCapabilities)}"))));
        }

        if (result.Simulated.Count > 0)
        {
            issues.Add(new DialogIssue(
                DialogIssueLevel.Ok,
                $"{result.Simulated.Count} 台走仿真：{string.Join("、", result.Simulated)}",
                "仿真的设备不接真硬件。一份「跑通了」的记录里如果有仿真设备，那句话的含义完全不同"));
        }

        await _dialogs.ShowIssuesAsync("台面检查", issues).ConfigureAwait(true);
    }

    private static string Missing(DeviceImageAudit item) => (item.Thumbnail, item.Large) switch
    {
        (null, null) => "缩略图和大图都没有",
        (null, _) => $"缺缩略图（大图 {item.Large} 在）",
        _ => $"缺大图（缩略图 {item.Thumbnail} 在）"
    };
}
