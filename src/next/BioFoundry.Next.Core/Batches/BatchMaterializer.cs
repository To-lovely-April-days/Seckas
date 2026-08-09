using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Batches;

/// <summary>展开成流程的结果。</summary>
/// <param name="Process">可以交给排程的流程。<c>Issues</c> 里有错误时为 null。</param>
/// <param name="Plan">展开出来的行，界面上的批次表格用它。</param>
public sealed record MaterializedBatch(
    WorkcellProcess? Process,
    BatchPlan Plan,
    IReadOnlyList<BatchIssue> Issues);

/// <summary>
/// 把批次落成一个可以跑的流程。
/// </summary>
/// <remarks>
/// 配方 → 批次 → 流程，<b>单向</b>。生成出来的流程标着
/// <see cref="WorkcellProcess.SourceBatchId"/>，界面据此不给编辑入口；
/// 要改就回去改配方或批次，然后重新展开。
///
/// 这一步做完，模型里就再没有 <c>{变量}</c> 了。这是有意的分界：
/// 排程和运行两层完全不需要知道变量和模板的存在，
/// 它们拿到的是一堆确定的活。黑灯运行里，"要看情况"的东西越早消掉越好。
/// </remarks>
public static class BatchMaterializer
{
    public static MaterializedBatch Materialize(
        Batch batch, Recipe recipe, IProcessOperationCatalog catalog, Guid processId)
    {
        var plan = BatchExpander.Expand(batch, recipe);
        var issues = new List<BatchIssue>(plan.Issues);

        if (plan.HasErrors)
        {
            return new MaterializedBatch(null, plan, issues);
        }

        var process = new WorkcellProcess(processId, $"{batch.Name}（{recipe.Name} v{recipe.Version}）")
        {
            SourceBatchId = batch.Id
        };

        foreach (var row in plan.Rows)
        {
            var sequence = new ProcessSequence(Guid.NewGuid(), row.Label)
            {
                Subject = recipe.Subject,
                VesselSpec = row.TargetAddress,
                TargetInstrumentId = row.TargetInstrumentId,
                TargetZoneGroupId = row.TargetGroupId
            };

            foreach (var template in recipe.Steps)
            {
                sequence.Steps.Add(BuildStep(template, catalog, row, issues));
            }

            process.Sequences.Add(sequence);
        }

        return new MaterializedBatch(process, plan, issues);
    }

    private static ProcessStep BuildStep(
        RecipeStep template,
        IProcessOperationCatalog catalog,
        BatchRow row,
        List<BatchIssue> issues)
    {
        var operation = catalog.Find(template.OperationId);

        var displayName = Resolve(template.DisplayName, row, issues, "步骤名");
        if (string.IsNullOrWhiteSpace(displayName))
        {
            displayName = operation?.DisplayName ?? template.OperationId;
        }

        var arguments = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in template.Arguments)
        {
            arguments[pair.Key] = Resolve(pair.Value, row, issues, $"参数「{pair.Key}」");
        }

        return new ProcessStep(Guid.NewGuid(), template.OperationId)
        {
            DisplayName = displayName,
            InstrumentId = template.InstrumentId,
            Arguments = arguments,
            Timing = BuildTiming(template, row, issues)
        };
    }

    /// <summary>
    /// 把三个时长模板代入并解析成 <see cref="StepTiming"/>。
    /// </summary>
    /// <remarks>
    /// 代入之后仍然读不出来的，报错误而不是当成"没有时长"。
    /// 静默降级成无时长，会让一个硬时序的步骤变成调度器眼里可以随便挪的步骤——
    /// 这正是这套时序模型要防的事。
    /// </remarks>
    private static StepTiming BuildTiming(RecipeStep template, BatchRow row, List<BatchIssue> issues)
    {
        return new StepTiming(
            Duration(template.Duration, "目标时长"),
            Duration(template.MinimumDuration, "时长下限"),
            Duration(template.MaximumDuration, "时长上限"),
            template.Tolerance);

        TimeSpan? Duration(string text, string label)
        {
            var resolved = Resolve(text, row, issues, label);

            if (string.IsNullOrWhiteSpace(resolved))
            {
                return null;
            }

            if (DurationText.TryParse(resolved, null, out var value))
            {
                return value;
            }

            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"第 {row.Index} 行「{template.DisplayName}」的{label}代入后是「{resolved}」，读不出是多长时间",
                "在配方里把它写成带单位的形式（30 min、2 h），或者给对应变量填一个带单位的值",
                row.Index));

            return null;
        }
    }

    private static string Resolve(string text, BatchRow row, List<BatchIssue> issues, string what)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var resolved = new ValueTemplate(text).Resolve(row.Values, out var missing);

        foreach (var key in missing)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"第 {row.Index} 行的{what}引用了变量「{key}」，展开时没有值",
                "在配方的变量表里加上它，或者给它一个缺省值",
                row.Index, key));
        }

        return resolved;
    }
}
