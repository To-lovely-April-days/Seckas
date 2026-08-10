using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.VisualTree;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.ViewModels.Layout;

namespace BioFoundry.Next.Desktop.Views.Layout;

public partial class LayoutView : UserControl
{
    /// <summary>超过这个像素距离才算拖动，否则当成点击。</summary>
    private const double DragThresholdInPixels = 3;

    // 台面内拖动仪器
    private PlacedInstrumentViewModel? _draggingInstrument;
    private Point _dragOriginInPixels;
    private double _dragOriginLeftInMillimeters;
    private double _dragOriginTopInMillimeters;
    private bool _dragExceededThreshold;

    // 从仪器库拖出。
    //
    // 记的是<b>库里那一条的视图模型</b>而不是 InstrumentDefinition：
    // 拖动缩略图要用设备照片，而照片是视图模型上的（型号定义属于 Core，
    // 里面不该有位图）。只记 Definition 的话，这里就得再去问一次图片仓库，
    // 等于在拖动的热路径上重复一次已经做完的事。
    private InstrumentLibraryItemViewModel? _libraryDragCandidate;
    private InstrumentLibraryItemViewModel? _libraryDragging;
    private Point _libraryPressPoint;

    // 旋转手柄
    private PlacedInstrumentViewModel? _rotatingInstrument;

    // 手写 InitializeComponent 时 x:Name 不会生成字段，统一用 FindControl 取。
    private readonly Panel _deckSurface;
    private readonly Border _deckBounds;
    private readonly ItemsControl _libraryList;
    private readonly Border _dragGhost;
    private readonly Image _dragGhostImage;

    public LayoutView()
    {
        InitializeComponent();

        _deckSurface = Require<Panel>("DeckSurface");
        _deckBounds = Require<Border>("DeckBounds");
        _libraryList = Require<ItemsControl>("LibraryList");
        _dragGhost = Require<Border>("DragGhost");
        _dragGhostImage = Require<Image>("DragGhostImage");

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

        // 键盘同样走隧道：方向键默认会被拿去做焦点导航，
        // 冒泡阶段再处理就已经晚了——焦点已经从这台仪器跳到下一个控件上。
        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private T Require<T>(string name) where T : Control
        => this.FindControl<T>(name)
           ?? throw new InvalidOperationException($"LayoutView 缺少名为 {name} 的 {typeof(T).Name}");

    private LayoutViewModel? Model => DataContext as LayoutViewModel;

    // ==================== 仪器库 → 台面 ====================
    //
    // 不用 Avalonia 的 DragDrop：那套 API 把拖动交给系统，拿不到自定义拖动视觉。
    // 改成指针捕获 + 自绘浮层，拖动过程中就能显示仪器缩略图，
    // 而且缩略图按台面当前缩放显示真实占地大小——松手之前就知道放不放得下。

    private void OnLibraryPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        _libraryDragCandidate = FindDataContext<InstrumentLibraryItemViewModel>(e.Source as Visual);
        _libraryPressPoint = e.GetPosition(this);

        // 不置 Handled：按钮的点击要照常工作（点一下直接放到台面中心）。
    }

    private void OnLibraryPointerMoved(object? sender, PointerEventArgs e)
    {
        if (Model is not { } model)
        {
            return;
        }

        var position = e.GetPosition(this);

        // 已在拖动：让缩略图跟着走。
        if (_libraryDragging is not null)
        {
            MoveGhostTo(position);
            return;
        }

        if (_libraryDragCandidate is not { } item)
        {
            return;
        }

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _libraryDragCandidate = null;
            return;
        }

        var moved = position - _libraryPressPoint;
        if (Math.Abs(moved.X) < DragThresholdInPixels && Math.Abs(moved.Y) < DragThresholdInPixels)
        {
            return;
        }

        // 越过阈值，正式开始拖动。
        _libraryDragCandidate = null;
        _libraryDragging = item;

        ShowGhost(item, model.Scale);
        MoveGhostTo(position);

