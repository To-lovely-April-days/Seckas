using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Navigation;
using BioFoundry.Next.Desktop.Services;
using BioFoundry.Next.Desktop.ViewModels.Layout;
using BioFoundry.Next.Desktop.ViewModels.Process;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>主窗口。承载标题栏、主菜单栏和视图切换。</summary>
public sealed class MainWindowViewModel : ObservableObject, INavigator
{
    private readonly IWorkcellSession _session;
    private AppView _current = AppView.Start;

    public MainWindowViewModel(
        IProgramLibrary library,
        WorkcellSession session,
        IProgramStore store,
        IInstrumentCatalog catalog,
        IProcessOperationCatalog operations,
        IFileDialogService fileDialog,
        Action requestExit)
    {
        _session = session;

        Start = new StartViewModel(library, session, store, this, fileDialog, requestExit);
        Layout = new LayoutViewModel(catalog, session);
        Process = new ProcessViewModel(session, operations, catalog);

        NavigateCommand = new RelayCommand(
            parameter =>
            {
                if (parameter is AppView view)
                {
                    NavigateTo(view);
                }
                else if (parameter is string name && Enum.TryParse<AppView>(name, out var parsed))
                {
                    NavigateTo(parsed);
                }
                else
                {
                    // 导航目标写错在这里就能发现，而不是得到一个静默空白页。
                    AppLog.Warn($"无法解析的导航目标: {parameter}");
                }
            });

        _session.Changed += (_, _) =>
        {
            RaisePropertyChanged(nameof(WindowTitle));
            RaisePropertyChanged(nameof(HasProgram));
            RaisePropertyChanged(nameof(HasUnsavedChanges));
            RaisePropertyChanged(nameof(LayoutMenuHint));
            RaisePropertyChanged(nameof(ProcessMenuHint));
            RaisePropertyChanged(nameof(UserDisplayName));
            RaisePropertyChanged(nameof(IsSimulation));
            RaisePropertyChanged(nameof(ModeLabel));
        };

        // 打开/新建方法后自动去布局页——那是新方法唯一能往下走的地方。
        // 留在 Start 页会让人以为什么都没发生。
        _session.ProgramChanged += (_, _) =>
        {
            if (_session.Program is not null)
            {
                NavigateTo(AppView.Layout);
            }
        };
    }

    public StartViewModel Start { get; }

    public LayoutViewModel Layout { get; }

    public ProcessViewModel Process { get; }

    public RelayCommand NavigateCommand { get; }

    // 快捷键要绑到这里。转发给 Start 页而不是复制一份实现——
    // 保存这条路径只能有一个，两份迟早会走岔。
    public AsyncRelayCommand NewProgramCommand => Start.NewProgramCommand;

    public AsyncRelayCommand OpenProgramCommand => Start.OpenProgramCommand;

    public AsyncRelayCommand SaveCommand => Start.SaveCommand;

    public AsyncRelayCommand SaveAsCommand => Start.SaveAsCommand;

    /// <summary>菜单栏按这个顺序渲染。</summary>
    public IReadOnlyList<AppView> Views { get; } = Enum.GetValues<AppView>();

    public AppView Current
    {
        get => _current;
        private set
        {
            if (Set(ref _current, value))
            {
                foreach (var name in ViewFlagNames)
                {
                    RaisePropertyChanged(name);
                }
            }
        }
    }

    public bool IsStart => Current == AppView.Start;
    public bool IsLayout => Current == AppView.Layout;
    public bool IsProcess => Current == AppView.Process;
    public bool IsSchedule => Current == AppView.Schedule;
    public bool IsRun => Current == AppView.Run;
    public bool IsAdvanced => Current == AppView.Advanced;

    /// <summary>还没实现的页面走统一的占位视图。已实现的页面加进上面的判断后，从这里去掉。</summary>
    public bool IsPlaceholderView => !IsStart && !IsLayout && !IsProcess;

    public string WindowTitle
    {
        get
        {
            var program = _session.ProgramName;
            if (string.IsNullOrEmpty(program))
            {
                return "BioFoundry Scheduler";
            }

            // 未保存标记用星号，和绝大多数编辑器一致，不用额外解释。
            var marker = _session.HasUnsavedChanges ? "*" : string.Empty;
            return $"BioFoundry Scheduler — {program}{marker}";
        }
    }

    /// <summary>有方法打开着。没打开时 Layout 之后的页面都无从谈起。</summary>
    public bool HasProgram => _session.Program is not null;

    public bool HasUnsavedChanges => _session.HasUnsavedChanges;

    /// <summary>Layout 菜单不可用时的说明。可用时返回 null，那样就不会弹提示。</summary>
    public string? LayoutMenuHint => HasProgram ? null : "先在 Start 页新建或打开一个方法";

    /// <summary>Process 菜单不可用时的说明。和 Layout 同一个道理：流程属于方法。</summary>
    public string? ProcessMenuHint => LayoutMenuHint;

    public string UserDisplayName => _session.UserDisplayName ?? "未登录";

    public bool IsSimulation => _session.IsSimulation;

    public string ModeLabel => _session.IsSimulation ? "仿真模式" : "实机模式";

    public void NavigateTo(AppView view)
    {
        Current = view;

        // 各页的数据按需加载，别在启动时把所有页都拉一遍。
        // LoadAsync 自己做了幂等，重复导航不会重复加载。
        if (view == AppView.Layout)
        {
            _ = Layout.LoadAsync();
        }
        else if (view == AppView.Process)
        {
            _ = Process.LoadAsync();
        }
    }

    /// <summary>方法未保存时问一句。窗口关闭时由 MainWindow 调。</summary>
    public Task<bool> ConfirmDiscardAsync() => Start.ConfirmDiscardAsync();

    private static readonly string[] ViewFlagNames =
    [
        nameof(Current), nameof(IsStart), nameof(IsLayout), nameof(IsProcess),
        nameof(IsSchedule), nameof(IsRun), nameof(IsAdvanced), nameof(IsPlaceholderView)
    ];
}
