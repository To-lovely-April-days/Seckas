using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Capabilities;

/// <summary>台面检查里的一条问题。</summary>
/// <remarks>
/// 沿用 <see cref="IssueSeverity"/> 的两级，不自造第三级。
/// 「查过了、没问题」和「台面能做多少动词」不是问题，所以不走这个类型——
/// 它们在 <see cref="DeckCheck"/> 里以数据的形式返回，由界面自己组织成陈述句。
/// 把陈述句塞进问题列表，是提示区退化成噪音的第一步。
/// </remarks>
/// <param name="Severity">分量。</param>
/// <param name="Message">哪儿不对。</param>
/// <param name="Remedy">该怎么办。</param>
public sealed record DeckFinding(IssueSeverity Severity, string Message, string Remedy);

/// <summary>一个这个台面做不了的动词，以及差哪几项能力。</summary>
/// <remarks>
/// 只说"做不了"没用——用户下一步要知道该买什么、该接什么。
/// 差的那几项能力标识就是采购和接驱动时能直接引用的东西。
/// </remarks>
public sealed record BlockedOperation(ProcessOperation Operation, IReadOnlyList<string> MissingCapabilities);

/// <summary>台面检查的结果。</summary>
/// <param name="DeviceCount">带驱动的设备台数。</param>
/// <param name="WareCount">器皿件数。</param>
/// <param name="Capabilities">台面一共覆盖了哪些能力标识，已去重排序。</param>
/// <param name="Runnable">这个台面做得了的硬件动词。</param>
/// <param name="Blocked">做不了的，附差哪几项。</param>
/// <param name="Simulated">走仿真的那几台的实例名。</param>
/// <param name="Findings">真正算问题的那些，错误在前。</param>
public sealed record DeckCheck(
    int DeviceCount,
    int WareCount,
    IReadOnlyList<string> Capabilities,
    IReadOnlyList<ProcessOperation> Runnable,
    IReadOnlyList<BlockedOperation> Blocked,
    IReadOnlyList<string> Simulated,
    IReadOnlyList<DeckFinding> Findings);

/// <summary>
/// 这个台面接好了没有。
/// </summary>
/// <remarks>
/// <b>和 <see cref="ReadinessValidator"/> 分工不同。</b>那一个问的是
/// "这份流程能不能在这个台面上跑"，要有流程才问得出口；这一个问的是
/// "这个台面本身接好了没有"，在还没有任何配方的时候就该能回答。
///
/// 接设备的顺序在现实里就是这样：先把设备摆上、把 IP 和串口填好、
/// 确认驱动认得它们，然后才开始写方法。要是只有"配着方法才能检查"这一条路，
/// 那么装机那天没有任何东西可以告诉工程师"你还差什么"。
///
/// <b>「做不了某个动词」不是问题。</b>一个只做流动化学的台面做不了旋蒸，
/// 那是事实不是故障。所以覆盖率以数据返回，不进 <see cref="DeckCheck.Findings"/>——
/// 把它算成警告的话，任何一个台面点开检查都会看到十几条红字，
/// 而那会让真正的问题（型号不在目录里、IP 没填）淹掉。
/// </remarks>
public static class DeckReadiness
{
    /// <remarks>
    /// 用记录而不是值元组：值元组一旦进了集合，后面每一处解构都在重复
    /// 声明字段的含义，改一个字段名要靠全文搜索。
    /// </remarks>
    private sealed record Entry(PlacedInstrument Instrument, InstrumentDefinition Definition);

    /// <param name="deck">当前台面。</param>
    /// <param name="definitions">仪器目录。</param>
    /// <param name="operations">动词目录。只看其中的硬件动词。</param>
    public static DeckCheck Check(
        Deck deck,
        IReadOnlyList<InstrumentDefinition> definitions,
        IReadOnlyList<ProcessOperation> operations)
    {
        var byId = definitions.ToDictionary(d => d.Id, StringComparer.Ordinal);
        var entries = new List<Entry>();
        var unknown = new List<string>();

        foreach (var instrument in deck.Instruments)
        {
            if (byId.TryGetValue(instrument.DefinitionId, out var definition))
            {
                entries.Add(new Entry(instrument, definition));
            }
            else
            {
                unknown.Add(instrument.DefinitionId);
            }
        }

        var devices = entries.Where(e => !e.Definition.IsWare).ToList();
        var wares = entries.Count - devices.Count;

        var granted = devices
            .SelectMany(e => e.Definition.Capabilities)
            .Select(c => c.CapabilityId)
            .ToHashSet(StringComparer.Ordinal);

        var runnable = new List<ProcessOperation>();
        var blocked = new List<BlockedOperation>();

        foreach (var operation in operations.Where(o => !o.IsWorkflow))
        {
            var missing = operation.RequiredCapabilities.Where(c => !granted.Contains(c)).ToList();

            if (missing.Count == 0)
            {
                runnable.Add(operation);
            }
            else
            {
                blocked.Add(new BlockedOperation(operation, missing));
            }
        }

        return new DeckCheck(
            devices.Count,
            wares,
            granted.OrderBy(c => c, StringComparer.Ordinal).ToList(),
            runnable,
            blocked,
            devices.Where(e => e.Instrument.IsSimulated).Select(Name).ToList(),
            Findings(entries, devices, unknown).OrderByDescending(f => f.Severity).ToList());
    }