        // 捕获指针，否则移出仪器库之后就收不到移动和抬起事件了。
        e.Pointer.Capture(_libraryList);
    }

    private void OnLibraryPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _libraryDragCandidate = null;

        if (_libraryDragging is not { } item)
        {
            return;
        }

        var definition = item.Definition;
        _libraryDragging = null;
        HideGhost();
        e.Pointer.Capture(null);

        if (Model is not { } model)
        {
            return;
        }

        // 松手点不在台面上就取消，不要偷偷放到别处去。
        var pointOnDeck = e.GetPosition(_deckBounds);
        if (pointOnDeck.X < 0 || pointOnDeck.Y < 0
            || pointOnDeck.X > _deckBounds.Bounds.Width || pointOnDeck.Y > _deckBounds.Bounds.Height)
        {
            AppLog.Info($"取消放置 {definition.DisplayName}：松手点不在台面上");
            return;
        }

        // 以中心对齐：拖动时缩略图中心在指针处，落点也要用中心，否则会跳一下。
        model.PlaceAt(
            definition,
            model.PixelsToMillimeters(pointOnDeck.X),
            model.PixelsToMillimeters(pointOnDeck.Y),
            centerOnPoint: true);
    }

    // ==================== 拖动缩略图 ====================

    /// <summary>
    /// 显示跟随指针的设备图。
    /// </summary>
    /// <remarks>
    /// <b>拖着的和落好的必须长得一样</b>——同一张照片、同样的尺寸、
    /// 同样没有框。人对位置靠的正是拖动时看到的那个形状，
    /// 松手一瞬间东西变了样，前面对的位置就白对了。
    ///
    /// 用设备照片，缺图才回落到矢量图形：同一类里好几台设备共用一个
    /// 矢量形状，拖出来变成通用轮廓会让人以为拖错了东西。
    /// </remarks>
    private void ShowGhost(InstrumentLibraryItemViewModel item, double scale)
    {
        var definition = item.Definition;

        _dragGhostImage.Source = (IImage?)item.Photo ?? FindShape(definition.ShapeKey);

        // 真实占地 × 当前缩放 × PhotoScale，和台面上那一台一模一样，
        // <b>不设下限</b>。原来有个 48 × 36 的下限，理由是"太小了看不清"，
        // 但那样拖着的比落下去的大，落点就对不准了。缩得太小的时候
        // 台面上已经放着的那些也一样小——看不清是缩放的事，该去解决的是缩放。
        _dragGhost.Width = definition.WidthInMillimeters * scale * PlacedInstrumentViewModel.PhotoScale;
        _dragGhost.Height = definition.DepthInMillimeters * scale * PlacedInstrumentViewModel.PhotoScale;
        _dragGhost.IsVisible = true;
    }

    private void MoveGhostTo(Point positionInView)
    {
        Canvas.SetLeft(_dragGhost, positionInView.X - _dragGhost.Width / 2);
        Canvas.SetTop(_dragGhost, positionInView.Y - _dragGhost.Height / 2);
    }

    private void HideGhost()
    {
        _dragGhost.IsVisible = false;
        _dragGhostImage.Source = null;
    }

    /// <summary>按 ShapeKey 取仪器矢量图形。取不到返回 null，缩略图会是空框。</summary>
    private static IImage? FindShape(string shapeKey)
    {
        var key = $"Shape.{shapeKey}";

        if (Application.Current is { } app
            && app.TryGetResource(key, app.ActualThemeVariant, out var value)
            && value is IImage image)
        {
            return image;
        }

        AppLog.Warn($"仪器图形资源未找到: {key}");
        return null;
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

            // 手柄要吃掉事件，否则底下的仪器会同时进入拖动，变成又转又移。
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
            model.Rotate(rotating, angle + 180);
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

        // 按住 Alt 临时关闭吸附。摆位偶尔就是需要一个"不对齐"的位置，
        // 那时候不该逼用户去左下角把吸附整个关掉再开回来。
        var allowSnap = !e.KeyModifiers.HasFlag(KeyModifiers.Alt);

        model.MoveTo(
            dragging,
            _dragOriginLeftInMillimeters + model.PixelsToMillimeters(delta.X),
            _dragOriginTopInMillimeters + model.PixelsToMillimeters(delta.Y),
            allowSnap);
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

        // 参考线是拖动过程中的反馈，松手就该消失。
        Model?.ClearGuides();
    }

    /// <summary>视口尺寸变化时重算「铺满」基准。</summary>
    private void OnStageSizeChanged(object? sender, SizeChangedEventArgs e)
        => Model?.SetViewport(e.NewSize.Width, e.NewSize.Height);

    // ==================== 键盘 ====================

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (Model is not { } model || model.Selected is null)
        {
            return;
        }

        // 焦点在输入框里时方向键归输入框——右侧属性面板正在改坐标时，
        // 按左右移动光标不能顺带把仪器挪走。
        if (e.Source is TextBox)
        {
            return;
        }

        var step = e.KeyModifiers.HasFlag(KeyModifiers.Shift)
            ? LayoutViewModel.CoarseStepInMillimeters
            : LayoutViewModel.FineStepInMillimeters;

        switch (e.Key)
        {
            case Key.Left:
                model.NudgeSelected(-step, 0);
                break;
            case Key.Right:
                model.NudgeSelected(step, 0);
                break;
            case Key.Up:
                model.NudgeSelected(0, -step);
                break;
            case Key.Down:
                model.NudgeSelected(0, step);
                break;
            case Key.Delete:
                model.DeleteSelectedCommand.Execute(null);
                break;
            case Key.Escape:
                model.Selected = null;
                break;
            default:
                return;
        }

        // 吃掉事件，否则方向键会继续去做焦点导航、Delete 会传给别的控件。
        e.Handled = true;
    }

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
