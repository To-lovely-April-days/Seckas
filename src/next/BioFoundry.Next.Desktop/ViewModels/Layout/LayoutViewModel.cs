using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>Layout 页——台面布局。</summary>
public sealed class LayoutViewModel : ObservableObject
{
    /// <summary>台面四周留白（像素），适应视口时要把它扣掉。</summary>
    private const double StagePaddingInPixels = 40;

    /// <summary>还不知道视口大小时的兜底缩放，第一次 SetViewport 后就会被替换。</summary>
    private const double FallbackScale = 0.3;

    public const double MinZoom = 0.25;
    public const double MaxZoom = 8.0;

    private readonly IInstrumentCatalog _catalog;
    private readonly Dictionary<string, InstrumentDefinition> _definitionsById = new(StringComparer.Ordinal);

    private double _fitScale = FallbackScale;
    private double _zoom = 1.0;
    private bool _followViewport = true;
    private PlacedInstrumentViewModel? _selected;
    private bool _hasLoaded;

    public LayoutViewModel(IInstrumentCatalog catalog)
    {
        _catalog = catalog;

        DeleteSelectedCommand = new RelayCommand(DeleteSelected, () => Selected is not null);
        ZoomInCommand = new RelayCommand(() => Zoom *= 1.25);
        ZoomOutCommand = new RelayCommand(() => Zoom /= 1.25);
        ZoomResetCommand = new RelayCommand(ResetZoom);
        ClearSelectionCommand = new RelayCommand(() => Selected = null);
    }

    public Deck Deck { get; } = new();

    public ObservableCollection<InstrumentLibraryItemViewModel> Library { get; } = new();

    public ObservableCollection<PlacedInstrumentViewModel> PlacedInstruments { get; } = new();

    public RelayCommand DeleteSelectedCommand { get; }

    public RelayCommand ZoomInCommand { get; }

    public RelayCommand ZoomOutCommand { get; }

    public RelayCommand ZoomResetCommand { get; }

    public RelayCommand ClearSelectionCommand { get; }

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
        var usableWidth = widthInPixels - StagePaddingInPixels * 2;
        var usableHeight = heightInPixels - StagePaddingInPixels * 2;

        if (usableWidth <= 0 || usableHeight <= 0
            || Deck.WidthInMillimeters <= 0 || Deck.DepthInMillimeters <= 0)
        {
            return;
        }

        var fit = Math.Min(
            usableWidth / Deck.WidthInMillimeters,
            usableHeight / Deck.DepthInMillimeters);

        if (Math.Abs(fit - _fitScale) < 1e-6)
        {
            return;
        }

        _fitScale = fit;

        if (_followViewport)
        {
            ApplyScale();
        }
    }

    private void ResetZoom()
    {
        _followViewport = true;
        if (Set(ref _zoom, 1.0))
        {
            ApplyScale();
        }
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
    }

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
