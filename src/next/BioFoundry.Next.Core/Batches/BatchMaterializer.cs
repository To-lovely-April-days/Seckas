using System.Globalization;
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
    /// <summary>一个循环最多展开多少轮。理由同 BatchExpander.MaxRows：超了报错，不截断。</summary>
    private const int MaximumRounds = 200;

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
                AddSteps(template, sequence, catalog, row, issues);
            }

            process.Sequences.Add(sequence);
        }

        // <b>展开过程中报的错也要挡住流程。</b>MaterializedBatch 自己写着
        // "Issues 里有错误时 Process 为 null"，而上面这一段（认不出的动词、
        // 展不开的循环、次数不是整数）加的错原本一条都不参与这个判断——
        // 于是会交出一个安静地少了一整段工序的流程，而它看起来完全正常。
        if (issues.Any(i => i.Severity == IssueSeverity.Error))
        {
            return new MaterializedBatch(null, plan, issues);
        }

        return new MaterializedBatch(process, plan, issues);
    }

    /// <summary>
    /// 把一步（连同它是块的话，块里的内容）摊进序列。
    /// </summary>
    /// <remarks>
    /// <b>固定次数的循环在这里就展开成 N 遍。</b>和整个物化层的原则一致：
    /// "要看情况"的东西越早消掉越好，排程和运行两层不该知道循环的存在，
    /// 它们拿到的就该是一串确定的活。
    ///
    /// 按条件走的循环展不开——条件要到运行时才知道——所以<b>报错，不放行</b>。
    /// 绝不能只把块本身当一步加进去而丢掉块里的内容：那样批次会安静地
    /// 少做一整段工序，而生成出来的流程看起来一切正常。这种错在黑灯运行里
    /// 要到第二天看结果时才会暴露，而那时料已经废了。
    /// </remarks>
    private static void AddSteps(
        RecipeStep template,
        ProcessSequence sequence,
        IProcessOperationCatalog catalog,
        BatchRow row,
        List<BatchIssue> issues)
    {
        var operation = catalog.Find(template.OperationId);

        // 「否则」只是分支块里的一条分隔线，本身不是一件活，不摊进流程。
        //
        // 正常情况下走不到这里——分支块展不开，会在下面直接报错返回，
        // 根本不会递归到它的孩子。但物化器<b>不能假设校验器跑过</b>：
        // 现在这个方法还没有调用方，将来接进运行层时谁先谁后不由它决定。
        // 漏掉这一句的话，一条落单的「否则」会变成流程里一件谁也不认识的活。
        if (string.Equals(template.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal))
        {
            return;
        }

        // 动词认不出来（配方来自装了别的驱动的机器）时，如果它还带着子步骤，
        // 那就是一个我们不认识的块——直接当普通一步加进去会把块里的内容
        // 全部丢掉，而这正是本方法注释里说"绝不能"发生的事。
        if (operation is null && template.Children.Count > 0)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"步骤「{template.DisplayName}」的动词 {template.OperationId} 在本机找不到，"
                    + $"而它里面还装着 {template.Children.Count} 步",
                "装上对应驱动再展开。现在展开的话，块里那几步会被丢掉",
                row.Index));
            return;
        }

        if (operation?.IsContainer != true)
        {
            sequence.Steps.Add(BuildStep(template, catalog, row, issues));
            return;
        }

        var label = string.IsNullOrWhiteSpace(template.DisplayName)
            ? operation.DisplayName
            : template.DisplayName;

        template.Arguments.TryGetValue(RepeatModes.Keys.Mode, out var mode);

        // 展不开的块一律报错，绝不"当普通一步处理"。
        // 当普通一步处理会把块里的内容原样摊平——一个本该按条件跳过的分支
        // 变成了无条件执行，一段本该出错才走的处置变成了每次都走，
        // 而生成出来的流程看起来完全正常。
        if (!BlockOperations.CanExpandStatically(template.OperationId, mode))
        {
            var (what, why) = template.OperationId switch
            {
                BlockOperations.Branch => ("条件分支", "走哪一支要到运行时才知道"),
                BlockOperations.Guard => ("失败保护", "出不出错要到运行时才知道"),
                _ => ($"按「{(string.IsNullOrWhiteSpace(mode) ? "未选" : mode)}」走的循环",
                      "轮数要到运行时才知道")
            };

            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"「{label}」是{what}，展不成批次",
                $"{why}，而运行层还没接进来。"
                    + "循环可以先改成「固定次数」；分支和失败保护只能等运行层",
                row.Index));
            return;
        }

        template.Arguments.TryGetValue(RepeatModes.Keys.Count, out var raw);
        var text = Resolve(raw ?? string.Empty, row, issues, $"「{label}」的次数");

        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var rounds))
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"「{label}」的次数「{text}」不是整数",
                "填一个整数，或者引用一个批次可覆盖的数值变量",
                row.Index));
            return;
        }

        if (rounds < 1 || rounds > MaximumRounds)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"「{label}」要重复 {rounds} 轮",
                $"轮数得在 1 到 {MaximumRounds} 之间。展开出来的步骤要一条条排进日程，"
                    + "太多的话这条工序会长时间占住台面",
                row.Index));
            return;
        }

        if (template.Children.Count == 0)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Warning,
                $"「{label}」是个空块，重复 {rounds} 轮也什么都不做",
                "把要重复的步骤放进去，或者删掉这个块",
                row.Index));
            return;
        }

        for (var round = 0; round < rounds; round++)
        {
            foreach (var child in template.Children)
            {
                AddSteps(child, sequence, catalog, row, issues);
            }
        }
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
