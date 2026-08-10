using System.Globalization;
using BioFoundry.Next.Core.Conditions;
using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Recipes;

/// <summary>配方里的一条问题。</summary>
/// <param name="Severity">严重程度。</param>
/// <param name="Message">哪儿不对。</param>
/// <param name="Remedy">该怎么办。<b>和问题必须分成两句</b>，理由见 LayoutIssue。</param>
/// <param name="VariableKey">相关变量。界面据此让用户点一下就跳过去。</param>
/// <param name="StepId">相关步骤。</param>
public sealed record RecipeIssue(
    IssueSeverity Severity,
    string Message,
    string Remedy,
    string? VariableKey = null,
    Guid? StepId = null);

/// <summary>
/// 配方校验。
/// </summary>
/// <remarks>
/// <b>这些判据是产品的核心，不是锦上添花。</b>
///
/// 客户的工程师之所以不敢自己改方法，是因为改错了没人告诉他，
/// 要等到真机上跑出问题才知道。每一条能在编辑器里当场报出来的错误，
/// 都是一次不用打给我们的电话。
///
/// 判据分两类，写的时候要分清楚：
/// 一类是"这份配方自相矛盾"（引用了不存在的变量、上下限反了），一律 Error；
/// 一类是"这样写多半不是你想要的"（有变量没人用、没有取料步骤），一律 Warning。
/// 把第二类报成 Error，用户会先学会绕过它，然后连第一类也一起绕过。
/// </remarks>
public static class RecipeValidator
{
    public static IReadOnlyList<RecipeIssue> Validate(Recipe recipe, IProcessOperationCatalog catalog)
    {
        var issues = new List<RecipeIssue>();

        CheckApproval(recipe, issues);
        CheckVariables(recipe, issues);
        CheckSteps(recipe, catalog, issues);
        CheckReferences(recipe, issues);

        return issues;
    }

