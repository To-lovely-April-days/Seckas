using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>Layout 页——台面布局。</summary>
public sealed class LayoutViewModel : ObservableObject
{
    /// <summary>
    /// 台面四周留白（像素）。
    /// </summary>
    /// <remarks>
    /// 取 0：台面要贴着视口边缘。留白会让人以为"台面就这么大"，
    /// 而实际上剩下的空间只是宽高比不同导致的——那部分不属于台面。
    /// </remarks>
    private const double StagePaddingInPixels = 0;

    /// <summary>还不知道视口大小时的兜底缩放，第一次 SetViewport 后就会被替换。</summary>
    private const double FallbackScale = 0.3;

    public const double MinZoom = 0.25;
    public const double MaxZoom = 8.0;

    private readonly IInstrumentCatalog _catalog;
    private readonly Dictionary<string, InstrumentDefinition> _definitionsById = new(StringComparer.Ordinal);

    private double _fitScale = FallbackScale;
    private double _zoom = 1.0;
    private bool _followViewport = true;

    /// <summary>
    /// true = 铺满视口（覆盖，长边溢出可滚动）；false = 完整显示台面（适应，会有留白）。
    /// </summary>
    private bool _fillViewport = true;
    private PlacedInstrumentViewModel? _selected;
    private bool _hasLoaded;

    public LayoutViewModel(IInstrumentCatalog catalog)
    {
        _catalog = catalog;

        DeleteSelectedCommand = new RelayCommand(DeleteSelected, () => Selected is not null);
        ZoomInCommand = new RelayCommand(() => Zoom *= 1.25);
        ZoomOutCommand = new RelayCommand(() => Zoom /= 1.25);
        ZoomResetCommand = new RelayCommand(ResetZoom);
        ToggleFillModeCommand = new RelayCommand(ToggleFillMode);
        ClearSelectionCommand = new RelayCommand(() => Selected = null);
    }

    public Deck Deck { get; } = new();

    public ObservableCollection<InstrumentLibraryItemViewModel> Library { get; } = new();

    public ObservableCollection<PlacedInstrumentViewModel> PlacedInstruments { get; } = new();

    public RelayCommand DeleteSelectedCommand { get; }

    public RelayCommand ZoomInCommand { get; }

    public RelayCommand ZoomOutCommand { get; }

    public RelayCommand ZoomResetCommand { get; }

    /// <summary>在「铺满」和「完整」之间切换。</summary>
    public RelayCommand ToggleFillModeCommand { get; }

    public RelayCommand ClearSelectionCommand { get; }

    /// <summary>工具条上按钮的文字：显示的是"点了会切到哪个模式"。</summary>
    public string FillModeText => _fillViewport ? "完整" : "铺满";

    public string FillModeTip => _fillViewport
        ? "切换到完整显示：一屏看全整个台面，宽高比不同处会有留白"
        : "切换到铺满视口：短边贴边，长边溢出可滚动";

    /// <summary>
    /// 缩放倍数。1.0 表示台面正好铺满视口——这才是用户心里的「100%」。
    /// </summary>
    /// <remarks>
    /// 不用「1mm = 1px」当 100%：3000mm 的台面会变成 3000px，一屏根本放不下，
    /// 那个 100% 对用户没有意义。适应视口才是布局工具里有意义的基准。
    /// </remarks>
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

    /// <summary>像素每毫米。由「适应视口的比例 × 缩放倍数」得出。</summary>
    public double Scale => _fitScale * _zoom;

    public double DeckWidth => Deck.WidthInMillimeters * Scale;

    public double DeckHeight => Deck.DepthInMillimeters * Scale;

    public string DeckSizeText => $"{Deck.WidthInMillimeters:0} × {Deck.DepthInMillimeters:0} mm";

    /// <summary>
    /// 台面宽度（毫米）。
    /// </summary>
    /// <remarks>
    /// 这是工作站的真实物理尺寸，必须由用户按自己的台子填，默认值只是个占位。
    /// 台面在视口里剩多少空白，取决于它的宽深比与视口宽高比的差，
    /// <b>不能靠拉伸去铺满</b>——那会让毫米比例失真，台面布局就失去意义了。
    /// </remarks>
    public double DeckWidthInMillimeters
    {
        get => Deck.WidthInMillimeters;
        set
        {
            var clamped = Math.Clamp(value, 100, 20000);
            if (Math.Abs(Deck.WidthInMillimeters - clamped) < 1e-6)
            {
                return;
            }

            Deck.WidthInMillimeters = clamped;
            OnDeckSizeChanged();
        }
    }

