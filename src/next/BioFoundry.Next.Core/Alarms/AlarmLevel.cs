namespace BioFoundry.Next.Core.Alarms;

/// <summary>
/// 报警级别。
/// </summary>
/// <remarks>
/// <b>这五级和 <see cref="Diagnostics.IssueSeverity"/> 的两级不矛盾，因为问的不是同一件事。</b>
///
/// IssueSeverity 是编辑期给<b>人</b>看的：人只分"挡不挡我干活"，
/// 所以多于两级一定退化成两级，多出来的级别只教会人无视整个提示区。
///
/// 这里五级是运行期给<b>机器</b>看的：每一级对应一组**不同的动作**——
/// 跑不跑、停哪一条、要不要进安全态、叫不叫人。级别之间的差别不是
/// "有多严重"这种程度问题，是"接下来做什么"这种事实问题，
/// 合并任意两级都会丢掉一个真实存在的处置方式。
/// </remarks>
public enum AlarmLevel
{
    /// <summary>提示。照常跑，只落账。</summary>
    Notice,

    /// <summary>警告。照常跑，但要有人知道。</summary>
    Warning,

    /// <summary>故障。这一条工序中断并进安全态，别的工序不受影响。</summary>
    Fault,

    /// <summary>安全停车。全台面不再派新活，在跑的各自走到安全点。</summary>
    SafeStop,

    /// <summary>急停。硬件级切断，不等软件。</summary>
    EmergencyStop
}

/// <summary>
/// 一个级别到底意味着什么。
/// </summary>
/// <remarks>
/// <b>做成一张表，不做成散在各处的 switch。</b>这张表至少有四个下游：
/// 运行层决定怎么处置、校验器判断方法写得对不对、界面画那个色块、
/// 审计记录写成什么字。分开写四份的话，加一级就要改四处，
/// 而漏掉的那一处不会报错——只会在某一级上悄悄按另一级的方式处置。
/// </remarks>
/// <param name="Level">级别本身。</param>
/// <param name="DisplayName">界面和方法文件里的写法。</param>
/// <param name="KeepsRunning">出了这一级之后，当前这条工序还继续往下走吗。</param>
/// <param name="StopsWorkcell">整个台面停不停。</param>
/// <param name="ArmsSafeState">要不要执行预先备好的安全动作。</param>
/// <param name="WakesSomeone">要不要在半夜把人叫起来。</param>
/// <param name="Meaning">一句人话，给界面当悬停说明。</param>
public sealed record AlarmResponse(
    AlarmLevel Level,
    string DisplayName,
    bool KeepsRunning,
    bool StopsWorkcell,
    bool ArmsSafeState,
    bool WakesSomeone,
    string Meaning);

/// <summary>级别表。</summary>
public static class AlarmLevels
{
    private static readonly AlarmResponse[] Table =
    [
        new(AlarmLevel.Notice, "提示",
            KeepsRunning: true, StopsWorkcell: false, ArmsSafeState: false, WakesSomeone: false,
            "照常跑，只写进流水。第二天复盘时能查到"),

        new(AlarmLevel.Warning, "警告",
            KeepsRunning: true, StopsWorkcell: false, ArmsSafeState: false, WakesSomeone: true,
            "照常跑，但推一条消息出去。不催——半夜每一次催都是一次信任消耗"),

        new(AlarmLevel.Fault, "故障",
            KeepsRunning: false, StopsWorkcell: false, ArmsSafeState: true, WakesSomeone: true,
            "这一条工序停下并进安全态。台面上别的工序继续跑"),

        new(AlarmLevel.SafeStop, "安全停车",
            KeepsRunning: false, StopsWorkcell: true, ArmsSafeState: true, WakesSomeone: true,
            "不再派新活，已经开始的各自走到安全点再停。不是急停——"
            + "一个滴加到一半的反应，立刻断电比让它加完更危险"),

        new(AlarmLevel.EmergencyStop, "急停",
            KeepsRunning: false, StopsWorkcell: true, ArmsSafeState: false, WakesSomeone: true,
            "硬件级切断，不等软件。ArmsSafeState 是 false 不是疏漏——"
            + "急停的前提正是「软件已经不可信」，这时候还去执行一串软件动作是自欺")
    ];

    public static IReadOnlyList<AlarmResponse> All => Table;

    /// <summary>
    /// 方法作者可以自己写的那几级。
    /// </summary>
    /// <remarks>
    /// 安全停车和急停不在里面：它们是<b>系统</b>对局面的判断，不是某一步的声明。
    /// 让一步直接声明"我失败了就急停"，等于把整台设备的处置权交给
    /// 一个不知道台面上还有谁在跑的人。
    /// </remarks>
    public static IReadOnlyList<string> AuthorableNames { get; } =
        Table.Where(r => r.Level <= AlarmLevel.Fault).Select(r => r.DisplayName).ToList();

    public static AlarmResponse Of(AlarmLevel level)
    {
        foreach (var response in Table)
        {
            if (response.Level == level)
            {
                return response;
            }
        }

        // 表里没有这一级，说明有人加了枚举成员没加表行。
        // 往严的那边靠：处置方式不明的时候，当故障处理比当提示处理安全。
        // 不按下标取——下标对上纯属两处顺序碰巧一致，而那正是会先变的东西。
        return Table.First(r => r.Level == AlarmLevel.Fault);
    }

    public static string NameOf(AlarmLevel level) => Of(level).DisplayName;

    /// <summary>按显示名找。认不出来返回 null，调用方自己决定怎么办。</summary>
    public static AlarmLevel? Find(string? displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            return null;
        }

        var text = displayName.Trim();

        foreach (var response in Table)
        {
            if (string.Equals(response.DisplayName, text, StringComparison.Ordinal))
            {
                return response.Level;
            }
        }

        return null;
    }
}
