using System.Collections.ObjectModel;
using BioFoundry.Next.Core;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Time;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Navigation;
using BioFoundry.Next.Desktop.Services;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>Start 页。</summary>
public sealed class StartViewModel : ObservableObject
{
    private readonly IProgramLibrary _library;
    private readonly WorkcellSession _session;
    private readonly IProgramStore _store;
    private readonly IClock _clock;
    private readonly IIdentityContext _identity;
    private readonly INavigator _navigator;
    private readonly IFileDialogService _fileDialog;
    private readonly Action _requestExit;
    private bool _isLoading;
    private bool _hasLoaded;

    public StartViewModel(
        IProgramLibrary library,
        WorkcellSession session,
        IProgramStore store,
        IClock clock,
        IIdentityContext identity,
        INavigator navigator,
        IFileDialogService fileDialog,
        Action requestExit)
    {
        _library = library;
        _session = session;
        _store = store;
        _clock = clock;
        _identity = identity;
        _navigator = navigator;
        _fileDialog = fileDialog;
        _requestExit = requestExit;

        RefreshCommand = new AsyncRelayCommand(LoadAsync);

        // 这四个既挂在左侧命令栏上，也挂在主窗口的快捷键上，所以要有名字。
        NewProgramCommand = new AsyncRelayCommand(NewProgramAsync);
        OpenProgramCommand = new AsyncRelayCommand(OpenProgramAsync);
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        SaveAsCommand = new AsyncRelayCommand(SaveAsAsync);

        QuickActions =
        [
            Quick("搭建工作站", "把设备拖到台面上，完成硬件映射。", "Layout", AppView.Layout),
            Quick("编写配方", "把 SOP 写成带变量的模板，划出留给客户的安全修改区域。", "Process", AppView.Recipe),
            Quick("建立批次", "选配方、选目标位、填值，展开成一行行确定的活。", "Schedule", AppView.Batch),
            Quick("安排作业", "选一个开始时间，让调度器把运行排进日历。", "Schedule", AppView.Schedule),
            Quick("运行与监控", "跟着甘特图和仪器状态看这一批跑到哪了。", "Run", AppView.Run)
        ];

        OpenProgramItem = new StartCommandViewModel("打开方法", "OpenProgram", OpenProgramCommand, "Ctrl+O")
        {
            IsActive = true
        };

        _saveItem = new StartCommandViewModel("保存", "Save", SaveCommand, "Ctrl+S");
        _saveAsItem = new StartCommandViewModel("另存为", "SaveAs", SaveAsCommand, "Ctrl+Shift+S");

        FileCommands =
        [
            OpenProgramItem,
            new StartCommandViewModel("新建方法", "NewProgram", NewProgramCommand, "Ctrl+N"),
            _saveItem,
            _saveAsItem,
            new StartCommandSeparator(),
            new StartCommandViewModel("导入工作站", "ImportWorkcell"),
            new StartCommandViewModel("导出工作站", "ExportWorkcell"),
            new StartCommandViewModel("设置", "Settings"),
            new StartCommandSeparator(),
            new StartCommandViewModel("关于", "About"),
            new StartCommandViewModel("退出", "Exit", new RelayCommand(() => _requestExit()))
        ];

        _session.Changed += OnSessionChanged;

        // 先按当前状态刷一次，否则启动时"保存/另存为"会是可点的（构造时默认可用），
        // 而那时根本没有打开的方法。
        OnSessionChanged(this, EventArgs.Empty);
    }

    private readonly StartCommandViewModel _saveItem;
    private readonly StartCommandViewModel _saveAsItem;

    public AsyncRelayCommand NewProgramCommand { get; }

    public AsyncRelayCommand OpenProgramCommand { get; }

    public AsyncRelayCommand SaveCommand { get; }

    public AsyncRelayCommand SaveAsCommand { get; }

    /// <summary>左侧命令导航。混装 <see cref="StartCommandViewModel"/> 与分隔线。</summary>
    public IReadOnlyList<object> FileCommands { get; }

    private StartCommandViewModel OpenProgramItem { get; }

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

    /// <summary>运行历史要等追溯域建起来才有。在那之前如实显示"—"。</summary>
    public string LastRunText => "—";

    public string NextJobText => "—";

    public string ProgramsDirectory => AppPaths.Programs;

    // ==================== 方法的新建 / 打开 / 保存 ====================

    private async Task NewProgramAsync()
    {
        if (!await ConfirmDiscardAsync().ConfigureAwait(true))
        {
            return;
        }

        var program = new WorkcellProgram();

        // 新方法也要立刻接上账本。只在读盘那条路上接的话，
        // 新建的方法从此不留痕，而且不会报错——正是审计最不能有的静默失效。
        program.AttachJournal(new ChangeJournal(_clock, _identity));

        _session.SetProgram(program, path: null);

        if (_library is FileSystemProgramLibrary library)
        {
            library.CurrentProgramPath = null;
        }

        AppLog.Info("新建方法");

        // 不在这里导航。打开/新建之后去布局页这件事统一由 MainWindowViewModel
        // 订阅 ProgramChanged 处理，否则每加一条打开方法的路径都得记着补一次导航。
        await LoadAsync().ConfigureAwait(true);
    }

