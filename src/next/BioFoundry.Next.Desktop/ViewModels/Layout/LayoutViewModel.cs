using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>Layout 页——台面布局。</summary>
public sealed class LayoutViewModel : ObservableObject
{
    /// <summary>像素每毫米。台面 3000mm 宽时约 900px，正好铺满常见画布。</summary>
    public const double DefaultScale = 0.3;

    public const double MinScale = 0.08;
    public const double MaxScale = 1.2;

    private readonly IInstrumentCatalog _catalog;
    private readonly Dictionary<string, InstrumentDefinition> _definitionsById = new(StringComparer.Ordinal);

    private double _scale = DefaultScale;
    private PlacedInstrumentViewModel? _selected;
    private bool _hasLoaded;

    public LayoutViewModel(IInstrumentCatalog catalog)
    {
        _catalog = catalog;

        DeleteSelectedCommand = new RelayCommand(DeleteSelected, () => Selected is not null);
        ZoomInCommand = new RelayCommand(() => Scale *= 1.25);
        ZoomOutCommand = new RelayCommand(() => Scale /= 1.25);
        ZoomResetCommand = new RelayCommand(() => Scale = DefaultScale);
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

    /// <summary>像素每毫米。改它会重算所有仪器的像素几何。</summary>
    public double Scale
    {
        get => _scale;
        set
        {
            var clamped = Math.Clamp(value, MinScale, MaxScale);
            if (!Set(ref _scale, clamped))
            {
                return;
            }

            foreach (var instrument in PlacedInstruments)
            {
                instrument.ApplyScale(clamped);
            }

            RaisePropertyChanged(nameof(DeckWidth));
            RaisePropertyChanged(nameof(DeckHeight));
            RaisePropertyChanged(nameof(ZoomPercentText));
        }
    }

    public double DeckWidth => Deck.WidthInMillimeters * Scale;

    public double DeckHeight => Deck.DepthInMillimeters * Scale;

    public string DeckSizeText => $"{Deck.WidthInMillimeters:0} × {Deck.DepthInMillimeters:0} mm";

    public string ZoomPercentText => $"{Scale / DefaultScale * 100:0}%";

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