    /// <summary>台面进深（毫米）。</summary>
    public double DeckDepthInMillimeters
    {
        get => Deck.DepthInMillimeters;
        set
        {
            var clamped = Math.Clamp(value, 100, 20000);
            if (Math.Abs(Deck.DepthInMillimeters - clamped) < 1e-6)
            {
                return;
            }

            Deck.DepthInMillimeters = clamped;
            OnDeckSizeChanged();
        }
    }

    private double _viewportWidth;
    private double _viewportHeight;

    private void OnDeckSizeChanged()
    {
        RaisePropertyChanged(nameof(DeckWidthInMillimeters));
        RaisePropertyChanged(nameof(DeckDepthInMillimeters));
        RaisePropertyChanged(nameof(DeckSizeText));

        // 台面尺寸变了，"铺满"对应的比例也得跟着变。
        RecomputeFit();
    }

    public string ZoomPercentText => $"{_zoom * 100:0}%";

    /// <summary>
    /// 视口尺寸变化时由视图调用，重算「铺满」对应的比例。
    /// </summary>
    /// <remarks>
    /// 用户还没手动缩放过时，窗口变大变小台面跟着重新铺满；
    /// 一旦手动缩放过就固定下来，不再被窗口尺寸干扰。
    /// </remarks>
    public void SetViewport(double widthInPixels, double heightInPixels)
    {
        _viewportWidth = widthInPixels;
        _viewportHeight = heightInPixels;
        RecomputeFit();
    }

    private void RecomputeFit()
    {
        var usableWidth = _viewportWidth - StagePaddingInPixels * 2;
        var usableHeight = _viewportHeight - StagePaddingInPixels * 2;

        if (usableWidth <= 0 || usableHeight <= 0
            || Deck.WidthInMillimeters <= 0 || Deck.DepthInMillimeters <= 0)
        {
            return;
        }

        // 取两个方向缩放比的**较大值**（覆盖），台面上下左右都铺满，
        // 短边正好贴边、长边溢出由 ScrollViewer 滚动。
        //
        // 注意这仍然是等比缩放：毫米比例精确，只是把看不下的部分留给滚动，
        // **不是拉伸**——拉伸会让 1200mm 的仪器画成别的形状，摆位就不可信了。
        //
        // 需要一眼看全整个台面时，用工具条上的「完整」按钮切到"适应"（取较小值）。
        var widthRatio = usableWidth / Deck.WidthInMillimeters;
        var heightRatio = usableHeight / Deck.DepthInMillimeters;
        var fit = _fillViewport
            ? Math.Max(widthRatio, heightRatio)
            : Math.Min(widthRatio, heightRatio);

        if (Math.Abs(fit - _fitScale) < 1e-6 && _followViewport)
        {
            return;
        }

        _fitScale = fit;

        if (_followViewport)
        {
            ApplyScale();
        }
        else
        {
            // 没跟随视口时缩放倍数不变，但台面像素尺寸仍要按新的基准重算。
            ApplyScale();
        }
    }

    private void ResetZoom()
    {
        _followViewport = true;
        Set(ref _zoom, 1.0);

        // 即使 zoom 本来就是 1.0，也要重算——手动缩放过之后 _followViewport 是 false，
        // 这次要把它恢复成跟随视口。
        RecomputeFit();
        ApplyScale();
    }