    private async Task OpenProgramAsync()
    {
        if (!await ConfirmDiscardAsync().ConfigureAwait(true))
        {
            return;
        }

        var path = await _fileDialog.PickProgramAsync().ConfigureAwait(true);
        if (path is null)
        {
            return;
        }

        await OpenPathAsync(path, alreadyConfirmed: true).ConfigureAwait(true);
    }

    /// <summary>按路径打开。文件选择框和最近方法卡片都走这里。</summary>
    private async Task OpenPathAsync(string path, bool alreadyConfirmed = false)
    {
        if (!alreadyConfirmed && !await ConfirmDiscardAsync().ConfigureAwait(true))
        {
            return;
        }

        try
        {
            var program = await _store.LoadAsync(path).ConfigureAwait(true);
            _session.SetProgram(program, path);

            if (_library is FileSystemProgramLibrary library)
            {
                library.CurrentProgramPath = path;
            }

            AppLog.Info($"打开方法 {path}");
        }
        catch (ProgramFormatException ex)
        {
            // 格式不对是可预期的（比如挑了老版本的 XML 文件），说人话，不要抛技术细节。
            await _fileDialog.ShowMessageAsync("打不开这个方法", ex.Message).ConfigureAwait(true);
            AppLog.Warn($"打开方法失败: {path}", ex);
            return;
        }
        catch (Exception ex)
        {
            // 文件被删了、盘符掉了、权限没了——最近方法列表里的路径随时可能失效。
            await _fileDialog.ShowMessageAsync("打不开这个方法", $"{path}\n\n{ex.Message}").ConfigureAwait(true);
            AppLog.Error($"打开方法失败: {path}", ex);
            return;
        }

        await LoadAsync().ConfigureAwait(true);
    }

    private async Task SaveAsync()
    {
        if (_session.Program is null)
        {
            return;
        }

        // 没保存过的方法走另存为，否则不知道往哪写。
        if (string.IsNullOrEmpty(_session.ProgramPath))
        {
            await SaveAsAsync().ConfigureAwait(true);
            return;
        }

        await SaveToAsync(_session.ProgramPath).ConfigureAwait(true);
    }

    private async Task SaveAsAsync()
    {
        if (_session.Program is not { } program)
        {
            return;
        }

        var path = await _fileDialog
            .PickSaveProgramAsync(program.Name + AppPaths.ProgramExtension)
            .ConfigureAwait(true);

        if (path is null)
        {
            return;
        }

        await SaveToAsync(path).ConfigureAwait(true);
    }

    private async Task SaveToAsync(string path)
    {
        if (_session.Program is not { } program)
        {
            return;
        }

        try
        {
            await _store.SaveAsync(program, path).ConfigureAwait(true);
            _session.SetProgram(program, path);

            if (_library is FileSystemProgramLibrary library)
            {
                library.CurrentProgramPath = path;
            }

            AppLog.Info($"保存方法 {path}");
        }
        catch (Exception ex)
        {
            // 保存失败必须让人知道。老代码把保存错误静默吞掉，
            // 用户以为存上了、实际没存——这是最不能容忍的一类静默失败。
            await _fileDialog.ShowMessageAsync("保存失败", $"{path}\n\n{ex.Message}").ConfigureAwait(true);
            AppLog.Error($"保存方法失败: {path}", ex);
            return;
        }

        await LoadAsync().ConfigureAwait(true);
    }

    /// <summary>有未保存修改时先问一句。返回 false 表示用户取消了当前操作。</summary>
    public async Task<bool> ConfirmDiscardAsync()
    {
        if (!_session.HasUnsavedChanges)
        {
            return true;
        }

        return await _fileDialog.ConfirmAsync(
            "有未保存的修改",
            _session.ProgramName ?? "当前方法",
            "有未保存的修改，继续会丢失这些改动。").ConfigureAwait(true);
    }

    // ==================== 数据加载 ====================

    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var recents = await _library.GetRecentAsync().ConfigureAwait(true);

            RecentPrograms.Clear();
            foreach (var summary in recents)
            {
                var path = summary.Path;
                RecentPrograms.Add(new RecentProgramViewModel(
                    summary, _library, new AsyncRelayCommand(() => OpenPathAsync(path))));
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

        // 没打开方法时保存无意义，禁用掉而不是点了没反应。
        var hasProgram = _session.Program is not null;
        _saveItem.IsEnabledOverride = hasProgram;
        _saveAsItem.IsEnabledOverride = hasProgram;

        RefreshInstruments();
    }

    private QuickActionViewModel Quick(string title, string description, string iconKey, AppView target)
        => new(title, description, iconKey, target, new RelayCommand(() => _navigator.NavigateTo(target)));
}
