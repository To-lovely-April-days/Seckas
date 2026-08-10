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

    /// <summary>列表最多这么高，再多就滚。</summary>
    private const double MaxListHeight = 420;

    /// <summary>
    /// 扩展客户区那一条被系统留走、但任何属性都报不出来的高度。
    /// </summary>
    /// <remarks>
    /// <b>这是实测值，不是估的。</b>日志里量到：窗高 240 时 ClientSize 也报 240
    /// （开了 ExtendClientAreaToDecorationsHint，两者相等），而屏幕上实际能看见的
    /// 比这少一条——正好是 ExtendClientAreaTitleBarHeightHint="-1" 让系统留的
    /// 标题栏高度。没有任何属性能读到这个差：ClientSize 报的是布局用的尺寸，
    /// 不是可见区；Extent / Viewport 报的是 ScrollViewer 自己的账，
    /// 那本账上"没有溢出"，可屏幕上切着。
    ///
    /// 所以这一项只能是常数。放在这里、给个名字、写清来历，
    /// 比藏在某个 +30 里强——换了系统主题要调的就是它。
    /// 万一调小了也不至于出事：列表在星号行里，差额会落成"列表滚一点"，
    /// 页脚不会被切，窗口还能拉大。
    /// </remarks>
    private const double ReservedChrome = 30;

    private bool _settled;

    private void OnLayoutUpdated(object? sender, EventArgs e) => FitHeight();

    /// <summary>
    /// 一次算好高度。
    /// </summary>
    /// <remarks>
    /// <b>不做反馈环了。</b>上一版按 <c>Extent − Viewport</c> 反复调，
    /// 而日志显示这两个数根本描述不了实际可见区：窗口一缩，Extent 跟着
    /// 从 134 掉到 107（说明它不是无约束的内容高度），ClientSize 又比
    /// 窗高还大（说明两者不同步）。环建在这种数上，只会一路缩到下限——
    /// 实际就是从 240 缩到了 150，而它自己的账上"已经没有溢出"。
    ///
    /// 现在只用三个靠得住的量，量到就定，定完不再动：
    ///   列表要多高   <c>IssueList.DesiredSize.Height</c>（在 ScrollViewer 里
    ///                按无限高量的，与窗口大小无关）
    ///   标题栏、页脚 各自的 <c>Bounds.Height</c>
    ///   系统留走的   <see cref="ReservedChrome"/>，实测常数
    /// </remarks>
    private void FitHeight()
    {
        if (_settled)
        {
            return;
        }

        var list = Require<ItemsControl>("IssueList");
        var scroll = Require<ScrollViewer>("IssueScroll");
        var footer = Require<Border>("Footer");
        var titleBar = Require<Border>("TitleBar");

        var content = list.DesiredSize.Height;

        // 还没量出来就等下一轮。开窗时布局要跑很多遍，头几遍条目还没实例化。
        if (content <= 0 || footer.Bounds.Height <= 0)
        {
            return;
        }

        _settled = true;

        var body = Math.Min(MaxListHeight, content + scroll.Padding.Top + scroll.Padding.Bottom);

        var height = Math.Clamp(
            titleBar.Bounds.Height + body + footer.Bounds.Height + ReservedChrome,
            MinHeight,
            MaxHeight);

        AppLog.Info(
            $"CheckDialog 定高：列表 {content:F0} + 内边距 {scroll.Padding.Top + scroll.Padding.Bottom:F0}"
            + $" + 标题栏 {titleBar.Bounds.Height:F0} + 页脚 {footer.Bounds.Height:F0}"
            + $" + 留白 {ReservedChrome:F0} → {height:F0}（原 {Height:F0}）");

        Height = height;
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
