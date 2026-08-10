using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using BioFoundry.Next.Desktop.ViewModels.Recipe;

namespace BioFoundry.Next.Desktop.Views.Recipe;

/// <summary>
/// 配方页的拖动。
/// </summary>
/// <remarks>
/// 和台面页用同一套做法：<b>指针捕获 + 自绘落点线，不用 Avalonia 的 DragDrop</b>。
/// 那套 API 把拖动交给系统，拿不到自定义视觉——而这里最需要的恰恰是视觉：
/// 一条按目标层级缩进的横线，告诉人松手之后这一步会落在哪一层。
/// 没有这条线，"放进块里"和"放在块后面"两个结果在屏幕上长得一模一样，
/// 而它们的区别是做三轮还是做一次。
/// </remarks>
public partial class RecipeView : UserControl
{
    /// <summary>按住不动不算拖动。手抖几个像素就开始拖，点选会变得很难用。</summary>
    private const double DragThresholdInPixels = 4;

    /// <summary>落在行的中间这一段（上下各留 30%）才算"放进块里"。</summary>
    private const double InsideBandFraction = 0.3;

    private readonly ItemsControl _stepList;
    private readonly Border _dropLine;

    private RecipeStepViewModel? _candidate;
    private RecipeStepViewModel? _dragging;
    private Point _pressPoint;

    private RecipeStepViewModel? _dropTarget;
    private RecipeViewModel.StepDrop _dropWhere;

    public RecipeView()
    {
        InitializeComponent();

        _stepList = Require<ItemsControl>("StepList");
        _dropLine = Require<Border>("DropLine");

        // ⚠ 隧道路由，不能用 XAML 的 PointerPressed="..."。
        // 每一行都是 Button，而 Button 会处理 PointerPressed 并把 Handled 置真；
        // 冒泡阶段注册的处理器根本收不到，拖动会完全没反应。
        // 这一条在台面页上已经踩过一次，这里直接照抄结论。
        _stepList.AddHandler(PointerPressedEvent, OnPointerPressedTunnel, RoutingStrategies.Tunnel);
        _stepList.AddHandler(PointerMovedEvent, OnPointerMovedTunnel, RoutingStrategies.Tunnel);
        _stepList.AddHandler(PointerReleasedEvent, OnPointerReleasedTunnel, RoutingStrategies.Tunnel);
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private T Require<T>(string name) where T : Control
        => this.FindControl<T>(name)
           ?? throw new InvalidOperationException($"RecipeView 缺少名为 {name} 的 {typeof(T).Name}");

    private RecipeViewModel? Model => DataContext as RecipeViewModel;

    private void OnPointerPressedTunnel(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }

        // 折叠钮上按下不算拖动起点：那一下是要折起来，不是要搬家。
        if (FindAncestor<Button>(e.Source as Visual) is { Classes: var classes } && classes.Contains("fold"))
        {
            return;
        }

        _candidate = FindDataContext<RecipeStepViewModel>(e.Source as Visual);
        _pressPoint = e.GetPosition(_stepList);

        // 不置 Handled：点一下选中这一行的行为要照常工作。
    }

    private void OnPointerMovedTunnel(object? sender, PointerEventArgs e)
    {
        var position = e.GetPosition(_stepList);

        if (_dragging is not null)
        {
            UpdateDropTarget(position);
            return;
        }

        if (_candidate is not { } candidate)
        {
            return;
        }

        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            _candidate = null;
            return;
        }

        var moved = position - _pressPoint;
        if (Math.Abs(moved.X) < DragThresholdInPixels && Math.Abs(moved.Y) < DragThresholdInPixels)
        {
            return;
        }

        _candidate = null;
        _dragging = candidate;

