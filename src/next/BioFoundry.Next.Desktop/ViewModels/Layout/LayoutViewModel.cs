using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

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

    private readonly IInstrumentCatalog _catalog;
    private readonly IWorkcellSession _session;
    private readonly Dictionary<string, InstrumentDefinition> _definitionsById = new(StringComparer.Ordinal);

    private double _fitScale = FallbackScale;
    private double _zoom = 1.0;
    private bool _followViewport = true;
    private bool _fillViewport = true;
    private double _viewportWidth;
    private double _viewportHeight;
    private PlacedInstrumentViewModel? _selected;
    private bool _catalogLoaded;

    public LayoutViewModel(IInstrumentCatalog catalog, IWorkcellSession session)
    {
        _catalog = catalog;
        _session = session;

        DeleteSelectedCommand = new RelayCommand(DeleteSelected, () => Selected is not null);
        ZoomInCommand = new RelayCommand(() => Zoom *= 1.25);
        ZoomOutCommand = new RelayCommand(() => Zoom /= 1.25);
        ZoomResetCommand = new RelayCommand(ResetZoom);
        ToggleFillModeCommand = new RelayCommand(ToggleFillMode);
        ClearSelectionCommand = new RelayCommand(() => Selected = null);

        // 只订阅 ProgramChanged，不订阅 Changed。
        // Changed 连"内容改脏了"也会触发，而拖动过程中每动一下模型就会变脏——
        // 订阅 Changed 会导致拖第一下就把 PlacedInstruments 清空重建，拖动对象半路消失。
        _session.ProgramChanged += (_, _) => RebuildFromSession();
    }

    /// <summary>当前方法的台面。没打开方法时为 null。</summary>
    public Deck? Deck => _session.Program?.Deck;

    public bool HasProgram => _session.Program is not null;

    public ObservableCollection<InstrumentLibraryItemViewModel> Library { get; } = new();

    public ObservableCollection<PlacedInstrumentViewModel> PlacedInstruments { get; } = new();

    public RelayCommand DeleteSelectedCommand { get; }

    public RelayCommand ZoomInCommand { get; }

    public RelayCommand ZoomOutCommand { get; }

    public RelayCommand ZoomResetCommand { get; }

    public RelayCommand ToggleFillModeCommand { get; }

    public RelayCommand ClearSelectionCommand { get; }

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

                foreach (var definition in definitions)
                {
                    _definitionsById[definition.Id] = definition;
                    Library.Add(new InstrumentLibraryItemViewModel(
                        definition,
                        new RelayCommand(() => Place(definition))));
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
                    PlacedInstruments.Add(new PlacedInstrumentViewModel(model, definition, Scale));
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

        PlaceAt(definition, left, top);
    }

    /// <summary>把一个型号放到指定毫米坐标（拖拽落点走这里）。</summary>
    /// <param name="centerOnPoint">true 表示传入的是希望的中心点，会换算成左上角。</param>
    public PlacedInstrumentViewModel? PlaceAt(
        InstrumentDefinition definition, double leftInMillimeters, double topInMillimeters,
        bool centerOnPoint = false)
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

        var (left, top) = deck.Clamp(
            leftInMillimeters, topInMillimeters,
            definition.WidthInMillimeters, definition.DepthInMillimeters);

        var model = new PlacedInstrument(Guid.NewGuid(), definition.Id)
        {
            InstanceName = deck.SuggestInstanceName(definition.Model),
            LeftInMillimeters = Math.Round(left),
            TopInMillimeters = Math.Round(top)
        };

        deck.Instruments.Add(model);

        var viewModel = new PlacedInstrumentViewModel(model, definition, Scale);
        PlacedInstruments.Add(viewModel);
        Selected = viewModel;

        RaisePropertyChanged(nameof(IsEmpty));
        AppLog.Info($"放置仪器 {model.InstanceName} ({definition.Id}) @ {model.LeftInMillimeters},{model.TopInMillimeters} mm");

        return viewModel;
    }

    /// <summary>按 Id 找型号定义。拖放时从数据里拿到的是 Id。</summary>
    public InstrumentDefinition? FindDefinition(string definitionId)
        => _definitionsById.GetValueOrDefault(definitionId);

    /// <summary>把一台仪器移到指定毫米坐标，自动约束在台面内。</summary>
    public void MoveTo(PlacedInstrumentViewModel instrument, double leftInMillimeters, double topInMillimeters)
    {
        if (Deck is not { } deck)
        {
            return;
        }

        var (left, top) = deck.Clamp(
            leftInMillimeters, topInMillimeters,
            instrument.WidthInMillimeters, instrument.DepthInMillimeters);

        instrument.LeftInMillimeters = Math.Round(left, 1);
        instrument.TopInMillimeters = Math.Round(top, 1);
    }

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
        var scale = Scale;
        foreach (var instrument in PlacedInstruments)
        {
            instrument.ApplyScale(scale);
        }

        RaisePropertyChanged(nameof(Scale));
        RaisePropertyChanged(nameof(DeckWidth));
        RaisePropertyChanged(nameof(DeckHeight));
        RaisePropertyChanged(nameof(ZoomPercentText));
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

        RaisePropertyChanged(nameof(IsEmpty));
    }
}
