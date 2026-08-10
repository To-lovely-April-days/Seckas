using BioFoundry.Next.Core.Batches;
using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Processes;

namespace BioFoundry.Next.Core.Scheduling;

/// <summary>
/// 一批活再理想也快不过多久。
/// </summary>
/// <remarks>
/// 用的是资源受限调度里最经典的那个下限：
///
///   并行时长 ≥ max(最长的一条工序, 各项能力的 活总量 ÷ 并发数)
///
/// 两项各自的道理都很直白。一条工序内部只能串着跑——第三步要等第二步做完，
/// 所以整批不可能比最长的那条工序还快。而某项能力上的活总共要占那么多机时，
/// 台面上又只有那么多并发，除一除就是这项能力单独决定的地板。
/// 取两者较大的那个，是任何排程都翻不过去的下限。
///
/// <b>「保温期间共享设备被释放」不需要单独写一条规则。</b>
/// 八位反应块的控温并发是 8、单臂移液的并发是 1——这件事已经在
/// <c>InstrumentDefinition.ConcurrencyOf</c> 里了（位号有几个，并发就是几）。
/// 八个位一起保温，除下来只占一份机时；八次移液排队，除下来占八份。
/// 再写一条"保温不算占用"的特例，等于把同一件事说两遍，
/// 而两处迟早会不一致。
///
/// <b>时长缺失一律按 0 算，并且数出来。</b>拿一个默认值顶上更糟：
/// 估算会显得完整，而完整的错数比明显的缺口更容易被当真。
/// </remarks>
public static class ScheduleEstimator
{
    public static ScheduleEstimate Estimate(
        WorkcellProcess process,
        DeckCapabilityIndex index,
        IProcessOperationCatalog catalog,
        BatchExecution execution = BatchExecution.Parallel)
    {
        var capacities = Capacities(index);

        var busy = new Dictionary<string, TimeSpan>(StringComparer.Ordinal);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);

        var serial = TimeSpan.Zero;
        var longest = TimeSpan.Zero;
        var sequences = 0;
        var steps = 0;
        var unknown = 0;

        foreach (var sequence in Sequences(process))
        {
            var span = TimeSpan.Zero;
            var used = false;

            foreach (var step in sequence.Steps)
            {
                steps++;

                var duration = step.Timing.Target ?? TimeSpan.Zero;

                if (duration <= TimeSpan.Zero)
                {
                    unknown++;
                }

                span += duration;
                used = true;

                var operation = catalog.Find(step.OperationId);

                if (operation is null || operation.IsWorkflow)
                {
                    // 不绑定硬件的流程控制步骤。它占时间，但不占任何一台设备，
                    // 所以进总时长、不进能力负载。
                    continue;
                }

                // <b>这一步要的每一项能力都记满这段时长，不平摊。</b>
                // 保温期间那台循环器的 hold 和 read 是同时占着的，
                // 平摊会让每一项看起来只占一半，而它实际上一刻没闲。
                foreach (var capability in operation.RequiredCapabilities)
                {
                    busy[capability] =
                        (busy.TryGetValue(capability, out var had) ? had : TimeSpan.Zero) + duration;
                    counts[capability] = (counts.TryGetValue(capability, out var n) ? n : 0) + 1;
                }
            }

            serial += span;

            if (span > longest)
            {
                longest = span;
            }

            if (used)
            {
                sequences++;
            }
        }

        var loads = busy
            .Select(pair => new CapabilityLoad(
                pair.Key,
                pair.Value,
                capacities.TryGetValue(pair.Key, out var capacity) ? capacity : 0,
                counts[pair.Key]))
            .OrderByDescending(l => l.Floor)
            .ToList();

        // 串行是用户自己选的，那就照他选的算——不是"估不出来所以退回串行"。
        var parallel = execution == BatchExecution.Serial
            ? serial
            : loads.Aggregate(longest, (current, load) => load.Floor > current ? load.Floor : current);

        return new ScheduleEstimate(sequences, steps, unknown, serial, parallel, longest, loads);
    }

    /// <summary>
    /// 台面上每项能力总共能同时干几件。
    /// </summary>
    /// <remarks>
    /// 同一项能力可能来自几台设备（两块反应块各八位），并发数相加。
    /// 数从 <c>ConcurrencyOf</c> 来，那里认的是"位号有几个"——
    /// 不另存一份数字，省得加了位子忘了改数。
    /// </remarks>
    private static Dictionary<string, int> Capacities(DeckCapabilityIndex index)
    {
        var capacities = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var (_, _, definition) in index.Instruments)
        {
            foreach (var grant in definition.Capabilities)
            {
                var seen = capacities.TryGetValue(grant.CapabilityId, out var had) ? had : 0;
                capacities[grant.CapabilityId] = seen + definition.ConcurrencyOf(grant);
            }
        }

        return capacities;
    }

    private static IEnumerable<ProcessSequence> Sequences(WorkcellProcess process)
    {
        yield return process.Startup;

        foreach (var sequence in process.Sequences)
        {
            yield return sequence;
        }

        yield return process.Shutdown;
    }
}
