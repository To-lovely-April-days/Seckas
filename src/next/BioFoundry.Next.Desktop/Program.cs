using Avalonia;

namespace BioFoundry.Next.Desktop;

internal static class Program
{
    // Avalonia 初始化必须在任何 UI 之前完成，且不要在这里做任何耗时的事。
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    // XAML 预览器也会调用这个方法，所以它必须能在没有参数的情况下工作。
    // 不绑定内嵌字体：Tokens.axaml 的 Font.Ui 已经是一条以 sans-serif 兜底的回退链，
    // Windows 走 Segoe UI + 微软雅黑，Linux 走 Noto Sans CJK，都不需要额外打包字体。
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
