using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Processes;

namespace BioFoundry.Next.Core.Recipes;

/// <summary>配方的生命周期状态。</summary>
public enum RecipeStatus
{
    /// <summary>在编。随便改。</summary>
    Draft,

    /// <summary>已提交复核。还能改，但改了要重新提交。</summary>
    InReview,

    /// <summary>已批准。可以被批次引用。<b>不该再改</b>——要改就派生新版本。</summary>
    Approved,

    /// <summary>已停用。历史批次仍然指向它，所以不能删，只能停用。</summary>
    Retired
}

/// <summary>
/// 一份配方——加了变量的工序模板。
/// </summary>
/// <remarks>
/// <b>配方与批次分成两层，是为了把"谁能改什么"变成结构而不是规矩。</b>
///
/// 配方是方法工程师的领域：步骤顺序、时序等级、安全动作、哪些参数允许被改。
/// 批次是操作员的领域：在配方划出的安全区里填值、选目标位、跑。
/// 两层之间只有一条接缝——变量。除此之外操作员碰不到配方的任何东西，
/// 不是因为界面藏起来了，是因为批次这个数据结构里根本没有那些字段。
///
/// 一份配方对应<b>一个加工对象</b>（一个反应位，或一条流路）。
/// 多个对象的情形由批次展开出多行，而不是在配方里写多条泳道——
/// 那样每加一个反应位就要改配方，配方就不再是模板了。
/// </remarks>
public sealed class Recipe : ISignableContent
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "配方";

    private readonly List<ApprovalSignature> _signatures = new();

    private string _name;
    private string _description = string.Empty;
    private ProcessSubjectKind _subject = ProcessSubjectKind.Vessel;
    private RecipeStatus _status = RecipeStatus.Draft;

    public Recipe(Guid id, Guid familyId, string name, int version = 1)
    {
        Id = id;
        FamilyId = familyId;
        Version = version;
        _name = name;

        Variables.CollectionChanged += OnVariablesChanged;
        Steps.CollectionChanged += OnStepsChanged;
    }

    /// <summary>这个<b>版本</b>的标识。批次钉的是它，不是 <see cref="FamilyId"/>。</summary>
    /// <remarks>
    /// 批次必须指向确定的版本，否则"这批是按哪个配方跑的"就没有答案。
    /// 配方升版之后老批次仍然指向老版本，这是对的：
    /// 已经跑过的批次不能因为别人改了配方而变成另一件事。
    /// </remarks>
    public Guid Id { get; }

    /// <summary>跨版本不变的族标识。「这还是同一份配方的第几版」靠它回答。</summary>
    public Guid FamilyId { get; }

    /// <summary>版本号，族内单调递增。</summary>
    public int Version { get; }

    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    public string Description
    {
        get => _description;
        set => Set(ref _description, value);
    }

    /// <summary>批式还是流动。决定展开时目标位是反应位还是流路。</summary>
    public ProcessSubjectKind Subject
    {
        get => _subject;
        set => Set(ref _subject, value);
    }

    public RecipeStatus Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    /// <summary>变量声明。顺序就是界面上的顺序。</summary>
    public ObservableCollection<RecipeVariable> Variables { get; } = new();

    /// <summary>步骤模板。顺序就是执行顺序。</summary>
    public ObservableCollection<RecipeStep> Steps { get; } = new();

    /// <summary>已有的签名，从旧到新。</summary>
    public IReadOnlyList<ApprovalSignature> Signatures => _signatures;

    public event EventHandler<ModelChangedEventArgs>? Changed;

    /// <summary>可以编辑。已批准和已停用的配方不该再动。</summary>
    public bool IsEditable => Status is RecipeStatus.Draft or RecipeStatus.InReview;

    /// <summary>可以被批次引用。</summary>
    public bool IsUsable => Status == RecipeStatus.Approved && !ApprovalBroken;

    /// <summary>
    /// 标着已批准，但内容和签名对不上了。
    /// </summary>
    /// <remarks>
    /// <b>这里做的是防篡改<i>发现</i>，不是防篡改<i>阻止</i>。</b>
    ///
    /// 阻止的做法是在每个 setter 上判状态然后抛异常。那要求每一个新加的字段、
    /// 每一个新加的子对象都记得加这道判断，漏一个就有一条静默的绕过路径，
    /// 而且漏了不会有任何症状。
    ///
    /// 改成绑内容哈希之后，漏不了：只要内容变了哈希就变，签名立刻对不上。
    /// 这也正是电子签名在现实里的运作方式——它证明的是"签的时候内容长这样"，
    /// 从来不是"内容不会变"。
    ///
    /// 发现之后要真的挡住路：校验器报错误，批次发布拒绝，界面显亮。
    /// </remarks>
    public bool ApprovalBroken
    {
        get
        {
            if (Status != RecipeStatus.Approved)
            {
                return false;
            }

            var hash = Signing.ComputeHash(this);
            return !_signatures.Any(s => s.Meaning == SignatureMeaning.Approved && s.Matches(hash));
        }
    }

    public RecipeVariable? FindVariable(string key)
        => Variables.FirstOrDefault(v => string.Equals(v.Key, key, StringComparison.Ordinal));

    /// <summary>
    /// 全部步骤，含块里面的，先序。
    /// </summary>
    /// <remarks>
    /// 凡是"对每一步做点什么"的地方都必须走这里，不能直接遍历
    /// <see cref="Steps"/>——那只有顶层。漏掉的表现都是安静的：
    /// 改名漏掉块里的引用、算哈希漏掉块里的改动（签名不失效）、
    /// 校验漏掉块里没填全的参数（跑到那一步才炸）。
    /// </remarks>
    public IEnumerable<RecipeStep> AllSteps => Steps.SelectMany(s => s.SelfAndDescendants());

    public RecipeStep? FindStep(Guid id) => AllSteps.FirstOrDefault(s => s.Id == id);

    /// <summary>找一步的直接上级。顶层的返回 null。</summary>
    /// <remarks>没有父指针，从根找一遍。理由见 <see cref="RecipeStep.Children"/>。</remarks>
    public RecipeStep? FindParent(RecipeStep step)
        => AllSteps.FirstOrDefault(s => s.Children.Contains(step));

    /// <summary>这一步所在的那一层。移动、删除都要先拿到它。</summary>
    public IList<RecipeStep> SiblingsOf(RecipeStep step)
        => FindParent(step)?.Children ?? (IList<RecipeStep>)Steps;

    /// <summary>批次可以填的变量。批次编辑器只该看见这些。</summary>
    public IEnumerable<RecipeVariable> BatchEditableVariables
        => Variables.Where(v => v.IsBatchEditable);

    /// <summary>批次必须填的变量。缺一个就不能发布。</summary>
    public IEnumerable<RecipeVariable> RequiredVariables
        => Variables.Where(v => v.IsRequired);

    /// <summary>
    /// 给变量改名，同时重写所有引用它的步骤模板。
    /// </summary>
    /// <remarks>
    /// 唯一允许改 <see cref="RecipeVariable.Key"/> 的路径。
    /// 直接改字段会留下指向不存在变量的 <c>{旧名}</c>，
    /// 而且展开之前不会有任何症状。
    /// </remarks>
    /// <returns>改写了多少个步骤。</returns>
    public int RenameVariable(string oldKey, string newKey)
    {
        if (string.Equals(oldKey, newKey, StringComparison.Ordinal))
        {
            return 0;
        }

        if (FindVariable(oldKey) is not { } variable)
        {
            throw new InvalidOperationException($"没有名为「{oldKey}」的变量。");
        }

        if (FindVariable(newKey) is not null)
        {
            throw new InvalidOperationException($"已经有一个名为「{newKey}」的变量了。");
        }

        var rewritten = 0;
        foreach (var step in AllSteps)
        {
            if (step.RewriteReference(oldKey, newKey))
            {
                rewritten++;
            }
        }

        var change = variable.RenameTo(newKey);
        Raise(new ModelChange(
            AuditKind, Id, _name, "变量改名",
            change.OldValue, $"{change.NewValue}（改写了 {rewritten} 个步骤）"));

        return rewritten;
    }

    /// <summary>作者签名。谁写的，签了才算数。</summary>
    public ApprovalSignature SignAsAuthor(IIdentityContext identity, DateTimeOffset at, string? reason = null)
    {
        var signature = Signing.Sign(identity, at, SignatureMeaning.Authored, this, _signatures, reason);
        AddSignature(signature);
        return signature;
    }

    /// <summary>提交复核。</summary>
    public void SubmitForReview()
    {
        if (Status != RecipeStatus.Draft)
        {
            throw new InvalidOperationException($"只有草稿能提交复核，当前是{StatusName(Status)}。");
        }

        Status = RecipeStatus.InReview;
    }

    /// <summary>
    /// 批准放行。
    /// </summary>
    /// <exception cref="SigningRefusedException">没有权限，或者签名人就是作者。</exception>
    /// <remarks>
    /// 职责分离由 <see cref="Signing.Sign"/> 拒绝，不在这里重复判——
    /// 判两遍意味着将来会有一遍忘了跟着改。
    /// </remarks>
    public ApprovalSignature Approve(IIdentityContext identity, DateTimeOffset at, string? reason = null)
    {
        if (Status is not (RecipeStatus.Draft or RecipeStatus.InReview))
        {
            throw new InvalidOperationException($"{StatusName(Status)}的配方不能再批准。");
        }

        var signature = Signing.Sign(identity, at, SignatureMeaning.Approved, this, _signatures, reason);
        AddSignature(signature);
        Status = RecipeStatus.Approved;
        return signature;
    }

    /// <summary>停用。历史批次还指着它，所以只停用不删除。</summary>
    public void Retire() => Status = RecipeStatus.Retired;

    /// <summary>
    /// 读盘时恢复状态与签名。<b>只有存储层该调它。</b>
    /// </summary>
    /// <remarks>
    /// 存在的理由是：读盘<b>不能</b>走 <see cref="Approve"/>。
    /// 走 Approve 会当场重新签一次名——署上今天打开文件的人、今天的时间，
    /// 把当年那次批准抹掉。「打开一次文件就改一次历史」是审计里最不能有的事。
    ///
    /// 也不走属性 setter，因此不会往流水里记一条"状态变成已批准"：
    /// 恢复历史不是新发生的事。
    /// </remarks>
    public void RestoreApproval(RecipeStatus status, IEnumerable<ApprovalSignature> signatures)
    {
        _status = status;

        _signatures.Clear();
        _signatures.AddRange(signatures);
    }

    /// <summary>
    /// 派生下一个版本。
    /// </summary>
    /// <remarks>
    /// 已批准的配方要改，走这条路。变量与步骤的 Id 原样保留，
    /// 好让界面能把 v3 和 v4 摆在一起逐条对比——
    /// 重新生成 Id 的话，一次改动会显示成"删了 20 步、加了 20 步"。
    /// </remarks>
    public Recipe CreateNextVersion(Guid newId)
    {
        var next = new Recipe(newId, FamilyId, _name, Version + 1);

        // 直接写字段而不是走 setter：派生不是"用户改了什么"，
        // 记进流水只会把"派生了新版本"这一件事淹没在噪音里。
        next._description = _description;
        next._subject = _subject;

        foreach (var variable in Variables)
        {
            next.Variables.Add(variable.Clone());
        }

        foreach (var step in Steps)
        {
            next.Steps.Add(step.Clone());
        }

        return next;
    }

    /// <summary>
    /// 参与签名的规范化内容。
    /// </summary>
    /// <remarks>
    /// 收进来的必须是"改了就该让签名失效"的东西：名字、加工对象、
    /// 每个变量的完整声明（含边界——放宽上限就是放宽安全区，那必须重新批准）、
    /// 每一步的动词、参数、时序。
    ///
    /// 不收 <see cref="Status"/> 和 <see cref="Signatures"/>：批准这个动作本身
    /// 会改状态、会追加签名，收进去的话签名一落地就自我失效。
    /// 也不收版本号之外的任何随时间变化的量。
    /// </remarks>
    public string ToCanonicalString()
    {
        var builder = new StringBuilder();

        Field(builder, "recipe", Id.ToString("D"), FamilyId.ToString("D"),
            Version.ToString(CultureInfo.InvariantCulture), _name, _description, _subject.ToString());

        foreach (var v in Variables)
        {
            Field(builder, "var", v.Key, v.DisplayName, v.Kind.ToString(), v.Unit, v.DefaultValue,
                Number(v.Minimum), Number(v.Maximum), string.Join(GroupSeparator, v.Choices),
                v.IsBatchEditable ? "1" : "0", v.IsRequired ? "1" : "0", v.Note);
        }

        // 带上层级。把一步拖进/拖出循环块，别的什么都没改，
        // 但它从"做一次"变成了"做三次"——那必须让签名失效。
        void WriteStep(RecipeStep s, int depth)
        {
            // 参数表按名字排序。字典遍历顺序不保证稳定，
            // 不排的话同一份配方在两台机器上会算出两个哈希，
            // 签名会莫名其妙地失效，然后所有人学会无视失效提示。
            var arguments = string.Join(GroupSeparator, s.Arguments
                .OrderBy(p => p.Key, StringComparer.Ordinal)
                .Select(p => $"{p.Key}={p.Value}"));

            Field(builder, "step", depth.ToString(CultureInfo.InvariantCulture),
                s.Id.ToString("D"), s.OperationId, s.DisplayName,
                s.Tolerance.ToString(), s.Duration, s.MinimumDuration, s.MaximumDuration,
                s.InstrumentId?.ToString("D") ?? string.Empty, s.Note, arguments);

            foreach (var child in s.Children)
            {
                WriteStep(child, depth + 1);
            }
        }

        foreach (var s in Steps)
        {
            WriteStep(s, 0);
        }

        return builder.ToString();
    }

    /// <summary>
    /// 字段分隔符。
    /// </summary>
    /// <remarks>
    /// 用控制字符而不是逗号或竖线：用户输入里不可能出现它们，
    /// 所以不存在“把分隔符打进备注里就能凑出另一份相同哈希的配方”这种事。
    /// </remarks>
    private const char UnitSeparator = '\u001f';

    /// <summary>记录分隔符。</summary>
    private const char RecordSeparator = '\u001e';

    /// <summary>组分隔符。用在字段内部的列表上（候选值、参数表）。</summary>
    private const char GroupSeparator = '\u001d';

    private static void Field(StringBuilder builder, params string[] parts)
    {
        for (var i = 0; i < parts.Length; i++)
        {
            if (i > 0)
            {
                builder.Append(UnitSeparator);
            }

            builder.Append(parts[i]);
        }

        builder.Append(RecordSeparator);
    }

    private static string Number(double? value)
        => value?.ToString("R", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string StatusName(RecipeStatus status) => status switch
    {
        RecipeStatus.Draft => "草稿",
        RecipeStatus.InReview => "复核中",
        RecipeStatus.Approved => "已批准",
        RecipeStatus.Retired => "已停用",
        _ => status.ToString()
    };

    private void AddSignature(ApprovalSignature signature)
    {
        _signatures.Add(signature);

        Raise(new ModelChange(
            AuditKind, Id, _name, "签名", null,
            $"{signature.ActorName}：{MeaningName(signature.Meaning)}"));
    }

    private static string MeaningName(SignatureMeaning meaning) => meaning switch
    {
        SignatureMeaning.Authored => "编写",
        SignatureMeaning.Reviewed => "复核",
        SignatureMeaning.Approved => "批准放行",
        _ => meaning.ToString()
    };

    private void OnVariablesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var variable in Variables)
            {
                variable.Changed -= OnChildChanged;
                variable.Changed += OnChildChanged;
            }

            Raise(new ModelChange(AuditKind, Id, _name, "变量列表", null, "整体替换"));
            return;
        }

        foreach (RecipeVariable variable in e.OldItems ?? Array.Empty<object>())
        {
            variable.Changed -= OnChildChanged;
            Raise(ModelChange.Remove(RecipeVariable.AuditKind, variable.Id, variable.DisplayName));
        }

        foreach (RecipeVariable variable in e.NewItems ?? Array.Empty<object>())
        {
            variable.Changed += OnChildChanged;
            Raise(ModelChange.Add(RecipeVariable.AuditKind, variable.Id, variable.DisplayName));
        }
    }

    private void OnStepsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var step in Steps)
            {
                step.Changed -= OnChildChanged;
                step.Changed += OnChildChanged;
            }

            Raise(new ModelChange(AuditKind, Id, _name, "步骤列表", null, "整体替换"));
            return;
        }

        foreach (RecipeStep step in e.OldItems ?? Array.Empty<object>())
        {
            step.Changed -= OnChildChanged;
            Raise(ModelChange.Remove(RecipeStep.AuditKind, step.Id, step.DisplayName));
        }

        foreach (RecipeStep step in e.NewItems ?? Array.Empty<object>())
        {
            step.Changed += OnChildChanged;
            Raise(ModelChange.Add(RecipeStep.AuditKind, step.Id, step.DisplayName));
        }
    }

    private void OnChildChanged(object? sender, ModelChangedEventArgs e)
        => Changed?.Invoke(this, e);

    private void Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        var old = field;
        field = value;

        Raise(new ModelChange(
            AuditKind, Id, _name, property ?? string.Empty,
            ModelChange.Format(old), ModelChange.Format(value)));
    }

    private void Raise(ModelChange change)
        => Changed?.Invoke(this, new ModelChangedEventArgs(change));
}
