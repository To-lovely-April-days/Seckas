namespace BioFoundry.Next.Desktop.Navigation;

/// <summary>
/// 顶层视图。顺序与设计稿主菜单栏一致。
/// </summary>
/// <remarks>
/// 这里刻意用枚举而不是 Prism 那种字符串导航。老代码有 63 处 Region/导航调用，
/// 其中导航目标是字符串——写错一个字母得到的是<b>静默空白页面且无任何异常</b>
/// （SysModule.cs 用 Register 而非 RegisterForNavigation 就是这个坑）。
/// 枚举让这类错误变成编译错误。
/// </remarks>
public enum AppView
{
    Start,
    Layout,
    Process,
    Schedule,
    Run,
    Advanced
}
