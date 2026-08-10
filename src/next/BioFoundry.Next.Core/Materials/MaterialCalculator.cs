using System.Globalization;
using BioFoundry.Next.Core.Processes;

namespace BioFoundry.Next.Core.Materials;

/// <summary>
/// 一批活要用掉多少料。
/// </summary>
/// <remarks>
/// <b>哪一项参数说的是"用什么"、哪一项说的是"用掉多少"，由动词自己声明</b>
/// （<see cref="ProcessOperation.Consumes"/>），不在这里按动词 Id 写一串 if。
/// 按 Id 写的话，驱动接进来一个我们没听说过的加料动词，它加的料就永远不进这张表——
/// 而表看起来仍然是完整的。这和能力用开放字符串是同一条理由。
///
/// 走的是<b>物化之后</b>的流程：那时候 <c>{变量}</c> 已经消掉了，
/// 每一步的料名和用量都是确定的数。拿配方去算的话，
/// 算出来的是"某个变量"用了多少，没有意义。
/// </remarks>
public static class MaterialCalculator
{
    public static MaterialPlan Calculate(WorkcellProcess process, IProcessOperationCatalog catalog)
    {
        var totals = new Dictionary<(string Material, string Unit), (double Amount, int Steps)>();
        var missing = 0;
        var skipped = new List<string>();

        foreach (var sequence in Sequences(process))
        {
            foreach (var step in sequence.Steps)
            {
                var operation = catalog.Find(step.OperationId);

                if (operation is null)
                {
                    continue;
                }

                if (operation.Consumes is not { } use)
                {
                    // 有料名却没声明用量的动词——比如泵送，用量要靠流量乘时长，
                    // 而流量还可能爬坡。算不出来就说出来，不要假装它不用料。
                    if (operation.Parameters.Any(p => p.Kind == Values.ValueKind.Material)
                        && !skipped.Contains(operation.DisplayName, StringComparer.Ordinal))
                    {
                        skipped.Add(operation.DisplayName);
                    }

                    continue;
                }

                if (!step.Arguments.TryGetValue(use.MaterialKey, out var material)
                    || string.IsNullOrWhiteSpace(material))
                {
                    continue;
                }

                if (!TryAmount(step, use, operation, out var amount, out var unit))
                {
                    missing++;
                    continue;
                }

                var key = (material.Trim(), unit);
                var had = totals.TryGetValue(key, out var seen) ? seen : (0d, 0);

                totals[key] = (had.Item1 + amount, had.Item2 + 1);
            }
        }

        var items = totals
            .Select(p => new MaterialDemand(p.Key.Material, p.Key.Unit, p.Value.Amount, p.Value.Steps))
            .OrderByDescending(i => i.Amount)
            .ThenBy(i => i.Material, StringComparer.Ordinal)
            .ToList();

        return new MaterialPlan(items, missing, skipped);
    }

    /// <summary>
    /// 这一步用掉多少。
    /// </summary>
    /// <remarks>
    /// 「洗涤」那种是每次用量 × 洗几次，所以留了一个可选的次数项。
    /// 次数填不出数就当一次——填不出来多半是留空了，而洗涤默认就是洗一次；
    /// 当零会把整项抹掉，那比少算更糟。
    ///
    /// 单位取<b>用量那一项参数声明的单位</b>，不猜。声明里没有单位的话
    /// 就留空——一个没有单位的数，界面上照样能显示"用了多少"，
    /// 而硬安一个单位会让人按那个单位去备料。
    /// </remarks>
    private static bool TryAmount(
        ProcessStep step, MaterialUse use, ProcessOperation operation,
        out double amount, out string unit)
    {
        amount = 0;
        unit = operation.Parameters
            .FirstOrDefault(p => string.Equals(p.Key, use.AmountKey, StringComparison.Ordinal))
            ?.Unit ?? string.Empty;

        if (!step.Arguments.TryGetValue(use.AmountKey, out var text) || !TryNumber(text, out amount))
        {
            return false;
        }

        if (use.TimesKey is { } timesKey
            && step.Arguments.TryGetValue(timesKey, out var timesText)
            && TryNumber(timesText, out var times)
            && times > 0)
        {
            amount *= times;
        }

        return true;
    }

    /// <remarks>
    /// 固定按不变文化解析。跟着当前区域走的话，一台德语系统上「2.5」会被
    /// 读成 25——而方法文件是要在机器之间拷来拷去的。
    /// </remarks>
    private static bool TryNumber(string? text, out double value)
        => double.TryParse(
            text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value > 0;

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
