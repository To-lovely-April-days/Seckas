using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Batches;

/// <summary>展开出来的一行——一个目标位上要跑的一份配方，值都已经定死。</summary>
/// <param name="Index">行号，从 1 开始。给人看的，也是排程里的稳定序。</param>
/// <param name="Label">这一行的说法，例如「艾司唑仑合成 #3 · 反应块A-03」。</param>
/// <param name="TargetInstrumentId">在哪台设备上。</param>
/// <param name="TargetGroupId">设备上的哪一组位。</param>
/// <param name="TargetAddress">组里的位号。三段合起来才是完整地址。</param>
/// <param name="Values">全部变量的最终取值。<b>已经没有 <c>{}</c> 了。</b></param>
public sealed record BatchRow(
    int Index,
    string Label,
    Guid? TargetInstrumentId,
    string TargetGroupId,
    string TargetAddress,
    IReadOnlyDictionary<string, string> Values);

/// <summary>批次里的一条问题。</summary>
public sealed record BatchIssue(
    IssueSeverity Severity,
    string Message,
    string Remedy,
    int? RowIndex = null,
    string? VariableKey = null);

/// <summary>批次展开的结果。</summary>
public sealed record BatchPlan(IReadOnlyList<BatchRow> Rows, IReadOnlyList<BatchIssue> Issues)
{
    public bool HasErrors => Issues.Any(i => i.Severity == IssueSeverity.Error);

    public static BatchPlan Failed(params BatchIssue[] issues)
        => new(Array.Empty<BatchRow>(), issues);
}

/// <summary>
/// 把批次展开成一行行确定的活。
/// </summary>
/// <remarks>
/// <b>这是配方层和运行层之间唯一的通道。</b>展开之后再没有变量，
/// 也再没有"要看情况"的东西——排程和运行拿到的必须是确定的值。
/// 黑灯运行没有人在旁边回答"这里填多少"。
///
/// 做成纯函数：界面要实时预览（改一个因子立刻看到行数变化），
/// 发布时要再算一遍当闸门，将来仿真还要算。三处必须是同一段代码。
/// </remarks>
public static class BatchExpander
{
    /// <summary>
    /// 一次最多展开多少行。
    /// </summary>
    /// <remarks>
    /// 全因子很容易失手：4 个因子各 5 档就是 625 行。
    /// 超了<b>报错而不是截断</b>——截断之后界面显示 512 行，
    /// 用户以为跑全了，实际少跑了一百多个条件，而且没有任何提示。
    /// </remarks>
    public const int MaxRows = 512;

