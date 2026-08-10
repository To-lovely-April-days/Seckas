using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Services;

namespace BioFoundry.Next.Desktop.Views.Dialogs;

/// <summary>
/// 校核结果弹窗里的一条。
/// </summary>
/// <remarks>
/// 三个布尔而不是把枚举丢给转换器：图标是三条互斥的 IsVisible，
/// 而 Avalonia 里绑定失败是静默的——转换器少注册一个，图标全不显示，
/// 却没有任何报错。三个布尔属性是编译期就查得到的东西。
/// </remarks>
public sealed class CheckRow
{
    public CheckRow(DialogIssue issue)
    {
        Title = issue.Title;
        Detail = issue.Detail;

        IsError = issue.Level == DialogIssueLevel.Error;
        IsWarning = issue.Level == DialogIssueLevel.Warning;
        IsOk = issue.Level == DialogIssueLevel.Ok;
    }

    public string Title { get; }

    public string Detail { get; }

    public bool IsError { get; }

    public bool IsWarning { get; }

    public bool IsOk { get; }
}

public partial class CheckDialog : Window
{
    public CheckDialog()
    {
        InitializeComponent();

        // Esc 等同于关闭。不用 IsCancel：那样 Esc 会走按钮的 Click，
        // 和这里重复触发一次 Close。
        KeyDown += OnKeyDown;

        // 布局跑完才有得量。Opened 太早——那会儿 ScrollViewer 的
        // Extent / Viewport 还是 0，上一版就是这么白算了一场。
        LayoutUpdated += OnLayoutUpdated;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private T Require<T>(string name) where T : Control
        => this.FindControl<T>(name)
           ?? throw new InvalidOperationException($"CheckDialog 缺少名为 {name} 的 {typeof(T).Name}");

    public static async Task ShowAsync(Window owner, string title, IReadOnlyList<DialogIssue> issues)
    {
        var dialog = new CheckDialog();
        dialog.Apply(title, issues);

        await dialog.ShowDialog(owner).ConfigureAwait(true);
    }

    private void Apply(string title, IReadOnlyList<DialogIssue> issues)
    {
        Title = title;
        Require<TextBlock>("TitleText").Text = title;
        Require<ItemsControl>("IssueList").ItemsSource = issues.Select(i => new CheckRow(i)).ToList();

        var errors = issues.Count(i => i.Level == DialogIssueLevel.Error);
        var warnings = issues.Count(i => i.Level == DialogIssueLevel.Warning);

        // 页脚这一句是给"扫一眼就走"的人看的。列表里十条，
        // 真正挡住发布的可能只有一条，而那一条不该靠自己数出来。
        Require<TextBlock>("SummaryText").Text = errors > 0
            ? $"{errors} 条错误挡住发布" + (warnings > 0 ? $"，另有 {warnings} 条提示" : string.Empty)
            : warnings > 0
                ? $"{warnings} 条提示，不挡发布"
                : "没有查出问题";
    }

    private bool _settled;

    private void OnLayoutUpdated(object? sender, EventArgs e) => FitHeight();

    /// <summary>
    /// 按 ScrollViewer 实际藏起来的量把窗口调到刚好。
    /// </summary>
    /// <remarks>
    /// 结构上列表占星号行，客户区少给多少由它吸收——吸收的结果是列表滚一点，
    /// <b>页脚永远不会被切</b>。数值上 <c>Extent − Viewport</c> 就是
    /// "有多少没显示出来"，照它调高度，正数长高负数收回。
    ///
    /// <b>按"稳定"收敛，不按次数。</b>上一版给了四次预算，而 LayoutUpdated
    /// 在开窗时要触发很多回——条目还没实例化的那几次量出来的是空的，
    /// 四次预算就此烧光，等内容真出来时循环已经停了，于是又回到被切的样子。
    /// 现在只要还差得动就继续调，调不动了（碰到上下限，或者已经刚好）才收手。
    /// 设了 <see cref="_settled"/> 之后再不插手：那之后的尺寸变化是用户拉的。
    ///
    /// 每次真调整都记一条日志。这一处我改了六刀，前五刀全是在给
    /// "客户区为什么矮一截"编说法然后照说法改；再有下一刀，
    /// 应该看着数走，不是看着猜走。
    /// </remarks>
    private void FitHeight()
    {
        if (_settled)
        {
            return;
        }

        var scroll = Require<ScrollViewer>("IssueScroll");

        var viewport = scroll.Viewport.Height;
        var extent = scroll.Extent.Height;

        // 还没量出来就等下一轮。开窗时布局要跑很多遍，头几遍是空的。
        if (viewport <= 0 || extent <= 0)
        {
            return;
        }

        var next = Math.Clamp(Height + (extent - viewport), MinHeight, MaxHeight);

        if (Math.Abs(next - Height) <= 0.5)
        {
            // 已经刚好，或者顶到了上下限——再调也没有意义。
            _settled = true;
            return;
        }

        AppLog.Info(
            $"CheckDialog 调高：视口 {viewport:F0}，内容 {extent:F0}，"
            + $"客户区 {ClientSize.Height:F0}，窗高 {Height:F0} → {next:F0}");

        Height = next;
    }

    private void OnTitleBarPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnDismiss(object? sender, RoutedEventArgs e) => Close();

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape)
        {
            return;
        }

        e.Handled = true;
        Close();
    }
}
