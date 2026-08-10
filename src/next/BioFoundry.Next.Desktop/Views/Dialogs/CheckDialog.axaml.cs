using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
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

    private bool _pinned;
    private int _grows;

    private void OnLayoutUpdated(object? sender, EventArgs e) => FitHeight();

    /// <summary>
    /// 按量出来的数定高。分两步，闭环。
    /// </summary>
    /// <remarks>
    /// <b>之前三次都没修好，共同点是每次都在为"客户区为什么矮一截"编一个说法</b>
    /// （星号行量不准 / 垫 34 像素 / 问 ScrollViewer 藏了多少），然后照那个说法改。
    /// 差额几像素取决于窗口装饰、DPI、系统主题，推不出来也不该推。
    ///
    /// 这一版一个都不推：
    ///
    /// 第一步，<b>把 ScrollViewer 钉死</b>（给它一个明确的 Height）。
    /// 它原本是布局里唯一能被压缩的东西，客户区少给多少它就安静吃掉多少，
    /// 页脚照样对齐，只有最后一行被切——正因为它不吭声，前三次才找错了地方。
    /// 钉死之后没有东西能被压缩，根容器要多高就是真的要多高。
    ///
    /// 第二步，<b>比"想要"和"拿到"</b>：<c>root.DesiredSize.Height</c> 是想要的，
    /// <c>ClientSize.Height</c> 是拿到的，差多少就往 Height 上加多少。
    /// 不管这个差是装饰、边框还是别的什么带来的，加上去就对。
    /// 一轮不够就再来一轮（最多四轮），加到不差为止。
    /// </remarks>
    private void FitHeight()
    {
        var scroll = Require<ScrollViewer>("IssueScroll");

        if (!_pinned)
        {
            var content = Require<ItemsControl>("IssueList").DesiredSize.Height;

            // 还没量出来就等下一轮。布局会跑很多遍，不差这一次。
            // Opened 里做不了这件事，那会儿这些数还都是 0——上一版就栽在这儿。
            if (content <= 0)
            {
                return;
            }

            _pinned = true;

            scroll.Height = Math.Min(
                MaxListHeight, content + scroll.Padding.Top + scroll.Padding.Bottom);

            // 脱开 SizeToContent，否则下一轮又按那套算法把高度覆盖回去。
            SizeToContent = SizeToContent.Manual;

            return;
        }

        if (_grows >= 4 || Content is not Control root)
        {
            return;
        }

        var missing = root.DesiredSize.Height - ClientSize.Height;

        if (missing <= 0.5)
        {
            // 不差了就别再插手，免得跟用户拉窗口打架。
            _grows = 4;
            return;
        }

        _grows++;
        Height += missing;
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
