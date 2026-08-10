using BioFoundry.Next.Core.Alarms;
using BioFoundry.Next.Core.Conditions;
using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Capabilities;

/// <summary>开跑前检查出的一条问题。</summary>
/// <param name="Severity">严重程度。</param>
/// <param name="Message">哪儿不对。</param>
/// <param name="Remedy">该怎么办。</param>
/// <param name="SequenceId">哪条工序。</param>
/// <param name="StepId">哪一步。界面据此让用户点一下就跳过去。</param>
public sealed record ReadinessIssue(
    IssueSeverity Severity,
    string Message,
    string Remedy,
    Guid? SequenceId = null,
    Guid? StepId = null);

/// <summary>
/// 这份流程能不能在这个台面上跑。
/// </summary>
/// <remarks>
/// <b>这是"预留-验证"取代"检测-恢复"的第一块。</b>
///
/// GBG 的做法是边跑边试探：派不出去就等，卡住了再找恢复仪器把板子挪去暂存位。
/// 那套模型建立在"被加工的对象可以随时搬走"之上。化学里不成立——
/// 反应中的容器挪不走，一个已经开始滴加的放热反应没有"暂停等资源"这个选项。
/// 所以可行性必须在<b>开跑之前</b>验证完。
///
/// 这一层只回答"有没有设备能做"。"什么时候做、会不会撞车"是排程的事（第五刀之后）。
/// 分开是因为这一层的答案与时间无关，可以在编辑器里实时给出来；
/// 而排程要跑一遍完整的搜索。
///
/// <b>配方本身不该依赖台面。</b>所以这些检查放在这里，不放进 <c>RecipeValidator</c>——
/// 一份配方要能拷到另一个工作站去跑，它不该知道任何一台具体设备的存在。
/// </remarks>
public static class ReadinessValidator
{
    /// <summary>
    /// 检查一个工作站流程。
    /// </summary>
    /// <param name="process">已经展开好的流程。步骤参数里不该再有 <c>{变量}</c>。</param>
    /// <param name="index">台面快照。</param>
    /// <param name="catalog">动词目录。</param>
    public static IReadOnlyList<ReadinessIssue> Validate(
        WorkcellProcess process, DeckCapabilityIndex index, IProcessOperationCatalog catalog)
    {
        var issues = new List<ReadinessIssue>();

        if (index.Count == 0)
        {
            issues.Add(new ReadinessIssue(
                IssueSeverity.Error,
                "台面上一台设备都没有",
                "先去台面页把设备摆上。没有设备，任何一步都派不出去"));

            return issues;
        }

        // 「做得到就做」的那些动作缺了能力，整份方法只说一次。
        // 逐步说的话，一份七步的流动方法会打出七条一模一样的黄字——
        // 而人对重复的黄字只有一种反应：学会不看这个面板。
        // 真正致命的红字就在同一个面板里。
        var bestEffortGaps = new Dictionary<string, (string Action, int Steps)>(StringComparer.Ordinal);

        foreach (var sequence in Sequences(process))
        {
            CheckSequenceTarget(sequence, index, issues);

            foreach (var step in sequence.Steps)
            {
                CheckStep(sequence, step, index, catalog, issues, bestEffortGaps);
            }
        }

        foreach (var (_, gap) in bestEffortGaps)
        {
            issues.Add(new ReadinessIssue(
                IssueSeverity.Warning,
                $"有 {gap.Steps} 步在失败时会尽量{gap.Action}，台面上没有任何设备做得到",
                "这些步骤照常能跑，只是失败处置里少这一项。"
                    + "要是这个体系确实离不开它，现在换设备还来得及"));
        }

        return issues;
    }

