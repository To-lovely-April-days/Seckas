using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Session;

/// <summary>
/// 当前会话的运行态真相源。
/// </summary>
/// <remarks>
/// 老版本最大的结构性缺口就是没有这个东西——60+ 条运行期消息在总线上跑，
/// 却没有任何常驻 UI 消费它们。这个接口是那个缺口的填补点：
/// 状态栏、Start 页状态卡、以及将来 Run 页的顶部信息条都从这里取数。
/// </remarks>
public interface IWorkcellSession
{
    /// <summary>当前打开的方法名。没打开时为 null。</summary>
    string? ProgramName { get; }

    /// <summary>当前打开的方法完整路径。没打开时为 null。</summary>
    string? ProgramPath { get; }

    /// <summary>是否处于仿真模式（不接真实硬件）。</summary>
    bool IsSimulation { get; }

    /// <summary>登录用户显示名。未登录时为 null。</summary>
    string? UserDisplayName { get; }

    /// <summary>引擎运行态。</summary>
    RunState RunState { get; }

    /// <summary>当前工作站的仪器快照。没打开方法时为空。</summary>
    IReadOnlyList<InstrumentSnapshot> Instruments { get; }

    /// <summary>上述任意一项变化时触发。界面只需订阅这一个事件。</summary>
    event EventHandler? Changed;
}

/// <summary>
/// 引擎运行态。
/// </summary>
/// <remarks>
/// <see cref="ShuttingDown"/> 是老代码里 <c>WorkFlowEngine.IsWaitingForAsyncCommandsToShutDown</c>
/// 对应的状态——这段时间"界面上程序看起来已停但仪器还在动"，老版本没有任何 UI 绑定它。
/// 新版本必须把它单列出来显示，否则操作员会以为可以上手了。
/// </remarks>
public enum RunState
{
    /// <summary>没打开方法，或打开了但没跑。</summary>
    Idle,

    /// <summary>正在运行。</summary>
    Running,

    /// <summary>已暂停。注意：暂停只在工作流步之间生效，机械臂手上的板会照常放完。</summary>
    Paused,

    /// <summary>已请求停止，但仍有异步指令在收尾——<b>仪器仍在动作</b>。</summary>
    ShuttingDown,

    /// <summary>出错待处理。</summary>
    Error
}
