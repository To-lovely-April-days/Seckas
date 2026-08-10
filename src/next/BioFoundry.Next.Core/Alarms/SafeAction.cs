using BioFoundry.Next.Core.Capabilities;

namespace BioFoundry.Next.Core.Alarms;

/// <summary>报警和安全动作相关的动词 Id。</summary>
/// <remarks>
/// 和 <c>BlockOperations</c> 同一个道理：这些 Id 有多个下游，
/// 散成字符串字面量的话，改一个名字要靠全文搜索，而搜漏的那一处
/// 不会报错——只会安静地不再匹配。
/// </remarks>
public static class SafetyOperations
{
    /// <summary>用户手写的「进入安全态」。动作由他自己勾。</summary>
    public const string SafeState = "logic.safe-state";

    /// <summary>「报警」。级别取自 <see cref="AlarmLevels.AuthorableNames"/>。</summary>
    public const string Alarm = "logic.alarm";

    /// <summary>「抛出异常」：中断这条工序并进安全态。</summary>
    public const string Raise = "logic.raise";
}

/// <summary>一项安全动作要不要做、做不到算不算错。</summary>
/// <remarks>
/// <b>三态而不是 bool，是为了不把判断留给一条通用规则。</b>
///
/// 台面上没有能泄压的设备，而某一步备好的动作里有泄压——这算错吗？
/// 对带压流动体系算，对常压批式反应不算。这个判断只有<b>写动词的人</b>
/// 做得了，一条"缺能力就报错"或者"缺能力只提示"的通用规则，
/// 两个方向都会错：一律报错会逼人无视整个提示区，一律提示会让
/// 真正备不上的动作一路混到半夜。
/// </remarks>
public enum SafeActionLevel
{
    /// <summary>不做这一项。</summary>
    Off,

    /// <summary>做得到就做。台面上没有对应能力时提示一句，不拦人。</summary>
    IfAvailable,

    /// <summary>必须做得到。台面上没有对应能力就是错，方法不能这么跑。</summary>
    Required
}

