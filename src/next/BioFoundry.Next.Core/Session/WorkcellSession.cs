using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Session;

/// <summary>
/// 会话的可变实现。目前只承载"打开了哪个方法、谁登录了、是不是仿真"这几件已经能知道的事。
/// </summary>
/// <remarks>
/// 运行态（RunState / Instruments）要等引擎接进来才有真实来源。
/// 在那之前它们保持 <see cref="RunState.Idle"/> 和空列表——
/// <b>界面必须如实显示"暂无数据"，不要编造。</b>
/// 老版本运行页顶部那个"当前时间"就是编的（XAML 解析时求值一次，时钟永远停在页面加载那一刻），
/// 这类假数据会让操作员不信任界面。
/// </remarks>
public sealed class WorkcellSession : IWorkcellSession
{
    private string? _programPath;
    private bool _isSimulation = true;
    private string? _userDisplayName;
    private RunState _runState = RunState.Idle;
    private IReadOnlyList<InstrumentSnapshot> _instruments = Array.Empty<InstrumentSnapshot>();

    public string? ProgramPath
    {
        get => _programPath;
        set => Set(ref _programPath, value);
    }

    public string? ProgramName =>
        string.IsNullOrEmpty(_programPath) ? null : Path.GetFileNameWithoutExtension(_programPath);

    public bool IsSimulation
    {
        get => _isSimulation;
        set => Set(ref _isSimulation, value);
    }

    public string? UserDisplayName
    {
        get => _userDisplayName;
        set => Set(ref _userDisplayName, value);
    }

    public RunState RunState
    {
        get => _runState;
        set => Set(ref _runState, value);
    }

    public IReadOnlyList<InstrumentSnapshot> Instruments
    {
        get => _instruments;
        set => Set(ref _instruments, value ?? Array.Empty<InstrumentSnapshot>());
    }

    public event EventHandler? Changed;

    private void Set<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
