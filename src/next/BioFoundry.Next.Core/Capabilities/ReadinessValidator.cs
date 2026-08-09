using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Processes;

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

        foreach (var sequence in Sequences(process))
        {
            foreach (var step in sequence.Steps)
            {
                CheckStep(sequence, step, index, catalog, issues);
            }
        }

        return issues;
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
        List<ReadinessIssue> issues)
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

        if (operation.RequiredCapability is null)
        {
            // 不绑定硬件的流程控制步骤，没有可派的设备，也就无所谓派不派得出去。
            return;
        }

        if (step.InstrumentId is { } fixedId)
        {
            CheckFixedAssignment(sequence, step, operation, fixedId, index, issues);
            return;
        }

        var candidates = index.Evaluate(operation, step.Arguments);
        var usable = candidates.Where(c => c.IsUsable).ToList();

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