    private void ToggleFillMode()
    {
        _fillViewport = !_fillViewport;
        _followViewport = true;
        Set(ref _zoom, 1.0);

        RaisePropertyChanged(nameof(FillModeText));
        RaisePropertyChanged(nameof(FillModeTip));

        RecomputeFit();
        ApplyScale();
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
        }
    }

    public bool HasSelection => Selected is not null;

    public bool IsEmpty => _hasLoaded && PlacedInstruments.Count == 0;

    public async Task LoadAsync()
    {
        if (_hasLoaded)
        {
            return;
        }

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
            _hasLoaded = true;
            RaisePropertyChanged(nameof(IsEmpty));
        }
    }

    /// <summary>
    /// 把一个型号放到台面上。
    /// </summary>
    /// <remarks>
    /// 落点从台面中心开始，已被占用就沿对角线错开，避免新放的仪器完全盖住旧的。
    /// 这不是自动布局，只是让"放下去看得见"这件事成立；真正的位置由用户拖或改属性决定。
    /// </remarks>
    public void Place(InstrumentDefinition definition)
    {
        var left = (Deck.WidthInMillimeters - definition.WidthInMillimeters) / 2;
        var top = (Deck.DepthInMillimeters - definition.DepthInMillimeters) / 2;

        const double stepInMillimeters = 40;
        while (Deck.Instruments.Any(i =>
                   Math.Abs(i.LeftInMillimeters - left) < 1 && Math.Abs(i.TopInMillimeters - top) < 1))
        {
            left += stepInMillimeters;
            top += stepInMillimeters;
        }

        PlaceAt(definition, left, top);
    }

    /// <summary>
    /// 把一个型号放到指定毫米坐标（拖拽落点走这里）。
    /// </summary>
    /// <param name="centerOnPoint">
    /// true 表示传入的是希望的中心点，会自动换算成左上角——
    /// 拖拽时鼠标在仪器中间，用中心对齐才不会跳一下。
    /// </param>
    public PlacedInstrumentViewModel PlaceAt(
        InstrumentDefinition definition, double leftInMillimeters, double topInMillimeters,
        bool centerOnPoint = false)
    {
        if (centerOnPoint)
        {
            leftInMillimeters -= definition.WidthInMillimeters / 2;
            topInMillimeters -= definition.DepthInMillimeters / 2;
        }

        var (left, top) = Deck.Clamp(
            leftInMillimeters, topInMillimeters,
            definition.WidthInMillimeters, definition.DepthInMillimeters);

        var model = new PlacedInstrument(Guid.NewGuid(), definition.Id)
        {
            InstanceName = Deck.SuggestInstanceName(definition.Model),
            LeftInMillimeters = Math.Round(left),
            TopInMillimeters = Math.Round(top)
        };

        Deck.Instruments.Add(model);

        var viewModel = new PlacedInstrumentViewModel(model, definition, Scale);
        PlacedInstruments.Add(viewModel);
        Selected = viewModel;

        RaisePropertyChanged(nameof(IsEmpty));
        AppLog.Info($"放置仪器 {model.InstanceName} ({definition.Id}) @ {model.LeftInMillimeters},{model.TopInMillimeters} mm");

        return viewModel;
    }

    /// <summary>按 ID 找型号定义。拖放时从数据里拿到的是 Id。</summary>
    public InstrumentDefinition? FindDefinition(string definitionId)
        => _definitionsById.GetValueOrDefault(definitionId);

    /// <summary>
    /// 把一台仪器移到指定毫米坐标，自动约束在台面内。
    /// </summary>
    /// <remarks>
    /// 拖动和属性面板输入最终都走这里，保证约束只有一处实现。
    /// </remarks>
    public void MoveTo(PlacedInstrumentViewModel instrument, double leftInMillimeters, double topInMillimeters)
    {
        var (left, top) = Deck.Clamp(
            leftInMillimeters, topInMillimeters,
            instrument.WidthInMillimeters, instrument.DepthInMillimeters);

        instrument.LeftInMillimeters = Math.Round(left, 1);
        instrument.TopInMillimeters = Math.Round(top, 1);
    }

    /// <summary>设置旋转角，归一化到 [0, 360)。</summary>
    public static void Rotate(PlacedInstrumentViewModel instrument, double degrees)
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

    private void DeleteSelected()
    {
        if (Selected is not { } target)
        {
            return;
        }

        var model = Deck.Find(target.Id);
        if (model is not null)
        {
            Deck.Instruments.Remove(model);
        }

        PlacedInstruments.Remove(target);
        Selected = null;

        RaisePropertyChanged(nameof(IsEmpty));
    }
}
