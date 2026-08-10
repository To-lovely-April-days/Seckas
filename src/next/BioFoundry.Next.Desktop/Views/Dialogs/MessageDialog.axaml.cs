using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

namespace BioFoundry.Next.Desktop.Views.Dialogs;

/// <summary>弹窗内容。</summary>
/// <remarks>
/// 用一个选项对象而不是一串参数：这些字段将来还会加（比如"不再提示"），
/// 加在这里不会波及每一个调用点。
/// </remarks>
public sealed class MessageDialogOptions
{
    /// <summary>标题栏上的一行字。</summary>
    public required string Title { get; init; }

    /// <summary>正文大字。通常和标题一致。</summary>
    public required string Heading { get; init; }

    /// <summary>说明里需要加重的对象名（方法名、文件路径）。没有就留 null。</summary>
    public string? Emphasis { get; init; }

    /// <summary>说明正文。</summary>
    public required string Body { get; init; }

    /// <summary>
    /// 确认按钮的文案。
    /// </summary>
    /// <remarks>
    /// 写清楚后果，不要写"继续""确定"。用户在确认框里该读到的是
    /// <b>这一下会发生什么</b>，而不是"下一步"。
    /// </remarks>
    public required string ConfirmText { get; init; }

    /// <summary>取消按钮的文案。null 表示这是一条通知，只有一个按钮。</summary>
    public string? CancelText { get; init; }

    /// <summary>确认会造成不可逆的损失（丢改动、覆盖文件）。走红色描边。</summary>
    public bool IsDestructive { get; init; }
}

public partial class MessageDialog : Window
{
    public MessageDialog()
    {
        InitializeComponent();

        // Esc 一律等同于"取消/关闭"，且必须返回安全的那个结果。
        // 不用 Button.IsCancel：那样 Esc 会走按钮的 Click，和这里的处理重复触发 Close。
        KeyDown += OnKeyDown;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private T Require<T>(string name) where T : Control
        => this.FindControl<T>(name)
           ?? throw new InvalidOperationException($"MessageDialog 缺少名为 {name} 的 {typeof(T).Name}");

    /// <summary>弹出并等待结果。true 表示用户点了确认。</summary>
    public static async Task<bool> ShowAsync(Window owner, MessageDialogOptions options)
    {
        var dialog = new MessageDialog();
        dialog.Apply(options);
        return await dialog.ShowDialog<bool>(owner).ConfigureAwait(true);
    }

    private void Apply(MessageDialogOptions options)
    {
        Title = options.Title;
        Require<TextBlock>("TitleText").Text = options.Title;
        Require<TextBlock>("HeadingText").Text = options.Heading;

        BuildBody(options);

        var confirm = Require<Button>("ConfirmButton");
        confirm.Content = options.ConfirmText;
        if (options.IsDestructive)
        {
            confirm.Classes.Add("danger");
        }

        var cancel = Require<Button>("CancelButton");
        if (options.CancelText is { } cancelText)
        {
            cancel.Content = cancelText;
        }
        else
        {
            // 通知类弹窗只有一个按钮。留一个没有文字的空按钮比隐藏更糟。
            cancel.IsVisible = false;
        }
    }

    /// <summary>把说明拼成"加重的对象名 + 其余文字"两段。</summary>
    private void BuildBody(MessageDialogOptions options)
    {
        var body = Require<TextBlock>("BodyText");

        if (string.IsNullOrEmpty(options.Emphasis))
        {
            body.Text = options.Body;
            return;
        }

        var emphasis = new Run(options.Emphasis) { FontWeight = FontWeight.Normal };

        // 取不到就保持继承色。加重靠的是字重和颜色两者，少一样也还读得出来，
        // 不值得为此抛异常把整个弹窗弄没。
        if (this.TryFindResource("Dialog.Emphasis", out var brush) && brush is IBrush solid)
        {
            emphasis.Foreground = solid;
        }

        // Inlines 非空时 Text 会被忽略，所以两条路径只能走一条。
        body.Inlines = new InlineCollection { emphasis, new Run(" " + options.Body) };
    }

    private void OnTitleBarPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private void OnMinimize(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void OnConfirm(object? sender, RoutedEventArgs e) => Close(true);

    /// <summary>取消、关闭按钮、Esc 都走这里。安全的那个结果永远是 false。</summary>
    private void OnDismiss(object? sender, RoutedEventArgs e) => Close(false);

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape)
        {
            return;
        }

        e.Handled = true;
        Close(false);
    }
}
