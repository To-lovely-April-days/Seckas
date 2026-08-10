using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>左侧动词库里的一张卡。点一下插到当前选中步骤之后。</summary>
/// <remarks>
/// <b>这里列的是全部动词，不按台面上的设备过滤。</b>
/// 和流程页正好相反——流程页列的是"这台设备能做什么"，
/// 而配方是模板，要能拷到别的工作站去跑，编的时候不该被当前台面限制住。
/// 台面上有没有设备能做，是运行前检查那一关的事。
/// </remarks>
public sealed class TaskLibraryItemViewModel
{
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

    public string Tooltip
    {
        get
        {
            var lines = new List<string> { Operation.Description };

            if (Operation.RequiredCapability is { } capability)
            {
                lines.Add($"需要能力：{capability}");
            }
            else
            {
                lines.Add("不绑定硬件");
            }

            if (Operation.IsFlowOnly)
            {
                lines.Add("仅用于流动化学");
            }

            if (Operation.RequiresSafeStateOnFault)
            {
                lines.Add("失败时自动进入安全态");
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
