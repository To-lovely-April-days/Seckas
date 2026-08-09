namespace BioFoundry.Next.Desktop.Navigation;

/// <summary>
/// 顶层视图。顺序与原型主菜单栏一致：起始 · 台面 · 配方 · 批次 · 排程 · 运行 · 工程。
/// </summary>
/// <remarks>
/// 这里刻意用枚举而不是 Prism 那种字符串导航。老代码有 63 处 Region/导航调用，
/// 其中导航目标是字符串——写错一个字母得到的是<b>静默空白页面且无任何异常</b>
/// （SysModule.cs 用 Register 而非 RegisterForNavigation 就是这个坑）。
/// 枚举让这类错误变成编译错误。
///
/// <b>没有「流程」页，是有意的。</b>手写流程在两层模型下已经没有位置：
/// 流程是配方 × 批次展开出来的结果，唯一的编辑入口是配方和批次。
/// 留一个能手改流程的页面，等于留一条让"跑的东西"和"配方说的东西"
/// 分岔的路，而分岔之后没有任何记录能说清这批到底按什么跑的。
/// </remarks>
public enum AppView
{
    /// <summary>起始。新建 / 打开方法。</summary>
    Start,

    /// <summary>台面。摆设备。</summary>
    Layout,

    /// <summary>配方。把 SOP 写成带变量的模板。</summary>
    Recipe,

    /// <summary>批次。选配方、选目标位、填值、展开。</summary>
    Batch,

    /// <summary>排程。</summary>
    Schedule,

    /// <summary>运行。</summary>
    Run,

    /// <summary>工程。驱动、示教、诊断。</summary>
    Engineering
}
