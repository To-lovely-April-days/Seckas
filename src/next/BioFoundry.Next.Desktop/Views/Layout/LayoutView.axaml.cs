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

    // 手写 InitializeComponent 时 x:Name 不会生成字段，统一用 FindControl 取。
    private readonly Panel _deckSurface;
    private readonly Border _deckBounds;
    private readonly ItemsControl _libraryList;

    public LayoutView()
    {
        InitializeComponent();

        _deckSurface = Require<Panel>("DeckSurface");
        _deckBounds = Require<Border>("DeckBounds");
        _libraryList = Require<ItemsControl>("LibraryList");

        // ⚠ 全部用隧道路由，不能用 XAML 的 PointerPressed="..."。
        //
        // 仪器库项和台面上的仪器都是 Button，而 Avalonia 的 Button 会处理 PointerPressed
        // 并把 e.Handled 置为 true。XAML 注册的处理器默认 handledEventsToo:false，
        // 事件被按钮吃掉后根本传不到这里——拖拽和旋转会完全没反应。
        // 隧道路由从根往下传，在按钮拿到事件之前就经过这里。
        _libraryList.AddHandler(PointerPressedEvent, OnLibraryPointerPressed, RoutingStrategies.Tunnel);
        _libraryList.AddHandler(PointerMovedEvent, OnLibraryPointerMoved, RoutingStrategies.Tunnel);
        _libraryList.AddHandler(PointerReleasedEvent, OnLibraryPointerReleased, RoutingStrategies.Tunnel);

        _deckSurface.AddHandler(PointerPressedEvent, OnDeckPointerPressed, RoutingStrategies.Tunnel);
        _deckSurface.AddHandler(PointerMovedEvent, OnDeckPointerMoved, RoutingStrategies.Tunnel);
        _deckSurface.AddHandler(PointerReleasedEvent, OnDeckPointerReleased, RoutingStrategies.Tunnel);

        DragDrop.SetAllowDrop(_deckSurface, true);
        _deckSurface.AddHandler(DragDrop.DragOverEvent, OnDeckDragOver);
        _deckSurface.AddHandler(DragDrop.DropEvent, OnDeckDrop);
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private T Require<T>(string name) where T : Control
        => this.FindControl<T>(name)
           ?? throw new InvalidOperationException($"LayoutView 缺少名为 {name} 的 {typeof(T).Name}");

    private LayoutViewModel? Model => DataContext as LayoutViewModel;

    // ==================== 仪器库 → 台面 ====================

    private void OnLibraryPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _libraryDragCandidate = FindDataContext<InstrumentLibraryItemViewModel>(e.Source as Visual)?.Definition;
        _libraryPressPoint = e.GetPosition(this);

        // 不置 Handled：按钮的点击要照常工作（点一下直接放到台面中心）。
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

        // 落点取相对台面本体的位置再换算成毫米。
        // 以中心对齐：拖动时指针在仪器中间，用左上角对齐会让仪器落下时跳一下。
        var point = e.GetPosition(_deckBounds);
        model.PlaceAt(
            definition,
            model.PixelsToMillimeters(point.X),
            model.PixelsToMillimeters(point.Y),
            centerOnPoint: true);

        e.Handled = true;
    }

    // ==================== 台面内拖动与旋转 ====================

    private void OnDeckPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (Model is not { } model || !e.GetCurrentPoint(_deckBounds).Properties.IsLeftButtonPressed)
        {
            return;
        }

        var source = e.Source as Visual;

        // 先判断旋转手柄。它画在仪器之上，必须优先于仪器本身。
        if (IsWithinNamed(source, "RotateHandle")
            && FindDataContext<PlacedInstrumentViewModel>(source) is { } rotateTarget)
        {
            _rotatingInstrument = rotateTarget;
            model.Selected = rotateTarget;
            e.Pointer.Capture(_deckSurface);

            // 手柄要吃掉事件，否则底下的仪器按钮会同时进入拖动。
            e.Handled = true;
            return;
        }

        if (FindDataContext<PlacedInstrumentViewModel>(source) is not { } instrument)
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

        e.Pointer.Capture(_deckSurface);

        // 不置 Handled：仪器按钮仍可获得焦点，键盘操作不受影响。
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
            // 手柄指向哪，仪器就朝向哪。
            // 手柄画在正下方，所以指针在中心正下方时应为 0°；
            // atan2(dx, -dy)+180 等价于 atan2(-dx, dy)，符合 Avalonia 顺时针为正的约定。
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

    // ==================== 视觉树辅助 ====================

    /// <summary>从命中的元素往上找承载指定类型 DataContext 的祖先。</summary>
    private static T? FindDataContext<T>(Visual? source) where T : class
    {
        for (var current = source; current is not null; current = current.GetVisualParent())
        {
            if (current is Control { DataContext: T match })
            {
                return match;
            }
        }

        return null;
    }

    /// <summary>命中的元素是否位于某个指定名字的元素之内。</summary>
    private static bool IsWithinNamed(Visual? source, string name)
    {
        for (var current = source; current is not null; current = current.GetVisualParent())
        {
            if (current is Control control && control.Name == name)
            {
                return true;
            }
        }

        return false;
    }
}