    private static IEnumerable<DeckFinding> Findings(
        List<Entry> entries, List<Entry> devices, List<string> unknown)
    {
        foreach (var id in unknown.Distinct(StringComparer.Ordinal))
        {
            yield return new DeckFinding(
                IssueSeverity.Error,
                $"台面上有设备的型号不在目录里：{id}",
                "这份方法多半来自装了别的驱动的机器。装上那个驱动，或者把这台从台面上删掉再重新摆一台");
        }

        if (entries.Count == 0)
        {
            // <b>"一台都认不出来"和"一台都没有"是两回事。</b>
            // 台面上摆着三台、但型号全都不在目录里时，上面已经逐个报过
            // "型号不在目录里"；这时再说一句"台面上一台设备都没有"，
            // 用户对着屏幕上明明画着的三台设备，只会觉得软件在胡说。
            if (unknown.Count == 0)
            {
                yield return new DeckFinding(
                    IssueSeverity.Error,
                    "台面上一台设备都没有",
                    "从左边的设备库里拖一台上来。没有设备，任何一步都派不出去");
            }

            yield break;
        }

        // 器皿没有能力是正常的（反应块、试剂架只占位置），所以只查带驱动的那些。
        // 一台带驱动却什么能力都不声明的设备，界面上表现为"它在台面上但接不了任何活"，
        // 而那看起来和"我方法写错了"一模一样。
        var mute = devices.Where(e => e.Definition.Capabilities.Count == 0).Select(Name).ToList();
        if (mute.Count > 0)
        {
            yield return new DeckFinding(
                IssueSeverity.Warning,
                $"{mute.Count} 台设备没有声明任何能力：{Join(mute)}",
                "驱动没有报出它能做什么，所以调度不会把任何一步派给它。检查驱动版本，或者先按仿真跑");
        }

        // 模板里值为空的那些键，是"必须按这一台填"的：IP、串口号、端点。
        // 有值的（波特率 9600、TLS 已启用）是型号级的常规写法，不填就按模板走。
        var incomplete = new List<string>();
        foreach (var entry in devices)
        {
            var missing = entry.Definition.ConnectionTemplate
                .Where(pair => string.IsNullOrWhiteSpace(pair.Value))
                .Select(pair => pair.Key)
                .Where(key => !entry.Instrument.Connection.TryGetValue(key, out var value)
                              || string.IsNullOrWhiteSpace(value))
                .ToList();

            if (missing.Count > 0)
            {
                incomplete.Add($"{Name(entry)}（缺 {string.Join("、", missing)}）");
            }
        }

        if (incomplete.Count > 0)
        {
            yield return new DeckFinding(
                IssueSeverity.Warning,
                $"{incomplete.Count} 台设备的连接参数还没填：{Join(incomplete)}",
                "选中设备，在右边「连接」那一栏填上。留空的话真跑起来连不上——"
                    + "这一条不挡编辑方法，但挡不住的正是半夜才发现");
        }

        // 占地尺寸没核实过的，<b>汇总报一条，不逐台报</b>。
        // 内置目录里现在一台都没核实过，逐台报就是十九条一模一样的话——
        // 而那正是让人学会跳过整个列表的做法。
        //
        // 这一条不能不报：台面布局的全部意义就在尺寸真实上，
        // "摆得下"和"机械臂够得着"都是拿这两个数算的。属性面板上
        // 单台选中时也有一条同样的提醒，两处说的是同一件事。
        var unverified = entries
            .Where(e => !e.Definition.DimensionsVerified)
            .Select(Name)
            .ToList();

        if (unverified.Count > 0)
        {
            yield return new DeckFinding(
                IssueSeverity.Warning,
                $"{unverified.Count} 台设备的占地尺寸是估算值：{Join(unverified)}",
                "内置目录里的尺寸按设备类别估的，没按厂商规格核实。"
                    + "判断摆不摆得下、机械臂够不够得着之前，先照说明书把这两个数改过来");
        }

        // 名字不承担标识职责（引用一律走 Id），所以重名不会让程序出错。
        // 但排程表、运行日志、报警短信上出现两个「反应器」，人是分不出的。
        // 只看真正填了的实例名。<see cref="Name"/> 在名字为空时会回落到型号名，
        // 而两台没起名的同型号设备并不是"重名"——那是还没起名，
        // 报成重名会把人支去改一个根本不存在的问题。
        var duplicates = entries
            .Select(entry => entry.Instrument.InstanceName)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .GroupBy(name => name, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => $"{group.Key} × {group.Count()}")
            .ToList();

        if (duplicates.Count > 0)
        {
            yield return new DeckFinding(
                IssueSeverity.Warning,
                $"有重名的设备：{Join(duplicates)}",
                "程序内部按 Id 引用，不会认错；但排程表和报警信息上是人在读，重名分不出是哪一台");
        }
    }

    private static string Name(Entry entry)
        => string.IsNullOrWhiteSpace(entry.Instrument.InstanceName)
            ? entry.Definition.DisplayName
            : entry.Instrument.InstanceName;

    /// <summary>连起来，但不无限长——十几台设备全列出来，那一行就没人读了。</summary>
    private static string Join(IReadOnlyList<string> names)
        => names.Count <= 4
            ? string.Join("、", names)
            : string.Join("、", names.Take(4)) + $" 等 {names.Count} 台";
}