    public static BatchPlan Expand(Batch batch, Recipe recipe)
    {
        var issues = new List<BatchIssue>();

        var baseValues = BuildBaseValues(batch, recipe, issues);
        var perRow = BuildPerRowValues(batch, recipe, issues);

        if (perRow is null)
        {
            return new BatchPlan(Array.Empty<BatchRow>(), issues);
        }

        if (perRow.Count == 0)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                "这个批次展开不出任何一行",
                DescribeEmptyRemedy(batch)));

            return new BatchPlan(Array.Empty<BatchRow>(), issues);
        }

        if (perRow.Count > MaxRows)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"展开出 {perRow.Count} 行，超过一次能跑的上限 {MaxRows} 行",
                "减少因子的档位，或者拆成几个批次分别跑"));

            return new BatchPlan(Array.Empty<BatchRow>(), issues);
        }

        CheckTargetCount(batch, perRow.Count, issues);
        CheckTargetsDistinct(batch, issues);

        var rows = new List<BatchRow>(perRow.Count);

        for (var i = 0; i < perRow.Count; i++)
        {
            var values = new Dictionary<string, string>(baseValues, StringComparer.Ordinal);

            foreach (var pair in perRow[i])
            {
                values[pair.Key] = pair.Value;
            }

            var target = i < batch.Targets.Count ? batch.Targets[i] : null;
            var index = i + 1;

            CheckRow(recipe, values, index, issues);

            rows.Add(new BatchRow(
                index,
                target is null
                    ? $"{recipe.Name} #{index}"
                    : $"{recipe.Name} #{index} · {target.Describe()}",
                target?.InstrumentId,
                target?.GroupId ?? string.Empty,
                target?.Address ?? string.Empty,
                values));
        }

        return new BatchPlan(rows, issues);
    }

    /// <summary>
    /// 全批共用的取值：配方缺省值，再叠上批次的统一覆盖。
    /// </summary>
    /// <remarks>
    /// 覆盖里出现配方没开放的变量，在这里被挡住。
    /// <b>这是安全区在运行前的最后一道闸</b>——界面上没有入口去改那些变量，
    /// 但方法文件是可以手改的，接口也可能被别的程序调。
    /// </remarks>
    private static Dictionary<string, string> BuildBaseValues(
        Batch batch, Recipe recipe, List<BatchIssue> issues)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var variable in recipe.Variables)
        {
            values[variable.Key] = ValueCheck.Normalize(variable, variable.DefaultValue);
        }

        foreach (var pair in batch.Overrides)
        {
            var variable = recipe.FindVariable(pair.Key);

            if (variable is null)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"批次给了「{pair.Key}」的值，但配方 {recipe.Name} v{recipe.Version} 里没有这个变量",
                    "配方升版之后变量可能改过名，先对照一下新版本的变量表。"
                        + "确认不要了的话，批次页矩阵上方那条提示里有「清掉这些值」",
                    null, pair.Key));
                continue;
            }

            if (!variable.IsBatchEditable)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"批次试图修改「{variable.DisplayName}」，但配方没有把它开放给批次",
                    "这一项只能由方法工程师在配方里改。确实需要每批不同的话，请他把它标成「批次可改」；"
                        + "不要了的话，批次页矩阵上方那条提示里有「清掉这些值」",
                    null, pair.Key));
                continue;
            }

            values[pair.Key] = ValueCheck.Normalize(variable, pair.Value);
        }

        return values;
    }

    /// <summary>每一行额外的取值。返回 null 表示展开方式本身配错了，没法往下算。</summary>
    private static IReadOnlyList<IReadOnlyDictionary<string, string>>? BuildPerRowValues(
        Batch batch, Recipe recipe, List<BatchIssue> issues) => batch.Expansion switch
    {
        BatchExpansion.Positional => BuildPositional(batch, recipe, issues),

        BatchExpansion.FullFactorial => BuildFactorial(batch, recipe, issues),

        BatchExpansion.Worklist => BuildWorklist(batch, recipe, issues),

        _ => null
    };

    /// <summary>
    /// 笛卡尔积。
    /// </summary>
    /// <remarks>
    /// <b>最后一个因子变化最快</b>，和人读 DOE 表格的习惯一致
    /// （温度 40 下的三种溶剂排在一起，然后才是温度 50）。
    /// 顺序不是随便定的：它决定了排程里相邻的几行长什么样，
    /// 而相邻行共用条件的话，升降温的次数会少很多。
    /// </remarks>
    private static IReadOnlyList<IReadOnlyDictionary<string, string>>? BuildFactorial(
        Batch batch, Recipe recipe, List<BatchIssue> issues)
    {
        if (batch.Factors.Count == 0)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                "选了全因子，却一个因子都没有",
                "至少挑一个变量当因子并给它几个取值，或者把展开方式改回逐位映射"));

            return null;
        }

        var usable = new List<BatchFactor>();

        foreach (var factor in batch.Factors)
        {
            var variable = recipe.FindVariable(factor.VariableKey);

            if (variable is null)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"因子「{factor.VariableKey}」在配方 {recipe.Name} v{recipe.Version} 里找不到",
                    "换一个存在的变量，或者删掉这个因子",
                    null, factor.VariableKey));
                continue;
            }

            if (!variable.IsBatchEditable)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"「{variable.DisplayName}」没有开放给批次修改，不能当因子",
                    "请方法工程师在配方里把它标成「批次可改」并给出上下限",
                    null, factor.VariableKey));
                continue;
            }

            if (factor.Levels.Count == 0)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"因子「{variable.DisplayName}」一个取值都没给",
                    "至少给一个取值",
                    null, factor.VariableKey));
                continue;
            }

            usable.Add(factor);
        }

        if (usable.Count != batch.Factors.Count)
        {
            return null;
        }

        // 先算总行数再展开。直接展开的话，4 个因子各 30 档会在这里
        // 先分配八十万个字典，然后才报"超上限"——那时候界面已经卡住了。
        long total = 1;
        foreach (var factor in usable)
        {
            total *= factor.Levels.Count;

            if (total > MaxRows)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"这些因子组合出来超过 {MaxRows} 行",
                    "减少因子的档位，或者拆成几个批次分别跑"));

                return null;
            }
        }

        var rows = new List<IReadOnlyDictionary<string, string>>((int)total);

        for (var i = 0; i < total; i++)
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            var remainder = i;

            // 从后往前取余，最后一个因子因此变化最快。
            for (var f = usable.Count - 1; f >= 0; f--)
            {
                var levels = usable[f].Levels;
                values[usable[f].VariableKey] = levels[remainder % levels.Count];
                remainder /= levels.Count;
            }

            rows.Add(values);
        }

        return rows;
    }

    /// <summary>
    /// 逐位映射：缺省每行一样，单独给某一位填过的按填的来。
    /// </summary>
    /// <remarks>
    /// 「参数都一样，只为了量」是这个模式的<b>缺省</b>，不是它的全部。
    /// 八个位跑八种硼酸——平行筛选——是这个界面最常见的用法。
    ///
    /// 按目标位的 Id 取，不按行号。行号会因为删掉一个位而让后面
    /// 整体串位，<b>而串位之后每一行看起来都还是合法的</b>：位号对、
    /// 值也对，只是对错了位。这种错跑完之前发现不了。
    /// </remarks>
    private static IReadOnlyList<IReadOnlyDictionary<string, string>>? BuildPositional(
        Batch batch, Recipe recipe, List<BatchIssue> issues)
    {
        var keys = batch.Targets
            .Where(t => batch.RowOverrides.ContainsKey(t.Id))
            .SelectMany(t => batch.RowOverrides[t.Id].Keys);

        if (!CheckColumns(keys, recipe, "某个反应位上单独填的值", "项", issues))
        {
            return null;
        }

        return batch.Targets
            .Select(t => batch.RowOverrides.TryGetValue(t.Id, out var row)
                ? Normalize(row, recipe)
                : ArgumentMap.Empty)
            .ToList();
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string>>? BuildWorklist(
        Batch batch, Recipe recipe, List<BatchIssue> issues)
    {
        if (batch.Worklist.Count == 0)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                "选了工作单导入，但还没有导入任何一行",
                "粘贴或导入一张表。第一行是列名，列名要和配方里的变量名对上"));

            return null;
        }

        var keys = batch.Worklist.SelectMany(r => r.Keys);

        if (!CheckColumns(keys, recipe, "工作单", "列", issues))
        {
            return null;
        }

        return batch.Worklist.Select(row => Normalize(row, recipe)).ToList();
    }

    /// <summary>
    /// 这些变量名过不过得了安全区这道闸。
    /// </summary>
    /// <remarks>
    /// <b>只查一遍名字，不逐行查。</b>一张 200 行的表如果列名写错，
    /// 逐行报错会刷出 200 条一模一样的提示，用户什么也看不出来。
    ///
    /// 这是安全区在运行前的最后一道闸：界面上没有入口去改配方没开放的变量，
    /// 但方法文件是可以手改的，接口也可能被别的程序调。所以逐位映射的
    /// 每行取值也要过这一关——它和工作单是同一种东西，只是入口不同。
    /// </remarks>
    private static bool CheckColumns(
        IEnumerable<string> keys,
        Recipe recipe,
        string source,
        string unit,
        List<BatchIssue> issues)
    {
        var ok = true;

        foreach (var key in keys.Distinct(StringComparer.Ordinal))
        {
            var variable = recipe.FindVariable(key);

            if (variable is null)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"{source}里有一{unit}叫「{key}」，配方 {recipe.Name} v{recipe.Version} 里没有这个变量",
                    $"把它改成配方里的变量名，或者删掉这一{unit}。"
                        + "逐位映射的话，批次页矩阵上方那条提示里有「清掉这些值」",
                    null, key));

                ok = false;
                continue;
            }

            if (!variable.IsBatchEditable)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"{source}想改「{variable.DisplayName}」，但配方没有把它开放给批次",
                    $"删掉这一{unit}。确实需要每批不同的话，请方法工程师把它标成「批次可改」",
                    null, key));

                ok = false;
            }
        }

        return ok;
    }

    private static IReadOnlyDictionary<string, string> Normalize(
        IReadOnlyDictionary<string, string> row, Recipe recipe)
        => row.ToDictionary(
            p => p.Key,
            p => ValueCheck.Normalize(recipe.FindVariable(p.Key)!, p.Value),
            StringComparer.Ordinal);

    private static void CheckTargetCount(Batch batch, int rowCount, List<BatchIssue> issues)
    {
        if (batch.Targets.Count == 0)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                "还没有选目标位",
                "在台面上点选要用的反应位。有几行就要几个位"));
            return;
        }

        if (batch.Targets.Count < rowCount)
        {
            issues.Add(new BatchIssue(
                IssueSeverity.Error,
                $"展开出 {rowCount} 行，但只选了 {batch.Targets.Count} 个目标位",
                $"再选 {rowCount - batch.Targets.Count} 个位，或者减少行数"));
            return;
        }

        if (batch.Targets.Count > rowCount)
        {
            // 只提示不拦人：多选几个位留着备用是合理的做法。
            issues.Add(new BatchIssue(
                IssueSeverity.Warning,
                $"选了 {batch.Targets.Count} 个目标位，只用得上前 {rowCount} 个",
                "多出来的位这次不会用到。如果本来想跑满，检查一下展开方式"));
        }
    }

    /// <summary>
    /// 同一个位子不能被选两次。
    /// </summary>
    /// <remarks>
    /// <b>这是这一层最要紧的一条检查。</b>两行落在同一个反应位上，
    /// 意味着第二个批次会倒进第一个批次正在反应的容器里。
    /// 排程发现不了——在它眼里那是同一台设备上的两份活，排开就是了；
    /// 而"排开"恰恰不能解决问题，因为第一份活跑完之前容器里还有东西。
    ///
    /// 比的是三段完整地址。只比位号的话，两台反应块上的 01 号位会被误判成重复。
    /// </remarks>
    private static void CheckTargetsDistinct(Batch batch, List<BatchIssue> issues)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var target in batch.Targets)
        {
            var key = $"{target.InstrumentId}{target.GroupId}{target.Address}";

            if (!seen.Add(key))
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"目标位「{target.Describe()}」被选了不止一次",
                    "换一个位子。同一个位子上同时跑两份，第二份会倒进第一份的容器里"));
            }
        }
    }

    /// <summary>逐行核对取值。走的是配方校验缺省值时的同一段代码。</summary>
    private static void CheckRow(
        Recipe recipe, IReadOnlyDictionary<string, string> values, int index, List<BatchIssue> issues)
    {
        foreach (var variable in recipe.Variables)
        {
            values.TryGetValue(variable.Key, out var value);

            var (ok, message) = ValueCheck.Check(variable, value);
            if (!ok)
            {
                issues.Add(new BatchIssue(
                    IssueSeverity.Error,
                    $"第 {index} 行的「{variable.DisplayName}」{message}",
                    string.IsNullOrWhiteSpace(variable.Note)
                        ? "改成合法的值"
                        : $"改成合法的值。{variable.Note}",
                    index, variable.Key));
            }
        }
    }

    private static string DescribeEmptyRemedy(Batch batch) => batch.Expansion switch
    {
        BatchExpansion.Positional => "选几个目标位。逐位映射是一个位跑一行",
        BatchExpansion.FullFactorial => "给因子加上取值",
        BatchExpansion.Worklist => "导入一张工作单",
        _ => "检查一下展开方式"
    };
}