        // 捕获指针，否则拖出列表范围之后收不到移动和抬起。
        e.Pointer.Capture(_stepList);
        UpdateDropTarget(position);
    }

    private void OnPointerReleasedTunnel(object? sender, PointerReleasedEventArgs e)
    {
        _candidate = null;

        if (_dragging is not { } dragged)
        {
            return;
        }

        _dragging = null;
        _dropLine.IsVisible = false;
        e.Pointer.Capture(null);

        if (Model is { } model && _dropTarget is { } target)
        {
            model.DropStep(dragged, target, _dropWhere);
        }

        _dropTarget = null;

        // 拖动结束后必须吃掉这次抬起：否则按钮会当成一次普通点击，
        // 把选中项改成松手时压着的那一行，而不是刚拖过去的那一步。
        e.Handled = true;
    }

    /// <summary>
    /// 按指针位置算出落点，并把那条横线摆过去。
    /// </summary>
    /// <remarks>
    /// 行分三段：上 30% 落在这一行之前，下 30% 落在之后，
    /// 中间 40% 且目标是块时落进块里。<b>中间那一段只在块上有意义</b>——
    /// 普通行的中段按"落在它后面"处理，不然拖到一半会有一段死区，
    /// 人会以为拖不动。
    /// </remarks>
    private void UpdateDropTarget(Point position)
    {
        _dropTarget = null;
        _dropLine.IsVisible = false;

        if (Model is not { } model || _dragging is not { } dragged)
        {
            return;
        }

        foreach (var row in Rows())
        {
            var bounds = row.Bounds;

            if (row.TranslatePoint(new Point(0, 0), _stepList) is not { } origin
                || position.Y < origin.Y
                || position.Y > origin.Y + bounds.Height
                || row.DataContext is not RecipeStepViewModel candidate)
            {
                continue;
            }

            var offset = (position.Y - origin.Y) / Math.Max(bounds.Height, 1);

            var where = candidate.IsContainer
                && offset > InsideBandFraction
                && offset < 1 - InsideBandFraction
                    ? RecipeViewModel.StepDrop.Inside
                    : offset < 0.5
                        ? RecipeViewModel.StepDrop.Before
                        : RecipeViewModel.StepDrop.After;

            if (!model.CanDropStep(dragged, candidate, where))
            {
                return;
            }

            _dropTarget = candidate;
            _dropWhere = where;

            // 线的缩进跟着落点所在的层走：落进块里就比块头再缩一级。
            var depth = candidate.Depth + (where == RecipeViewModel.StepDrop.Inside ? 1 : 0);
            var y = where == RecipeViewModel.StepDrop.Before ? origin.Y : origin.Y + bounds.Height;

            _dropLine.Margin = new Thickness(11 + (depth * 14), y - 1, 12, 0);
            _dropLine.IsVisible = true;
            return;
        }

        // 拖到最后一行下面的空白处 = 放到最外层的末尾。
        //
        // 不接这一段的话，"把这一步挪到最后"就没法做：列表末尾以下没有行，
        // 一路拖到底反而什么都不会发生。
        // <b>落到最后一个顶层步骤后面，不是最后一行后面</b>——
        // 最后一行很可能是某个块里的步骤，跟着它走会把这一步塞进那个块，
        // 而人拖到空白处的意思恰恰是"拿出来放到最后"。
        var last = model.Steps.LastOrDefault(s => s.Depth == 0);

        if (last is not null
            && position.Y > 0
            && model.CanDropStep(dragged, last, RecipeViewModel.StepDrop.After))
        {
            _dropTarget = last;
            _dropWhere = RecipeViewModel.StepDrop.After;

            var bottom = Rows().LastOrDefault();
            var edge = bottom?.TranslatePoint(new Point(0, bottom.Bounds.Height), _stepList);

            _dropLine.Margin = new Thickness(11, (edge?.Y ?? position.Y) - 1, 12, 0);
            _dropLine.IsVisible = true;
        }
    }

    /// <summary>
    /// 步骤表里的每一行。
    /// </summary>
    /// <remarks>
    /// <b>按样式类找，不按视觉层数找。</b>ItemsControl 到行之间隔着
    /// ItemsPresenter 和面板，层数随模板和是否虚拟化而变——
    /// 数着层往下走，换个面板就全错位，而且错得很安静（一行都匹配不上，
    /// 拖动看起来只是"没反应"）。stepRow 这个类名是我们自己定的，稳。
    /// </remarks>
    private IEnumerable<Control> Rows()
        => _stepList.GetVisualDescendants()
            .OfType<Button>()
            .Where(b => b.Classes.Contains("stepRow"));

    private static T? FindAncestor<T>(Visual? source) where T : class
    {
        for (var current = source; current is not null; current = current.GetVisualParent())
        {
            if (current is T match)
            {
                return match;
            }
        }

        return null;
    }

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
}
