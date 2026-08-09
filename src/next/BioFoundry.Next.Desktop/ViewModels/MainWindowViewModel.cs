using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Navigation;
using BioFoundry.Next.Desktop.Services;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>主窗口。承载标题栏、主菜单栏和视图切换。</summary>
public sealed class MainWindowViewModel : ObservableObject, INavigator
{
    private readonly IWorkcellSession _session;
    private AppView _current = AppView.Start;

    public MainWindowViewModel(
        IProgramLibrary library,
        IWorkcellSession session,
        IInstrumentCatalog catalog,
        IFileDialogService fileDialog,
        Action requestExit)
    {
        _session = session;

        Start = new StartViewModel(library, session, this, fileDialog, requestExit);
        Layout = new LayoutViewModel(catalog);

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
            RaisePropertyChanged(nameof(UserDisplayName));
            RaisePropertyChanged(nameof(IsSimulation));
            RaisePropertyChanged(nameof(ModeLabel));
        };
    }

    public StartViewModel Start { get; }

    public Layout.LayoutViewModel Layout { get; }

    public RelayCommand NavigateCommand { get; }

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
    public bool IsPlaceholderView => !IsStart && !IsLayout;

    public string WindowTitle
    {
        get
        {
            var program = _session.ProgramName;
            return string.IsNullOrEmpty(program)
                ? "BioFoundry Scheduler"
                : $"BioFoundry Scheduler — {program}";
        }
    }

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
    }

    private static readonly string[] ViewFlagNames =
    [
        nameof(Current), nameof(IsStart), nameof(IsLayout), nameof(IsProcess),
        nameof(IsSchedule), nameof(IsRun), nameof(IsAdvanced), nameof(IsPlaceholderView)
    ];
}
