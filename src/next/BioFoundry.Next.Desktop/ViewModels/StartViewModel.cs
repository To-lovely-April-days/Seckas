using System.Collections.ObjectModel;
using BioFoundry.Next.Core;
using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Navigation;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>Start 页。</summary>
public sealed class StartViewModel : ObservableObject
{
    private readonly IProgramLibrary _library;
    private readonly IWorkcellSession _session;
    private readonly INavigator _navigator;
    private bool _isLoading;
    private bool _hasLoaded;

    public StartViewModel(IProgramLibrary library, IWorkcellSession session, INavigator navigator)
    {
        _library = library;
        _session = session;
        _navigator = navigator;

        RefreshCommand = new AsyncRelayCommand(LoadAsync);

        QuickActions = new[]
        {
            Quick("搭建工作站", "把仪器拖到台面上，设置机械臂的可达范围。", "Layout", AppView.Layout),
            Quick("定义流程", "把耗材步骤串成调度器能跑的工作站流程。", "Process", AppView.Process),
            Quick("安排作业", "选一个开始时间，让调度器把运行排进日历。", "Schedule", AppView.Schedule),
            Quick("运行与监控", "跟着甘特图和仪器状态看这一批跑到哪了。", "Run", AppView.Run)
        };

        // 命令还没接通，先只给图标和文字占位。接通一个就传一个 ICommand 进去，
        // 未接通的会自动禁用并显示"尚未实现"，不做点了没反应的空壳。
        FileCommands = new object[]
        {
            new StartCommandViewModel("打开方法", "OpenProgram") { IsActive = true },
            new StartCommandViewModel("新建方法", "NewProgram"),
            new StartCommandViewModel("保存", "Save"),
            new StartCommandViewModel("另存为", "SaveAs"),
            new StartCommandSeparator(),
            new StartCommandViewModel("导入工作站", "ImportWorkcell"),
            new StartCommandViewModel("导出工作站", "ExportWorkcell"),
            new StartCommandViewModel("设置", "Settings"),
            new StartCommandSeparator(),
            new StartCommandViewModel("关于", "About"),
            new StartCommandViewModel("退出", "Exit")
        };

        _session.Changed += OnSessionChanged;
    }

    /// <summary>左侧命令导航。混装 <see cref="StartCommandViewModel"/> 与分隔线。</summary>
    public IReadOnlyList<object> FileCommands { get; }

    public ObservableCollection<RecentProgramViewModel> RecentPrograms { get; } = new();

    public IReadOnlyList<QuickActionViewModel> QuickActions { get; }

    public ObservableCollection<InstrumentSnapshot> Instruments { get; } = new();

    public AsyncRelayCommand RefreshCommand { get; }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (Set(ref _isLoading, value))
            {
                RaisePropertyChanged(nameof(ShowEmptyPrograms));
            }
        }
    }

    /// <summary>加载完了但一个方法都没有——首次安装或换了机器，属于正常情况。</summary>
    public bool ShowEmptyPrograms => _hasLoaded && !IsLoading && RecentPrograms.Count == 0;

    public bool HasInstruments => Instruments.Count > 0;

    // ---- 右侧状态卡。只显示真的知道的事，不知道的显示占位符 ----

    public string ModeText => _session.IsSimulation ? "仿真模式" : "实机模式";

    public bool IsSimulation => _session.IsSimulation;

    public string WorkcellText => _session.ProgramName ?? "未打开方法";

    public string UserText => _session.UserDisplayName ?? "未登录";

    public string RunStateText => _session.RunState switch
    {
        RunState.Idle => "就绪",
        RunState.Running => "运行中",
        RunState.Paused => "已暂停",
        // 这个状态必须说清楚，否则操作员会以为可以上手了。
        RunState.ShuttingDown => "正在收尾 · 仪器仍在动作",
        RunState.Error => "出错待处理",
        _ => "—"
    };

    /// <summary>
    /// 运行历史要等追溯域建起来才有。在那之前如实显示"—"。
    /// </summary>
    public string LastRunText => "—";

    public string NextJobText => "—";

    public string ProgramsDirectory => AppPaths.Programs;

    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var recents = await _library.GetRecentAsync().ConfigureAwait(true);

            RecentPrograms.Clear();
            foreach (var summary in recents)
            {
                RecentPrograms.Add(new RecentProgramViewModel(summary, _library));
            }

            RefreshInstruments();
        }
        catch (Exception ex)
        {
            AppLog.Error("加载最近方法失败", ex);
        }
        finally
        {
            _hasLoaded = true;
            IsLoading = false;
            RaisePropertyChanged(nameof(ShowEmptyPrograms));
        }
    }

    private void RefreshInstruments()
    {
        Instruments.Clear();
        foreach (var instrument in _session.Instruments)
        {
            Instruments.Add(instrument);
        }

        RaisePropertyChanged(nameof(HasInstruments));
    }

    private void OnSessionChanged(object? sender, EventArgs e)
    {
        RaisePropertyChanged(nameof(ModeText));
        RaisePropertyChanged(nameof(IsSimulation));
        RaisePropertyChanged(nameof(WorkcellText));
        RaisePropertyChanged(nameof(UserText));
        RaisePropertyChanged(nameof(RunStateText));
        RefreshInstruments();
    }

    private QuickActionViewModel Quick(string title, string description, string iconKey, AppView target)
        => new(title, description, iconKey, target, new RelayCommand(() => _navigator.NavigateTo(target)));
}