/// <summary>
/// 一步失败时预先备好的安全动作。
/// </summary>
/// <remarks>
/// <b>黑灯场景下安全动作必须在危险步骤开始之前就备好。</b>
/// 故障时才去想该怎么办是不成立的——会坏的那部分正是"想"这件事本身：
/// 通讯断了、驱动挂了、程序自己进了死循环，这些恰恰是最需要处置的时刻，
/// 也恰恰是最不可能现算出一套处置方案的时刻。
///
/// 所以这些字段不是"出事之后查表决定做什么"，而是"开跑之前就检查过、
/// 确认这个台面做得到"。<see cref="RequiredCapabilities"/> 就是那次检查的依据。
///
/// 原来这件事只有 <c>RequiresSafeStateOnFault</c> 一个 bool。那个 bool
/// <b>没有任何读它的地方</b>——十一个动词上标着 true，谁也不做什么。
/// 一个没人读的安全标志比没有更糟：它让人以为这件事已经有人管了。
/// </remarks>
/// <param name="CutHeat">切断热源。</param>
/// <param name="StopDosing">停止一切加料。</param>
/// <param name="Vent">泄压。</param>
/// <param name="KeepInert">保持惰性气氛。</param>
/// <param name="CoolTo">主动降温到多少度。null 表示只切热、不主动降温。</param>
public sealed record SafeAction(
    SafeActionLevel CutHeat = SafeActionLevel.Off,
    SafeActionLevel StopDosing = SafeActionLevel.Off,
    SafeActionLevel Vent = SafeActionLevel.Off,
    SafeActionLevel KeepInert = SafeActionLevel.Off,
    string? CoolTo = null)
{
    /// <summary>
    /// 通用的一套：切热、停加料、保惰气。
    /// </summary>
    /// <remarks>
    /// 和 <c>logic.safe-state</c> 那个动词的参数缺省值一致（泄压默认否——
    /// 常压反应泄压反而会把溶剂抽走）。两处必须一致，所以只写这一份。
    ///
    /// 切热和停加料是 Required 但不需要任何能力：它们是"停"不是"做"，
    /// 见 <see cref="RequiredCapabilities"/>。保惰气是 IfAvailable——
    /// 一个本来就不在惰气下的反应，谈不上"保持"。
    /// </remarks>
    public static SafeAction Standard { get; } = new(
        CutHeat: SafeActionLevel.Required,
        StopDosing: SafeActionLevel.Required,
        KeepInert: SafeActionLevel.IfAvailable);

    /// <summary>带压体系：在通用那套之上，泄压是必须的。</summary>
    public static SafeAction Pressurised { get; } =
        Standard with { Vent = SafeActionLevel.Required };

    public bool IsEmpty
        => CutHeat == SafeActionLevel.Off
           && StopDosing == SafeActionLevel.Off
           && Vent == SafeActionLevel.Off
           && KeepInert == SafeActionLevel.Off
           && string.IsNullOrWhiteSpace(CoolTo);

    /// <summary>
    /// 这些动作要台面具备哪些能力。
    /// </summary>
    /// <remarks>
    /// <b>只有"做"需要能力，"停"不需要。</b>切热是把加热关掉，停加料是把泵停掉——
    /// 台面上要是根本没有加热或者加料的设备，那就没有东西需要关，
    /// 说它"做不到"是荒唐的。而泄压要开阀、保惰气要供气、降温要制冷，
    /// 这三样是真的要有一台设备去做，没有就是真的做不到。
    ///
    /// 把"停"也算进来的话，一个纯搅拌的台面会因为"没有加料能力所以停不了加料"
    /// 被判不能跑——这种错误一旦出现过一次，后面所有安全提示都会被跳过。
    /// </remarks>
    public IEnumerable<(string Capability, SafeActionLevel Level, string Action)> RequiredCapabilities()
    {
        if (Vent != SafeActionLevel.Off)
        {
            yield return (CapabilityIds.BackPressure, Vent, "泄压");
        }

        if (KeepInert != SafeActionLevel.Off)
        {
            yield return (CapabilityIds.AtmosphereInert, KeepInert, "保持惰气");
        }

        if (!string.IsNullOrWhiteSpace(CoolTo))
        {
            // 主动降温要的是 ramp（按速率走到设定值），不是 hold——
            // 只会保持在当前值的设备降不下来。
            yield return (CapabilityIds.ThermalRamp, SafeActionLevel.Required, $"降温至 {CoolTo}");
        }
    }

    /// <summary>写成一句话。审计流水和界面共用。</summary>
    public string Describe()
    {
        var parts = new List<string>(5);

        Append(parts, CutHeat, "切断热源");
        Append(parts, StopDosing, "停止加料");
        Append(parts, Vent, "泄压");
        Append(parts, KeepInert, "保持惰气");

        if (!string.IsNullOrWhiteSpace(CoolTo))
        {
            parts.Add($"降温至 {CoolTo}°C");
        }

        return parts.Count == 0 ? "不做任何处置" : string.Join("、", parts);
    }

    private static void Append(List<string> parts, SafeActionLevel level, string name)
    {
        if (level == SafeActionLevel.Off)
        {
            return;
        }

        // 「尽量」两个字必须写出来。备好的动作和尽力而为的动作，
        // 在事故复盘时是完全不同的两件事，而复盘时唯一能看的就是这句话。
        parts.Add(level == SafeActionLevel.Required ? name : "尽量" + name);
    }

    /// <summary>
    /// 从 <c>logic.safe-state</c> 那一步填的参数读出同一个形状。
    /// </summary>
    /// <remarks>
    /// 动词声明的那套（预先备好）和用户手写的那一步（显式执行）
    /// 落到同一个类型上。不这么做的话，"这次进的安全态包含什么"
    /// 会有两个来源、两套字段名，而运行层要同时认两套。
    ///
    /// 手写的那一步一律按 Required 读：用户明确勾了「是」，
    /// 就不该被降级成"尽量"。
    /// </remarks>
    public static SafeAction FromArguments(IReadOnlyDictionary<string, string> arguments)
    {
        return new SafeAction(
            Read("切断热源"),
            Read("停止加料"),
            Read("泄压"),
            Read("保持惰气"),
            arguments.TryGetValue("降温至", out var cool) && !string.IsNullOrWhiteSpace(cool)
                ? cool.Trim()
                : null);

        SafeActionLevel Read(string key)
            => arguments.TryGetValue(key, out var value)
               && string.Equals(value?.Trim(), "是", StringComparison.Ordinal)
                ? SafeActionLevel.Required
                : SafeActionLevel.Off;
    }
}
