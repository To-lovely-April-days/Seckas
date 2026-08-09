using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.ViewModels.Layout;

namespace BioFoundry.Next.Desktop.Views.Layout;

public partial class LayoutView : UserControl
{
    /// <summary>拖放时携带型号 Id 用的数据格式。</summary>
    private const string InstrumentDefinitionFormat = "biofoundry/instrument-definition-id";

    /// <summary>超过这个像素距离才算拖动，否则当成点击。</summary>
    private const double DragThresholdInPixels = 3;

    // 台面内拖动仪器
    private PlacedInstrumentViewModel? _draggingInstrument;
    private Point _dragOriginInPixels;
    private double _dragOriginLeftInMillimeters;
    private double _dragOriginTopInMillimeters;
    private bool _dragExceededThreshold;

    // 从仪器库拖出
    private InstrumentDefinition? _libraryDragCandidate;
    private Point _libraryPressPoint;

    // 旋转手柄
    private PlacedInstrumentViewModel? _rotatingInstrument;

    // 这些视图用的是手写 InitializeComponent，x:Name 不会生成字段，所以用 FindControl 取。
    private readonly Panel _deckSurface;
    private readonly Border _deckBounds;

    public LayoutView()
    {
        InitializeComponent();

        _deckSurface = this.FindControl<Panel>("DeckSurface")
                       ?? throw new InvalidOperationException("LayoutView 缺少名为 DeckSurface 的元素");
        _deckBounds = this.FindControl<Border>("DeckBounds")
                      ?? throw new InvalidOperationException("LayoutView 缺少名为 DeckBounds 的元素");

        // 拖放目标是台面。用 AddHandler 而不是 XAML 附加事件语法，
        // 避免不同版本 XAML 附加事件写法的差异。
        DragDrop.SetAllowDrop(_deckSurface, true);
        _deckSurface.AddHandler(DragDrop.DragOverEvent, OnDeckDragOver);
        _deckSurface.AddHandler(DragDrop.DropEvent, OnDeckDrop);
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private LayoutViewModel? Model => DataContext as LayoutViewModel;

    // ==================== 仪器库 → 台面 ====================

    private void OnLibraryPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Control { DataContext: InstrumentLibraryItemViewModel item }
            && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _libraryDragCandidate = item.Definition;
            _libraryPressPoint = e.GetPosition(this);
        }
    }

    private async void OnLibraryPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_libraryDragCandidate is not { } definition)
        {
            return;
        }

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _libraryDragCandidate = null;
            return;
        }

        var moved = e.GetPosition(this) - _libraryPressPoint;
        if (Math.Abs(moved.X) < DragThresholdInPixels && Math.Abs(moved.Y) < DragThresholdInPixels)
        {
            return;
        }

        // 拖动一旦开始就交给 DragDrop 接管，清掉候选避免重复触发。
        _libraryDragCandidate = null;

        var data = new DataObject();
        data.Set(InstrumentDefinitionFormat, definition.Id);

        try
        {
            await DragDrop.DoDragDrop(e, data, DragDropEffects.Copy);
        }
        catch (Exception ex)
        {
            // 拖放失败不能让界面卡住——仪器库仍然可以点击放置。
            AppLog.Warn("拖放仪器失败，可以改用点击放置", ex);
        }
    }

    private void OnLibraryPointerReleased(object? sender, PointerReleasedEventArgs e)
        => _libraryDragCandidate = null;

    private void OnDeckDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = e.Data.Contains(InstrumentDefinitionFormat)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
        e.Handled = true;
    }

    private void OnDeckDrop(object? sender, DragEventArgs e)
    {
        if (Model is not { } model
            || e.Data.Get(InstrumentDefinitionFormat) is not string definitionId
            || model.FindDefinition(definitionId) is not { } definition)
        {
            return;
        }

        // 落点取相对台面本体的位置，再换算成毫米。
        // 以中心对齐：拖动时指针在仪器中间，用左上角对齐会让仪器落下时跳一下。
        var point = e.GetPosition(_deckBounds);
        model.PlaceAt(
            definition,
            model.PixelsToMillimeters(point.X),
            model.PixelsToMillimeters(point.Y),
            centerOnPoint: true);

        e.Handled = true;
    }

    // ==================== 台面内拖动 ====================

    /// <summary>
    /// 台面上按下指针。
    /// </summary>
    /// <remarks>
    /// 统一在台面层处理，靠 e.Source 往上找 DataContext 判断点中了谁——
    /// 这样不用和仪器按钮自身的点击处理抢事件，也不用把仪器换成 Border
    /// （换了就丢掉键盘焦点和无障碍支持）。
    /// </remarks>
    private void OnDeckPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (Model is not { } model || !e.GetCurrentPoint(_deckBounds).Properties.IsLeftButtonPressed)
        {
            return;
        }

        // 先看是不是按在旋转手柄上。手柄在仪器之上，要优先判断。
        if (FindDataContext<PlacedInstrumentViewModel>(e.Source as Visual, "RotateHandle") is { } rotateTarget)
        {
            _rotatingInstrument = rotateTarget;
            model.Selected = rotateTarget;
            e.Pointer.Capture(_deckBounds);
            e.Handled = true;
            return;
        }

        if (FindDataContext<PlacedInstrumentViewModel>(e.Source as Visual) is not { } instrument)
        {
            model.Selected = null;
            return;
        }

        model.Selected = instrument;

        _draggingInstrument = instrument;
        _dragOriginInPixels = e.GetPosition(_deckBounds);
        _dragOriginLeftInMillimeters = instrument.LeftInMillimeters;
        _dragOriginTopInMillimeters = instrument.TopInMillimeters;
        _dragExceededThreshold = false;

        e.Pointer.Capture(_deckBounds);
    }

    private void OnDeckPointerMoved(object? sender, PointerEventArgs e)
    {
        if (Model is not { } model)
        {
            return;
        }

        var point = e.GetPosition(_deckBounds);

        if (_rotatingInstrument is { } rotating)
        {
            // 手柄拖到哪，仪器就朝向哪：算指针相对仪器中心的角度。
            // 手柄画在正下方，所以 0° 对应指针在中心正下方，故用 atan2(x, y) 而不是 (y, x)。
            var centerX = (rotating.LeftInMillimeters + rotating.WidthInMillimeters / 2) * model.Scale;
            var centerY = (rotating.TopInMillimeters + rotating.DepthInMillimeters / 2) * model.Scale;

            var angle = Math.Atan2(point.X - centerX, centerY - point.Y) * 180 / Math.PI;
            LayoutViewModel.Rotate(rotating, angle + 180);
            return;
        }

        if (_draggingInstrument is not { } dragging)
        {
            return;
        }

        var delta = point - _dragOriginInPixels;

        if (!_dragExceededThreshold)
        {
            if (Math.Abs(delta.X) < DragThresholdInPixels && Math.Abs(delta.Y) < DragThresholdInPixels)
            {
                return;
            }

            _dragExceededThreshold = true;
        }

        model.MoveTo(
            dragging,
            _dragOriginLeftInMillimeters + model.PixelsToMillimeters(delta.X),
            _dragOriginTopInMillimeters + model.PixelsToMillimeters(delta.Y));
    }

    private void OnDeckPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_draggingInstrument is { } dragged && _dragExceededThreshold)
        {
            AppLog.Info($"移动 {dragged.InstanceName} → {dragged.LeftInMillimeters:0},{dragged.TopInMillimeters:0} mm");
        }

        _draggingInstrument = null;
        _rotatingInstrument = null;
        _dragExceededThreshold = false;
        e.Pointer.Capture(null);
    }

    /// <summary>视口尺寸变化时重算「铺满」基准。</summary>
    private void OnStageSizeChanged(object? sender, SizeChangedEventArgs e)
        => Model?.SetViewport(e.NewSize.Width, e.NewSize.Height);

    /// <summary>
    /// 从命中的元素往上找承载指定类型 DataContext 的祖先。
    /// </summary>
    /// <param name="requiredName">
    /// 传入时要求路径上存在该 Name 的元素，用来区分"点在仪器上"和"点在仪器的旋转手柄上"。
    /// </param>
    private static T? FindDataContext<T>(Visual? source, string? requiredName = null) where T : class
    {
        var nameMatched = requiredName is null;

        for (var current = source; current is not null; current = current.GetVisualParent())
        {
            if (!nameMatched && current is Control { Name: { } name } && name == requiredName)
            {
                nameMatched = true;
            }

            if (nameMatched && current is Control { DataContext: T match })
            {
                return match;
            }
        }

        return null;
    }
}