    /// <summary>已批准却被改过。</summary>
    private static void CheckApproval(Recipe recipe, List<RecipeIssue> issues)
    {
        if (recipe.ApprovalBroken)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{recipe.Name}」标着已批准，但内容在批准之后被改过",
                "另存为新版本再改，或者请有批准权限的人重新批准。已批准的配方不该直接改"));
        }
    }

    private static void CheckVariables(Recipe recipe, List<RecipeIssue> issues)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var v in recipe.Variables)
        {
            if (string.IsNullOrWhiteSpace(v.Key))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"变量「{v.DisplayName}」没有名字",
                    "给它起一个名字。步骤里靠这个名字引用它，例如 {温度}",
                    v.Key));
                continue;
            }

            if (!seen.Add(v.Key))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"有两个变量都叫「{v.Key}」",
                    "改掉其中一个。重名时步骤里的 {" + v.Key + "} 指向哪个是不确定的",
                    v.Key));
            }

            // 必须由批次给出，却不允许批次修改——这个配方永远跑不起来。
            if (v.IsRequired && !v.IsBatchEditable)
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"「{v.DisplayName}」标着必填，却不允许批次修改",
                    "勾上「批次可改」，或者取消「必填」并在这里给一个缺省值",
                    v.Key));
            }

            if (!v.IsRequired && string.IsNullOrWhiteSpace(v.DefaultValue))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Warning,
                    $"「{v.DisplayName}」既没有缺省值，也没标必填",
                    "给一个缺省值，或者标成必填让批次去填。否则展开时这一项是空的",
                    v.Key));
            }

            CheckBounds(v, issues);
            CheckDefaultAgainstBounds(v, issues);
        }
    }

    /// <summary>
    /// 安全区必须有边界。
    /// </summary>
    /// <remarks>
    /// <b>这是全套校验里最要紧的一条。</b>「批次可改」这一位如果不配边界，
    /// 就只是把责任从写配方的人转移给了填值的人——而填值的人正是我们
    /// 假设他不熟悉这套化学的那个人。给了边界，"可改"才真的等于"改不坏"。
    /// </remarks>
    private static void CheckBounds(RecipeVariable v, List<RecipeIssue> issues)
    {
        if (v.Minimum is { } min && v.Maximum is { } max && min > max)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{v.DisplayName}」的下限比上限还大（{Text(min)} > {Text(max)}）",
                "把两个数对调，或者改掉写错的那一个",
                v.Key));
        }

        if (!v.IsBatchEditable)
        {
            return;
        }

        if (v.Kind.IsNumeric() && (v.Minimum is null || v.Maximum is null))
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{v.DisplayName}」允许批次修改，却没有给出上下限",
                "填上这个参数在化学上可接受的范围。没有范围的「可改」等于没有安全区",
                v.Key));
        }

        if (v.Kind.HasChoices() && v.Choices.Count < 2)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{v.DisplayName}」是选项类型且允许批次修改，候选却不足两个",
                "把可选的值都列出来。只有一个候选的话，这个变量不需要开放修改",
                v.Key));
        }

        // 位号和物料在这一层都只查非空，但原因不同，处置办法也不同，所以分开说。
        if (v.Kind == ValueKind.Zone)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"「{v.DisplayName}」是位号，配方这一层查不了它的真伪",
                "配方不知道要跑在哪个台面上，所以位号在这里只查非空。"
                + "真伪在展开成流程之后、对着具体台面查（运行前检查那一关）",
                v.Key));
        }
        else if (v.Kind == ValueKind.Material)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"「{v.DisplayName}」是物料，目前整条链路上都没有校验",
                "物料库还没接进来，这一项填错了软件发现不了。先在说明里写清楚要求",
                v.Key));
        }
    }

    private static void CheckDefaultAgainstBounds(RecipeVariable v, List<RecipeIssue> issues)
    {
        if (string.IsNullOrWhiteSpace(v.DefaultValue))
        {
            return;
        }

        var (ok, message) = ValueCheck.Check(v, v.DefaultValue);
        if (!ok)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{v.DisplayName}」的缺省值{message}",
                "改掉缺省值，或者把范围改到能容下它",
                v.Key));
        }
    }

    private static void CheckSteps(Recipe recipe, IProcessOperationCatalog catalog, List<RecipeIssue> issues)
    {
        if (recipe.Steps.Count == 0)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"「{recipe.Name}」还没有任何步骤",
                "从左边的动词库里拖一步进来"));
            return;
        }

        foreach (var step in recipe.AllSteps)
        {
            var operation = catalog.Find(step.OperationId);
            if (operation is null)
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"步骤「{step.DisplayName}」用的动词 {step.OperationId} 在本机找不到",
                    "这份配方多半来自装了别的驱动的机器。装上对应驱动，或者换一个本机有的动词",
                    null, step.Id));
                continue;
            }

            // 按当前取值算必填：「重复」按固定次数走的时候不该要求填条件。
            // 用无条件的那份，用户会看到"必填项没填"却找不到那个格子在哪。
            foreach (var key in operation.RequiredParameterKeysFor(step.Arguments))
            {
                if (!step.Arguments.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
                {
                    issues.Add(new RecipeIssue(
                        IssueSeverity.Error,
                        $"步骤「{Label(step, operation)}」少了必填参数「{key}」",
                        $"填上它，或者引用一个变量，例如 {{{key}}}",
                        null, step.Id));
                }
            }

            CheckDurations(step, operation, issues);
            CheckMalformed(step, issues);
            CheckChoices(step, operation, issues);
            CheckConditions(step, operation, issues);
            CheckBlock(recipe, step, operation, issues);
            CheckExpandable(step, operation, issues);
        }

        CheckNesting(recipe, catalog, issues);
        CheckJumps(recipe, catalog, issues);

        if (recipe.Subject == ProcessSubjectKind.Vessel
            && !recipe.AllSteps.Any(s => catalog.Find(s.OperationId)?.IsEntry == true))
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"「{recipe.Name}」没有取料步骤，没交代物料从哪来",
                "在开头加一步「取料」。如果物料由上一条工序交接过来，可以忽略这条"));
        }
    }

    /// <summary>时长写得对不对。</summary>
    /// <remarks>
    /// 只校验<b>不含变量</b>的时长。含变量的要等批次填了值才知道，
    /// 那一步由 <c>BatchExpander</c> 做。在这里猜一个值去校验，
    /// 只会报出一堆用户看不懂的假错误。
    /// </remarks>
    private static void CheckDurations(
        RecipeStep step, ProcessOperation operation, List<RecipeIssue> issues)
    {
        foreach (var (label, text) in new[]
                 {
                     ("目标时长", step.Duration),
                     ("时长下限", step.MinimumDuration),
                     ("时长上限", step.MaximumDuration)
                 })
        {
            if (string.IsNullOrWhiteSpace(text) || new ValueTemplate(text).References.Count > 0)
            {
                continue;
            }

            if (!DurationText.TryParse(text, null, out _))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"步骤「{Label(step, operation)}」的{label}「{text}」读不出来",
                    "写成带单位的形式，例如 30 min、2 h、1.5 小时，或者 00:30:00",
                    null, step.Id));
            }
        }

        // 硬时序却没给时长，等于告诉调度器"必须准时，但不知道要多久"。
        if (step.Tolerance == TimingTolerance.Critical && string.IsNullOrWhiteSpace(step.Duration))
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"步骤「{Label(step, operation)}」是硬时序，却没有给出时长",
                "填上目标时长。硬时序要在开跑前预留资源，不知道多久就没法预留",
                null, step.Id));
        }

        // 保持类的步骤不给时长，排程上就是一个不知道何时结束的黑洞。
        if (operation.Shape == OperationShape.Hold
            && string.IsNullOrWhiteSpace(step.Duration)
            && step.Tolerance != TimingTolerance.Critical)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"步骤「{Label(step, operation)}」会持续一段时间，但没说多久",
                "填上时长。不填的话排程排不出这一步占多久，后面的步骤只能一直等",
                null, step.Id));
        }
    }

    private static void CheckMalformed(RecipeStep step, List<RecipeIssue> issues)
    {
        var texts = new[]
        {
            step.DisplayName, step.Duration, step.MinimumDuration, step.MaximumDuration
        }.Concat(step.Arguments.Values);

        if (texts.Any(t => new ValueTemplate(t).IsMalformed))
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"步骤「{step.DisplayName}」里的花括号没配对",
                "变量写成 {变量名}。要打出花括号本身，写两个：{{ 和 }}",
                null, step.Id));
        }
    }

    /// <summary>
    /// 选项类参数填的值得是声明过的候选之一。
    /// </summary>
    /// <remarks>
    /// 不查的话，一个认不出来的「方式」会让整个块的校验静默失效——
    /// CheckBlock 里那几条判断全是按走法分支的，走法对不上就一条都不触发。
    /// RepeatModes 的注释写着"字符串对不上就是对不上，不会退化成别的语义"，
    /// 那句话要成立，就得有人真的去查这件事。
    ///
    /// 变量引用放行：<c>{走法}</c> 要到展开时才知道取什么值。
    /// </remarks>
    private static void CheckChoices(
        RecipeStep step, ProcessOperation operation, List<RecipeIssue> issues)
    {
        foreach (var parameter in operation.Parameters)
        {
            if (parameter.Choices is not { Count: > 0 } choices
                || !parameter.AppliesTo(step.Arguments)
                || !step.Arguments.TryGetValue(parameter.Key, out var value)
                || string.IsNullOrWhiteSpace(value)
                || new ValueTemplate(value).References.Count > 0)
            {
                continue;
            }

            if (!choices.Contains(value, StringComparer.Ordinal))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"步骤「{Label(step, operation)}」的「{parameter.DisplayName}」填了「{value}」，不是可选值",
                    $"改成：{string.Join(" / ", choices)}",
                    null, step.Id));
            }
        }
    }

    private static readonly IQuantityCatalog Quantities = new BuiltInQuantityCatalog();

    /// <summary>
    /// 判据。
    /// </summary>
    /// <remarks>
    /// <b>拆不开不算错。</b>方法可能来自装了别的驱动的机器，
    /// 那边的条件我们未必认识——只提示"本机看不懂"，不拦、更不改写。
    /// 改写用户看不懂的东西，比看不懂本身糟得多。
    ///
    /// 拆得开的，就把自由文本框做不到的那几件事做掉：
    /// 量在不在目录里、值是不是数、区间的两头有没有写反。
    /// "台面上有没有设备能报这个量"不在这一层——配方不知道台面，
    /// 那是运行前检查的事，和位号真伪同一个道理。
    /// </remarks>
    private static void CheckConditions(
        RecipeStep step, ProcessOperation operation, List<RecipeIssue> issues)
    {
        foreach (var parameter in operation.Parameters)
        {
            if (parameter.Kind != ValueKind.Condition
                || !parameter.AppliesTo(step.Arguments)
                || !step.Arguments.TryGetValue(parameter.Key, out var text)
                || string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            if (!ConditionText.TryParse(text, out var condition))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Warning,
                    $"步骤「{Label(step, operation)}」的判据「{text}」本机看不懂",
                    "在条件编辑器里重新挑一遍量和比较方式。"
                        + "这份方法如果来自装了别的驱动的机器，原样留着交给驱动也行",
                    null, step.Id));
                continue;
            }

            foreach (var term in condition.Terms)
            {
                CheckTerm(step, operation, term, issues);
            }
        }
    }

    private static void CheckTerm(
        RecipeStep step, ProcessOperation operation, ConditionTerm term, List<RecipeIssue> issues)
    {
        var quantity = Quantities.FindByName(term.QuantityName);

        if (quantity is null)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"判据里的「{term.QuantityName}」不是本机认识的量",
                "从量目录里挑一个。目录里没有的量，要等对应驱动接进来才报得出",
                null, step.Id));
            return;
        }

        // 值可以是变量——那要到展开批次时才知道取什么，这一层不追。
        foreach (var value in new[] { term.Value, term.SecondValue })
        {
            if (string.IsNullOrWhiteSpace(value)
                || new ValueTemplate(value).References.Count > 0
                || quantity.Kind != ValueKind.Number)
            {
                continue;
            }

            if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"判据里「{quantity.DisplayName}」比的是「{value}」，那不是一个数",
                    quantity.Unit is { } unit
                        ? $"填一个数（单位 {unit}），或者引用一个数值变量"
                        : "填一个数，或者引用一个数值变量",
                    null, step.Id));
            }
        }

        if (!term.NeedsSecondValue)
        {
            return;
        }

        // 区间写反了在界面上一点也看不出来，而它永远不成立——
        // 一条永远不成立的判据会让整段流程静悄悄地从不执行。
        if (double.TryParse(term.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var low)
            && double.TryParse(term.SecondValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var high)
            && low > high)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"判据里「{quantity.DisplayName}」的区间写反了：{term.Value} ~ {term.SecondValue}",
                "小的写前面。这样写的区间永远不成立，那一段会静悄悄地从不执行",
                null, step.Id));
        }
    }

    /// <summary>
    /// 块本身的毛病。
    /// </summary>
    /// <remarks>
    /// 循环块带来了平铺列表里不存在的几种错法，而它们都很安静：
    /// 空块什么也不做、非容器步骤挂着子步骤会被执行器忽略、
    /// 按条件循环没有上限在编辑器里完全看不出来——要等到黑灯运行那晚才知道。
    /// </remarks>
    private static void CheckBlock(
        Recipe recipe, RecipeStep step, ProcessOperation operation, List<RecipeIssue> issues)
    {
        if (!operation.IsContainer)
        {
            // 「否则」只是块里的一条分隔线，自己不装东西，但必须待在分支块里。
            if (string.Equals(step.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal)
                && !IsDirectChildOfBranch(recipe, step))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"「否则」只能放在「条件分支」块里面",
                    "分隔线由分支块自己管，正常不会跑到外面来——多半是拖出来的。"
                    + "拖回那个分支块里，或者删掉",
                    null, step.Id));
            }

            if (step.Children.Count > 0)
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"步骤「{Label(step, operation)}」装了子步骤，但这个动词不是块",
                    "把子步骤挪到外面，或者换成「重复」这类能装东西的指令",
                    null, step.Id));
            }

            return;
        }

        if (step.Children.Count == 0)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"「{Label(step, operation)}」是个空块，什么也不会做",
                "把要重复的步骤拖进来，或者删掉这个块",
                null, step.Id));
        }

        if (string.Equals(step.OperationId, BlockOperations.Branch, StringComparison.Ordinal))
        {
            CheckBranch(step, operation, issues);
            return;
        }

        if (!string.Equals(step.OperationId, BlockOperations.Repeat, StringComparison.Ordinal))
        {
            return;
        }

        step.Arguments.TryGetValue(RepeatModes.Keys.Mode, out var mode);

        // 按条件循环必须有上限。这一条是黑灯运行的底线，不是风格问题：
        // 没有上限时条件不满足就一直转，那台设备会被占到有人来看为止。
        // 调度器也要靠这个上限估最坏时长来预留资源。
        if (RepeatModes.IsConditional(mode)
            && (!step.Arguments.TryGetValue(RepeatModes.Keys.MaximumRounds, out var cap)
                || string.IsNullOrWhiteSpace(cap)))
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{Label(step, operation)}」按条件循环，但没给轮数上限",
                "填「最多几轮」。条件一直不满足时，没有上限就是死循环",
                null, step.Id));
        }

    }

    /// <summary>
    /// 展不开的块要在<b>编辑器里</b>就说出来。
    /// </summary>
    /// <remarks>
    /// 只有物化那一层拒绝的话，编方法的人这里看到的是全绿，
    /// 等他建好批次、点了发布才撞上——那时候他已经照这个结构编完了整段工序。
    /// </remarks>
    private static void CheckExpandable(
        RecipeStep step, ProcessOperation operation, List<RecipeIssue> issues)
    {
        if (!operation.IsContainer)
        {
            return;
        }

        step.Arguments.TryGetValue(RepeatModes.Keys.Mode, out var mode);

        if (BlockOperations.CanExpandStatically(step.OperationId, mode))
        {
            return;
        }

        var reason = step.OperationId switch
        {
            BlockOperations.Branch => "走哪一支要到运行时才知道",
            BlockOperations.Guard => "出不出错要到运行时才知道",
            _ => "轮数要到运行时才知道"
        };

        issues.Add(new RecipeIssue(
            IssueSeverity.Warning,
            $"「{Label(step, operation)}」现在还展不成批次",
            $"{reason}，而运行层还没接进来。这份配方可以编、可以存，"
                + "但发布批次时会被拒绝",
            null, step.Id));
    }

    private static bool IsDirectChildOfBranch(Recipe recipe, RecipeStep step)
        => recipe.FindParent(step) is { } parent
        && string.Equals(parent.OperationId, BlockOperations.Branch, StringComparison.Ordinal);

    /// <summary>
    /// 条件分支：两支要么分清楚，要么就别声称有两支。
    /// </summary>
    private static void CheckBranch(
        RecipeStep step, ProcessOperation operation, List<RecipeIssue> issues)
    {
        step.Arguments.TryGetValue(BranchModes.Keys.Otherwise, out var otherwise);

        var dividers = step.Children.Count(c =>
            string.Equals(c.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal));

        if (string.Equals(otherwise, BranchModes.OtherArm, StringComparison.Ordinal) && dividers == 0)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{Label(step, operation)}」说要走另一支，但块里没有「否则」",
                "把「否则」这一项改回「跳过」再改成「走另一支」，分隔线会自动补上。"
                    + "不需要另一支就保持「跳过」",
                null, step.Id));
        }

        if (dividers > 1)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Error,
                $"「{Label(step, operation)}」里有 {dividers} 条「否则」",
                "一个分支只能分成两支。多出来的删掉——多半是从别的分支拖进来的，"
                    + "或者把这一段拆成嵌套的分支",
                null, step.Id));
        }

        if (string.Equals(otherwise, BranchModes.Skip, StringComparison.Ordinal) && dividers > 0)
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"「{Label(step, operation)}」设成条件不成立就跳过，但块里有「否则」",
                "那条「否则」下面的步骤永远不会跑。把「否则」这一项改成「走另一支」，"
                    + "或者删掉分隔线",
                null, step.Id));
        }
    }

    /// <summary>
    /// 标记与条件跳转。
    /// </summary>
    /// <remarks>
    /// 步骤从列表变成树之后，<b>跨块跳转不再有定义</b>：
    /// 跳进一个循环体的中间，那一轮算第几轮？跳出去之后循环还算不算在跑？
    /// 这两个问题没有答案，所以只允许跳同一层的标记，由这里拦住。
    ///
    /// 跳转本来就是这套指令里门槛最高的一个。有了「条件分支」和「重复」之后
    /// 它只剩不规则回跳这一种用途——留着，但要把它能造成的坏事都挡在编辑期。
    /// </remarks>
    private static void CheckJumps(
        Recipe recipe, IProcessOperationCatalog catalog, List<RecipeIssue> issues)
    {
        var labels = new Dictionary<string, RecipeStep>(StringComparer.Ordinal);

        foreach (var step in recipe.AllSteps)
        {
            if (!string.Equals(step.OperationId, "logic.label", StringComparison.Ordinal)
                || !step.Arguments.TryGetValue("标记名", out var name)
                || string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            if (!labels.TryAdd(name, step))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"有两个标记都叫「{name}」",
                    "标记名要唯一，跳转靠它找位置。改掉其中一个",
                    null, step.Id));
            }
        }

        foreach (var step in recipe.AllSteps)
        {
            if (!string.Equals(step.OperationId, "logic.goto-if", StringComparison.Ordinal)
                || !step.Arguments.TryGetValue("目标标记", out var target)
                || string.IsNullOrWhiteSpace(target)
                || new ValueTemplate(target).References.Count > 0)
            {
                continue;
            }

            if (!labels.TryGetValue(target, out var label))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"跳转的目标标记「{target}」不存在",
                    "先放一条「标记」并起这个名字，或者把目标改成已有的标记",
                    null, step.Id));
                continue;
            }

            if (recipe.FindParent(label) != recipe.FindParent(step))
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Error,
                    $"跳转的目标标记「{target}」和这一步不在同一层",
                    "跨块跳转没有定义——跳进循环体中间算第几轮，跳出去循环还算不算在跑，"
                        + "都答不上来。把标记挪到同一层，或者改用「条件分支」「重复」",
                    null, step.Id));
            }
        }
    }

    /// <summary>
    /// 嵌套深度，以及最坏情况下一共要跑多少轮。
    /// </summary>
    /// <remarks>
    /// 两层循环各十轮就是一百轮。<b>调度器按最坏情况预留资源</b>，
    /// 数字大到一定程度，这条工序会把整个台面占住而排不进别的批次——
    /// 编的人不会想到这一层，所以要在这里说出来。
    /// </remarks>
    private static void CheckNesting(
        Recipe recipe, IProcessOperationCatalog catalog, List<RecipeIssue> issues)
    {
        const int maximumDepth = 5;
        const int loudRounds = 500;

        void Walk(RecipeStep step, int depth, long rounds)
        {
            if (depth > maximumDepth)
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Warning,
                    $"步骤「{step.DisplayName}」嵌到了第 {depth} 层",
                    $"超过 {maximumDepth} 层就没人读得懂了。把里面的一段抽成子配方，用「调用配方」引进来",
                    null, step.Id));
                return;
            }

            var next = rounds * WorstCaseRounds(step);

            if (next >= loudRounds && step.Children.Count > 0)
            {
                issues.Add(new RecipeIssue(
                    IssueSeverity.Warning,
                    $"「{step.DisplayName}」最坏情况要跑 {next} 轮",
                    "调度器按最坏情况预留资源，轮数太大这条工序会长时间占住台面。"
                        + "确认上限是不是可以收紧",
                    null, step.Id));
            }

            foreach (var child in step.Children)
            {
                Walk(child, depth + 1, next);
            }
        }

        foreach (var step in recipe.Steps)
        {
            Walk(step, 1, 1);
        }
    }

    /// <summary>这一步最坏会重复几轮。不是循环的算一轮。</summary>
    /// <remarks>
    /// 轮数写成变量时按一轮算——真实值要到批次展开才知道。
    /// <b>宁可少报也不要瞎猜</b>：拿一个编出来的数字去吓人，
    /// 几次之后这条提示就没人看了。
    /// </remarks>
    private static long WorstCaseRounds(RecipeStep step)
    {
        if (!string.Equals(step.OperationId, "logic.repeat", StringComparison.Ordinal))
        {
            return 1;
        }

        step.Arguments.TryGetValue(RepeatModes.Keys.Mode, out var mode);

        // 每种走法只读它自己那个字段。切换走法时旧字段的值会留在 Arguments 里，
        // 拿它去算最坏轮数，等于从一个界面上根本看不见的数字编出一条提示。
        var key = mode switch
        {
            RepeatModes.FixedCount => RepeatModes.Keys.Count,
            RepeatModes.CheckFirst or RepeatModes.CheckAfter => RepeatModes.Keys.MaximumRounds,
            _ => null            // 逐个位号：位号有几个要看台面，这一层不知道
        };

        if (key is null)
        {
            return 1;
        }

        return step.Arguments.TryGetValue(key, out var text)
            && long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var rounds)
            && rounds > 0
                ? rounds
                : 1;
    }

    /// <summary>引用了不存在的变量，以及声明了没人用的变量。</summary>
    private static void CheckReferences(Recipe recipe, List<RecipeIssue> issues)
    {
        var declared = recipe.Variables
            .Select(v => v.Key)
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .ToHashSet(StringComparer.Ordinal);

        var used = new HashSet<string>(StringComparer.Ordinal);

        foreach (var step in recipe.AllSteps)
        {
            foreach (var key in step.References)
            {
                used.Add(key);

                if (!declared.Contains(key))
                {
                    issues.Add(new RecipeIssue(
                        IssueSeverity.Error,
                        $"步骤「{step.DisplayName}」引用了变量「{key}」，但配方里没有这个变量",
                        $"在变量表里加一个叫「{key}」的变量，或者改掉这处引用",
                        key, step.Id));
                }
            }
        }

        foreach (var v in recipe.Variables.Where(v => !string.IsNullOrWhiteSpace(v.Key) && !used.Contains(v.Key)))
        {
            issues.Add(new RecipeIssue(
                IssueSeverity.Warning,
                $"变量「{v.DisplayName}」声明了但没有任何步骤用到",
                "在步骤里用 {" + v.Key + "} 引用它，或者删掉这个变量。留着会让填值的人以为它有用",
                v.Key));
        }
    }

    private static string Label(RecipeStep step, ProcessOperation operation)
        => string.IsNullOrWhiteSpace(step.DisplayName) ? operation.DisplayName : step.DisplayName;

    private static string Text(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}
