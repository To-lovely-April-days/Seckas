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

    /// <summary>最多补几轮。补不完就让它滚，反正页脚不会被切。</summary>
    private const int MaxGrows = 4;

    private int _grows;

    private void OnLayoutUpdated(object? sender, EventArgs e) => FitHeight();

    /// <summary>
    /// 按 ScrollViewer 实际藏起来的量把窗口长高。
    /// </summary>
    /// <remarks>
    /// <b>这一处我改了五刀，前四刀都在为"客户区为什么矮一截"编说法</b>
    /// （星号行在无限高里量不准 / 垫 34 像素 / 问 ScrollViewer 藏了多少 /
    /// 把 ScrollViewer 钉死再补差额），然后照那个说法改。
    /// 差额取决于窗口装饰、DPI、系统主题，推不出来也不该推。
    ///
    /// 现在结构和数值分开管：
    ///
    /// 结构上，列表占星号行，客户区少给多少由它吸收——吸收的结果是
    /// 列表滚一点，<b>页脚永远不会被切</b>。上一刀把 ScrollViewer 钉死，
    /// 亏空就只能落到页脚上，于是按钮下沿被削掉一截；
    /// 这是同一个亏空换了个地方出现，不是新问题。
    ///
    /// 数值上，<c>Extent − Viewport</c> 就是"有多少没显示出来"，
    /// 照它长高即可。多少都对，不管这个差是谁带来的。
    ///
    /// 必须在 LayoutUpdated 里读，不能在 Opened 里：那会儿布局还没跑完，
    /// 两个数都是 0，等于白算一场——第三刀就栽在这儿。
    /// </remarks>
    private void FitHeight()
    {
        if (_grows >= MaxGrows)
        {
            return;
        }

        var scroll = Require<ScrollViewer>("IssueScroll");

        // 还没量出来就等下一轮。布局会跑很多遍，不差这一次。
        if (scroll.Viewport.Height <= 0)
        {
            return;
        }

        // 正数 = 藏起来了要长高，负数 = 空出一截要收回来。
        // 只处理"藏"的话，一条内容的弹窗会停在初始高度上空一大片；
        // 只处理"空"的话就是原来那个被切的毛病。两边都要。
        var delta = scroll.Extent.Height - scroll.Viewport.Height;

        if (Math.Abs(delta) <= 0.5)
        {
            // 正好，撒手。再插手就是跟用户拉窗口打架。
            _grows = MaxGrows;
            return;
        }

        _grows++;
        Height = Math.Clamp(Height + delta, MinHeight, MaxHeight);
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
