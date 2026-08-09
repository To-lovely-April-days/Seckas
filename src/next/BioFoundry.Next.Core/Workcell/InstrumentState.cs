namespace BioFoundry.Next.Core.Workcell;

/// <summary>仪器在操作员眼里的状态。</summary>
/// <remarks>
/// 刻意保持粗粒度——这是给"一眼看清全局"用的，不是驱动内部状态机。
/// 老代码用 <c>System.Windows.Media.Brush</c> 直接存颜色；这里只表达语义，
/// 颜色由界面层从设计令牌里取。
/// </remarks>
public enum InstrumentState
{
    /// <summary>未连接或驱动未加载。</summary>
    Offline,

    /// <summary>已连接、空闲，可以接活。</summary>
    Ready,

    /// <summary>已连接但暂时不可用（预热、自检、被排除）。</summary>
    Idle,

    /// <summary>正在执行指令。</summary>
    Busy,

    /// <summary>报错，需要人介入。</summary>
    Error
}