    /// <summary>
    /// 这条工序落在的那个位子还在不在。
    /// </summary>
    /// <remarks>
    /// 批次展开的时候位子是存在的，但台面可以在那之后改：
    /// 有人把八位反应块换成了四位的，5~8 号位就凭空消失了，
    /// 而批次文件里还写着它们。<b>这种失效不会有任何症状</b>——
    /// 直到运行时机械臂去一个不存在的位置。
    /// </remarks>
    private static void CheckSequenceTarget(
        ProcessSequence sequence, DeckCapabilityIndex index, List<ReadinessIssue> issues)
    {
        if (sequence.TargetInstrumentId is not { } instrumentId)
        {
            return;
        }

        if (index.DefinitionOf(instrumentId) is null)
        {
            issues.Add(new ReadinessIssue(
                IssueSeverity.Error,
                $"「{sequence.Name}」指定的设备已经不在台面上了",
                "把那台设备摆回台面，或者重新展开这个批次",
                sequence.Id));

            return;
        }

        if (string.IsNullOrWhiteSpace(sequence.VesselSpec)
            || string.IsNullOrWhiteSpace(sequence.TargetZoneGroupId))
        {
            return;
        }

        // 三段齐全才查得准。一台设备上有两组位（上样位 01、收集位 01）时，
        // 只拿位号去逐组碰运气会碰对——而"碰对了"和"确实是那个位子"是两回事。
        if (index.HasZone(instrumentId, sequence.TargetZoneGroupId, sequence.VesselSpec))
        {
            return;
        }

        var group = index.FindZoneGroup(instrumentId, sequence.TargetZoneGroupId);
        var name = index.NameOf(instrumentId);

        issues.Add(new ReadinessIssue(
            IssueSeverity.Error,
            group is null
                ? $"「{sequence.Name}」要用的位组 {sequence.TargetZoneGroupId} 在「{name}」上不存在"
                : $"「{sequence.Name}」要用的{group.DisplayName} {sequence.VesselSpec} 在「{name}」上不存在",
            "台面上那台设备的位子多半改过了。回批次页重新选目标位并重新展开",
            sequence.Id));
    }

    /// <summary>启动、主工序、收尾都要查。启动流程派不出去，后面全都白搭。</summary>
    private static IEnumerable<ProcessSequence> Sequences(WorkcellProcess process)
    {
        yield return process.Startup;

        foreach (var sequence in process.Sequences)
        {
            yield return sequence;
        }

        yield return process.Shutdown;
    }

    private static void CheckStep(
        ProcessSequence sequence,
        ProcessStep step,
        DeckCapabilityIndex index,
        IProcessOperationCatalog catalog,
        List<ReadinessIssue> issues,
        Dictionary<string, (string Action, int Steps)> bestEffortGaps)
    {
        var operation = catalog.Find(step.OperationId);

        if (operation is null)
        {
            issues.Add(new ReadinessIssue(
                IssueSeverity.Error,
                $"「{sequence.Name}」的「{step.DisplayName}」用的动词 {step.OperationId} 在本机找不到",
                "这份方法多半来自装了别的驱动的机器。装上对应驱动再跑",
                sequence.Id, step.Id));

            return;
        }

        // <b>判据要在这条早退之前查。</b>带条件的恰恰是「等待条件」「条件分支」
        // 「重复」这些不绑定硬件的指令——它们自己不用设备，但它们判的那个量要用。
        // 放到下面去，这条检查永远不会执行。
        CheckConditionArguments(sequence, step, operation, index, issues);

        // 安全动作同理，而且理由更硬：「失败保护」「抛出异常」这两个
        // 带安全动作的动词恰恰都不绑定硬件。放到早退下面去的话，
        // 整个方法里唯一明确写着"出事了怎么办"的两处，一次都不会被检查。
        CheckSafeState(sequence, step, operation, index, issues, bestEffortGaps);

        if (operation.RequiredCapability is null)
        {
            // 不绑定硬件的流程控制步骤，没有可派的设备，也就无所谓派不派得出去。
            return;
        }

        if (step.InstrumentId is { } fixedId)
        {
            CheckFixedAssignment(sequence, step, operation, fixedId, index, issues);

            if (index.DefinitionOf(fixedId) is { } fixedDefinition)
            {
                CheckZoneArguments(sequence, step, operation, [fixedDefinition], issues);
            }

            return;
        }

        var candidates = index.Evaluate(operation, step.Arguments);
        var usable = candidates.Where(c => c.IsUsable).ToList();

        if (usable.Count > 0)
        {
            // 还没定派给谁，所以只要有一台能做这一步的设备上有这个位号就算过。
            // 真正定下来是排程的事，那时候要再查一遍——这一层只负责
            // 把"整个台面上都找不到这个位号"这种确定的错提前挡住。
            CheckZoneArguments(
                sequence, step, operation, usable.Select(c => c.Definition).ToList(), issues);
        }

        if (usable.Count == 0)
        {
            issues.Add(new ReadinessIssue(
                IssueSeverity.Error,
                $"「{sequence.Name}」的「{step.DisplayName}」没有任何设备能做",
                DescribeWhyNone(candidates, operation),
                sequence.Id, step.Id));

            return;
        }

        // 能跑但每一台都有代价。不拦人，但要说出来——
        // 「精度不够会被取整」这种事，跑完之后看数据是看不出来的。
        if (usable.All(c => c.HasCaveats))
        {
            var first = usable[0].Mismatches.First(m => m.Severity == IssueSeverity.Warning);

            issues.Add(new ReadinessIssue(
                IssueSeverity.Warning,
                $"「{sequence.Name}」的「{step.DisplayName}」能跑，但{first.Reason}",
                first.Remedy,
                sequence.Id, step.Id));
        }
    }

