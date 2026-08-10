using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>左侧动词库里的一张卡。点一下插到当前选中步骤之后。</summary>
/// <remarks>
/// <b>这里列的是全部动词，不按台面上的设备过滤掉。</b>
/// 和流程页正好相反——流程页列的是"这台设备能做什么"，
/// 而配方是模板，要能拷到别的工作站去跑，编的时候不该被当前台面限制死。
///
/// <b>但"不过滤"不等于"不说"。</b>台面上没有设备能做这一步，是用户
/// 现在就该知道的事——等到运行前检查那一关才说，中间隔着写完整份方法、
/// 建好批次的功夫。所以做不了的照常能点、能插，只是卡片上带个记号，
/// 提示里说清楚缺哪几项能力。
/// </remarks>
public sealed class TaskLibraryItemViewModel : ObservableObject
{
    private IReadOnlyList<string> _missing = Array.Empty<string>();
    private bool _deckKnown;

    public TaskLibraryItemViewModel(ProcessOperation operation, RelayCommand addCommand)
    {
        Operation = operation;
        AddCommand = addCommand;
    }

    public ProcessOperation Operation { get; }

    public string DisplayName => Operation.DisplayName;

    /// <summary>图标资源键的中间段，界面拼成 <c>TaskIcon.{0}</c>。</summary>
    public string IconKey => TaskIcons.KeyFor(Operation);

    /// <summary>色条键，界面拼成 <c>Category.{0}</c>。类别在这里只用来上色。</summary>
    public string CategoryKey => Operation.Category.ToString();

    /// <summary>
    /// 按当前台面重新判一次。
    /// </summary>
    /// <param name="granted">
    /// 台面上所有设备声明的能力。<b>null 表示不知道</b>——还没打开方法、
    /// 或者仪器目录还没加载完。不知道和"知道且做不了"必须分开：
    /// 前者不该在卡片上留任何记号，否则一打开配方页满屏都是黄点。
    /// </param>
    public void ApplyDeck(IReadOnlySet<string>? granted)
    {
        _deckKnown = granted is not null;
        _missing = granted is null
            ? Array.Empty<string>()
            : Operation.RequiredCapabilities.Where(c => !granted.Contains(c)).ToList();

        RaisePropertyChanged(nameof(CanRunOnDeck));
        RaisePropertyChanged(nameof(DeckCannotRun));
        RaisePropertyChanged(nameof(Tooltip));
    }

    /// <summary>
    /// 当前台面做得了。
    /// </summary>
    /// <remarks>
    /// 台面未知时也算"做得了"——过滤器据此取舍，而在不知道的情况下
    /// 藏起一个动词，是拿一个我们并不掌握的事实去限制用户。
    /// </remarks>
    public bool CanRunOnDeck => _missing.Count == 0;

    /// <summary>台面<b>已知</b>、而且这一步做不了。卡片上那个记号就看它。</summary>
    public bool DeckCannotRun => _deckKnown && _missing.Count > 0;

    public string Tooltip
    {
        get
        {
            var lines = new List<string> { Operation.Description };

            // 一步往往要好几项能力，全列出来。只报第一项的话，
            // 用户换了台设备补上那一项，回来发现还是派不出去。
            lines.Add(Operation.IsWorkflow
                ? "不绑定硬件"
                : $"需要能力：{Operation.DescribeCapabilities()}");

            if (Operation.IsFlowOnly)
            {
                lines.Add("仅用于流动化学");
            }

            if (Operation.RequiresSafeStateOnFault)
            {
                lines.Add("失败时自动进入安全态");
            }

            if (DeckCannotRun)
            {
                // 中文名和标识都给：中文名让人看懂缺什么，标识是去问厂商、
                // 去翻驱动文档时能直接引用的那个词。
                lines.Add("当前台面上没有设备提供："
                          + string.Join("、", _missing.Select(
                              c => $"{CapabilityIds.DisplayName(c)}（{c}）")));
                lines.Add("照样可以加进配方——配方是模板，换个工作站就能跑");
            }

            return string.Join("\n", lines);
        }
    }

    public RelayCommand AddCommand { get; }
}

/// <summary>
/// 动词到图标的映射。
/// </summary>
/// <remarks>
/// <b>按类别取图标，个别动词单独覆盖。</b>
///
/// 类别从第三刀起就是纯显示用途，给图标分组正是它该干的活。
/// 但同一类别下确实存在长得该不一样的动词——加液是注射器、加固体是天平勺，
/// 两者都在 Dosing 类别下。那几个单独列出来。
///
/// 驱动带来的陌生动词会落到类别图标上；连类别都不认识时落到默认图标。
/// <b>宁可给一个通用图标，也不要让卡片空着</b>——空图标看起来像加载失败。
/// </remarks>
public static class TaskIcons
{
    private static readonly Dictionary<string, string> ByOperation = new(StringComparer.Ordinal)
    {
        ["dosing.add-solid"] = "DoseSolid",
        ["dosing.dropwise"] = "Dropwise",
        ["dosing.quench"] = "Quench",
        ["thermal.hold"] = "ThermalHold",
        ["storage.take"] = "Take",
        ["storage.store"] = "Store",
        ["workflow.wait-until"] = "Wait",
        ["workflow.run-procedure"] = "Macro",
        ["logic.label"] = "Label",
        ["logic.goto-if"] = "GotoIf",
        ["logic.repeat"] = "Repeat",
        ["logic.branch"] = "Branch",
        ["logic.otherwise"] = "Otherwise",
        ["logic.guard"] = "Guard",
        ["logic.safe-state"] = "SafeState",
        ["logic.alarm"] = "Alarm",
        ["logic.raise"] = "Raise",
        ["logic.hold"] = "Hold",
        ["logic.checkpoint"] = "Checkpoint",
        ["logic.end"] = "End"
    };

    public static string KeyFor(ProcessOperation operation)
        => ByOperation.TryGetValue(operation.Id, out var key) ? key : operation.Category.ToString();
}
