using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Programs;
using BioFoundry.Next.Core.Session;
using BioFoundry.Next.Core.Time;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Navigation;
using BioFoundry.Next.Desktop.Services;
using BioFoundry.Next.Desktop.ViewModels.Batch;
using BioFoundry.Next.Desktop.Services;
using BioFoundry.Next.Desktop.ViewModels.Layout;
using BioFoundry.Next.Desktop.ViewModels.Recipe;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>主窗口。承载标题栏、主菜单栏和视图切换。</summary>
public sealed class MainWindowViewModel : ObservableObject, INavigator
{
    private readonly IWorkcellSession _session;
    private readonly IIdentityContext _identity;
    private AppView _current = AppView.Start;

    public MainWindowViewModel(
        IProgramLibrary library,
        WorkcellSession session,
        IProgramStore store,
        IClock clock,
        IIdentityContext identity,
        IInstrumentCatalog catalog,
        IProcessOperationCatalog operations,
        IFileDialogService fileDialog,
        Action requestExit)
    {
        _session = session;
        _identity = identity;

        Start = new StartViewModel(library, session, store, clock, identity, this, fileDialog, requestExit);
        Layout = new LayoutViewModel(catalog, session, operations, new DeviceImageStore(), fileDialog);
        Recipe = new RecipeViewModel(session, operations, catalog);
        Batch = new BatchViewModel(session, catalog, operations, fileDialog, id => _ = OpenRecipeAsync(id));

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
            RaisePropertyChanged(nameof(RecipeMenuHint));
            RaisePropertyChanged(nameof(BatchMenuHint));
            RaisePropertyChanged(nameof(UserDisplayName));
            RaisePropertyChanged(nameof(RoleText));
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

    public RecipeViewModel Recipe { get; }

    public BatchViewModel Batch { get; }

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
    public bool IsRecipe => Current == AppView.Recipe;
    public bool IsBatch => Current == AppView.Batch;
    public bool IsSchedule => Current == AppView.Schedule;
    public bool IsRun => Current == AppView.Run;
    public bool IsEngineering => Current == AppView.Engineering;

    /// <summary>还没实现的页面走统一的占位视图。已实现的页面加进上面的判断后，从这里去掉。</summary>
    public bool IsPlaceholderView => !IsStart && !IsLayout && !IsRecipe && !IsBatch;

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

    /// <summary>配方菜单不可用时的说明。和台面同一个道理：配方属于方法。</summary>
    public string? RecipeMenuHint => LayoutMenuHint;

    /// <summary>批次菜单不可用时的说明。</summary>
    public string? BatchMenuHint => LayoutMenuHint;

    /// <summary>标题栏右侧显示的人。身份来自 IIdentityContext，不再由会话兼职。</summary>
    public string UserDisplayName => _identity.Current?.DisplayName ?? "未登录";

    /// <summary>当前角色。界面上要显示出来——不同角色能改的东西差别很大。</summary>
    public string RoleText => _identity.Current is { } user ? RoleName(user.Role) : "未登录";

    private static string RoleName(LabRole role) => role switch
    {
        LabRole.Operator => "操作员",
        LabRole.MethodEngineer => "方法工程师",
        LabRole.SystemEngineer => "系统工程师",
        LabRole.Supervisor => "主管",
        _ => "—"
    };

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
        else if (view == AppView.Recipe)
        {
            _ = Recipe.LoadAsync();
        }
        else if (view == AppView.Batch)
        {
            _ = Batch.LoadAsync();
        }
    }

    /// <summary>
    /// 跳到配方页并把指定的那一份选中。
    /// </summary>
    /// <remarks>
    /// <b>必须等加载完再选。</b>导航只是把 LoadAsync 甩出去，
    /// 那之后配方列表才填好——立刻去设 SelectedRecipe 的话，
    /// 加载完成时会把它重置成第一份，而用户看到的是"点了没反应，
    /// 还跳到了别人的配方上"。
    /// </remarks>
    private async Task OpenRecipeAsync(Guid recipeId)
    {
        NavigateTo(AppView.Recipe);

        await Recipe.LoadAsync().ConfigureAwait(true);

        if (Recipe.Recipes.FirstOrDefault(r => r.Model.Id == recipeId) is { } summary)
        {
            Recipe.SelectedRecipe = summary;
        }
    }

    /// <summary>方法未保存时问一句。窗口关闭时由 MainWindow 调。</summary>
    public Task<bool> ConfirmDiscardAsync() => Start.ConfirmDiscardAsync();

    private static readonly string[] ViewFlagNames =
    [
        nameof(Current), nameof(IsStart), nameof(IsLayout), nameof(IsRecipe), nameof(IsBatch),
        nameof(IsSchedule), nameof(IsRun), nameof(IsEngineering), nameof(IsPlaceholderView)
    ];
}