    /// <summary>
    /// 这一步失败时备好的动作，这个台面做不做得到。
    /// </summary>
    /// <remarks>
    /// <b>这是"安全动作必须在危险步骤开始之前就备好"落到代码上的那一处。</b>
    ///
    /// 一个滴加步骤声明了"失败就泄压"，而台面上没有任何设备能泄压——
    /// 这件事今天不会有任何症状：编辑器不报、批次能发、排程排得开，
    /// 一直到某个凌晨三点真的失控，运行层去找泄压的设备，找不到。
    /// 那一刻没有第二个方案，因为想方案这件事本身已经来不及了。
    ///
    /// 分两档报，依据是动词自己声明的 <see cref="SafeActionLevel"/>，
    /// 不是这里定一条通用规则：带压流动体系没有泄压能力是错，
    /// 常压批式反应没有则不是——这个判断只有写动词的人做得了。
    /// </remarks>
    private static void CheckSafeState(
        ProcessSequence sequence,
        ProcessStep step,
        ProcessOperation operation,
        DeckCapabilityIndex index,
        List<ReadinessIssue> issues,
        Dictionary<string, (string Action, int Steps)> bestEffortGaps)
    {
        // 用户手写的「进入安全态」查的是他自己勾的那几项，不是动词的声明。
        // <b>手写的那份更该查</b>：动词声明是我们写的、审过的，
        // 用户勾的没有任何人看过，而它同样会在半夜被执行。
        var authored = string.Equals(
            operation.Id, SafetyOperations.SafeState, StringComparison.Ordinal);

        var plan = authored ? SafeAction.FromArguments(step.Arguments) : operation.SafeStateOnFault;

        if (plan is null || plan.IsEmpty)
        {
            return;
        }

        foreach (var (capability, level, action) in plan.RequiredCapabilities())
        {
            if (index.Supports(capability))
            {
                continue;
            }

            // 「做得到就做」的缺口攒起来，整份方法末尾合成一条。
            if (level != SafeActionLevel.Required)
            {
                var seen = bestEffortGaps.TryGetValue(capability, out var gap) ? gap.Steps : 0;
                bestEffortGaps[capability] = (action, seen + 1);

                continue;
            }

            // 「必须做到」的缺口一步一条，而且要指得到那一步：
            // 这是要改的地方，不是要知道的事。
            issues.Add(new ReadinessIssue(
                IssueSeverity.Error,
                authored
                    ? $"「{sequence.Name}」的「{step.DisplayName}」要求{action}，"
                        + "台面上没有任何设备做得到"
                    : $"「{sequence.Name}」的「{step.DisplayName}」失败时必须{action}，"
                        + "台面上没有任何设备做得到",
                authored
                    ? $"换一台能{action}的设备，或者把这一步里这一项去掉"
                    : $"换一台能{action}的设备。这一步的失败处置少了这一项就不成立——"
                        + "真出事的时候没有第二个方案，而那时候多半也没有人在",
                sequence.Id, step.Id));
        }
    }

