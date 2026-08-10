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

        Opened += OnOpened;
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

    /// <summary>
    /// 开窗之后把被藏起来的那部分补回去。
    /// </summary>
    /// <remarks>
    /// <b>不猜亏空有多少，问 ScrollViewer 要。</b>
    ///
    /// 这个窗体开了 ExtendClientAreaToDecorationsHint，SizeToContent 算出来的
    /// 客户区比内容要的矮一截；而布局里唯一能被压缩的正是 ScrollViewer，
    /// 它安静地吃掉差额，页脚照样对齐，只有中间被切掉半条。
    /// 差额几像素取决于装饰、DPI、字体，猜不准——我已经按"是星号行"
    /// 和"垫 34 像素"各猜错过一次。
    ///
    /// 而 <c>Extent − Viewport</c> 正是"有多少没显示出来"，这个数
    /// ScrollViewer 一直知道。照它长高，多少都对。
    ///
    /// 长到 MaxHeight 就停：那时候是内容真的多，本来就该滚。
    /// </remarks>
    private void OnOpened(object? sender, EventArgs e)
    {
        var scroll = Require<ScrollViewer>("IssueScroll");
        var hidden = scroll.Extent.Height - scroll.Viewport.Height;

        if (hidden <= 0.5)
        {
            return;
        }

        // 先脱开 SizeToContent，否则下一轮布局又把高度按那套算法覆盖回去。
        SizeToContent = SizeToContent.Manual;
        Height = Math.Min(MaxHeight, Height + hidden);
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