    private static void CheckFixedAssignment(
        ProcessSequence sequence,
        ProcessStep step,
        ProcessOperation operation,
        Guid instrumentId,
        DeckCapabilityIndex index,
        List<ReadinessIssue> issues)
    {
        if (index.DefinitionOf(instrumentId) is not { } definition)
        {
            issues.Add(new ReadinessIssue(
                IssueSeverity.Error,
                $"「{sequence.Name}」的「{step.DisplayName}」指定了一台台面上没有的设备",
                "把那台设备摆回台面，或者取消这一步的固定指派，让调度器自己挑",
                sequence.Id, step.Id));

            return;
        }

        var mismatches = CapabilityMatcher.Evaluate(operation, step.Arguments, definition);
        var name = index.NameOf(instrumentId) ?? definition.DisplayName;

        foreach (var mismatch in mismatches)
        {
            issues.Add(new ReadinessIssue(
                mismatch.Severity,
                $"「{sequence.Name}」的「{step.DisplayName}」指派给了「{name}」，但{mismatch.Reason}",
                mismatch.Severity == IssueSeverity.Error
                    ? mismatch.Remedy + "。也可以取消固定指派，让调度器自己挑一台"
                    : mismatch.Remedy,
                sequence.Id, step.Id));
        }
    }

    private static readonly IQuantityCatalog Quantities = new BuiltInQuantityCatalog();

    /// <summary>
    /// 判据里用到的量，台面上得有设备报得出来。
    /// </summary>
    /// <remarks>
    /// <b>这一条是把条件从自由文本换成结构化之后才做得到的。</b>
    /// 「等到内温 ≤ 25」在一个没有温控的台面上是永远等不到的——
    /// 而黑灯运行里"永远等不到"的表现，就是那台设备被占到第二天早上。
    /// 条件当文本存的时候，软件根本不知道这句话里提到了温度。
    ///
    /// 累计量（已用时长、已重复轮数）不需要任何设备，跳过。
    /// 分析量额外提醒一句：光台面上有分析仪不够，判它之前还得真跑过一步分析。
    /// </remarks>
    private static void CheckConditionArguments(
        ProcessSequence sequence,
        ProcessStep step,
        ProcessOperation operation,
        DeckCapabilityIndex index,
        List<ReadinessIssue> issues)
    {
        foreach (var parameter in operation.Parameters.Where(p => p.Kind == ValueKind.Condition))
        {
            if (!step.Arguments.TryGetValue(parameter.Key, out var text)
                || string.IsNullOrWhiteSpace(text)
                || !ConditionText.TryParse(text, out var condition))
            {
                continue;
            }

            foreach (var term in condition.Terms)
            {
                if (Quantities.FindByName(term.QuantityName) is not { } quantity
                    || quantity.RequiredCapability is not { } capability
                    || index.Supports(capability))
                {
                    continue;
                }

                issues.Add(new ReadinessIssue(
                    IssueSeverity.Error,
                    $"「{sequence.Name}」的「{step.DisplayName}」要判「{quantity.DisplayName}」，"
                        + "但台面上没有设备报得出这个量",
                    quantity.Source == QuantitySource.Analysis
                        ? $"这个量靠分析得到（能力 {capability}）。台面上加一台，"
                            + "并且在判它之前先跑一步分析"
                        : $"台面上加一台带「{capability}」能力的设备，或者换一个判据。"
                            + "在这个台面上，这条判据永远等不到",
                    sequence.Id, step.Id));
            }
        }
    }

    /// <summary>
    /// 位号类的参数，值必须是某台候选设备上真实存在的位号。
    /// </summary>
    /// <remarks>
    /// 「把样品放到 A-99 位」这种错，在第四刀之前是发现不了的——
    /// 位号是自由文本，写什么都通过，直到机械臂去一个不存在的坐标。
    ///
    /// 只查<b>非空</b>的位号参数。留空表示"由调度器自己挑一个空位"，
    /// 那是合法的用法，不是漏填。
    /// </remarks>
    private static void CheckZoneArguments(
        ProcessSequence sequence,
        ProcessStep step,
        ProcessOperation operation,
        IReadOnlyList<InstrumentDefinition> devices,
        List<ReadinessIssue> issues)
    {
        foreach (var parameter in operation.Parameters.Where(p => p.Kind == ValueKind.Zone))
        {
            if (!step.Arguments.TryGetValue(parameter.Key, out var address)
                || string.IsNullOrWhiteSpace(address))
            {
                continue;
            }

            var declared = devices.Where(d => d.ZoneGroups.Count > 0).ToList();
            if (declared.Count == 0)
            {
                // 候选设备一个位组都没声明。这不是"位号写错了"，
                // 是驱动还没把位子报上来——两件事的处置办法不同，要分开说。
                issues.Add(new ReadinessIssue(
                    IssueSeverity.Warning,
                    $"「{sequence.Name}」的「{step.DisplayName}」指定了{parameter.DisplayName} {address}，"
                    + "但能做这一步的设备都没有声明任何位子",
                    "驱动还没报出这台设备的位号。位号校验暂时做不了，先人工确认",
                    sequence.Id, step.Id));

                continue;
            }

            if (declared.Any(d => d.ZoneGroups.Any(g => g.Contains(address))))
            {
                continue;
            }

            issues.Add(new ReadinessIssue(
                IssueSeverity.Error,
                $"「{sequence.Name}」的「{step.DisplayName}」要用的{parameter.DisplayName} {address} 不存在",
                $"能做这一步的设备上有这些位：{DescribeZones(declared)}",
                sequence.Id, step.Id));
        }
    }

    /// <summary>把可用的位号列出来。列全了没人看，所以只列前几个再说共有多少。</summary>
    private static string DescribeZones(IReadOnlyList<InstrumentDefinition> devices)
    {
        var all = devices.SelectMany(d => d.ZoneGroups).SelectMany(g => g.Zones)
            .Select(z => z.Address).Distinct(StringComparer.Ordinal).ToList();

        var head = string.Join("、", all.Take(8));
        return all.Count > 8 ? $"{head} 等 {all.Count} 个" : head;
    }

    /// <summary>
    /// 一台都不行的时候，说清楚是"没有这类设备"还是"有但够不着"。
    /// </summary>
    /// <remarks>
    /// 这两件事的处置办法完全不同：前者要去买设备或者改工艺，
    /// 后者只要把参数调回范围内。分不清的话，用户只能打电话问我们。
    /// </remarks>
    private static string DescribeWhyNone(
        IReadOnlyList<InstrumentCandidate> candidates, ProcessOperation operation)
    {
        // 有设备声明了这项能力，只是限值或单位不对——把最具体的那条原因原样说出来。
        var specific = candidates
            .SelectMany(c => c.Mismatches)
            .FirstOrDefault(m => m.Severity == IssueSeverity.Error
                                 && m.Kind != MismatchKind.MissingCapability);

        if (specific is not null)
        {
            return specific.Reason + "。" + specific.Remedy;
        }

        return $"台面上没有一台设备声明了 {operation.RequiredCapability} 能力。"
               + "去台面页加一台能做这件事的设备";
    }
}
