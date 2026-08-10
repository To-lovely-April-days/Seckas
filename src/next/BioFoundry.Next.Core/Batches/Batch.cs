using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Batches;

/// <summary>批次怎么从配方展开成多行。</summary>
public enum BatchExpansion
{
    /// <summary>
    /// 逐位映射。选中的每个目标位跑一行，参数都一样。
    /// </summary>
    /// <remarks>最常用的一种：同一个反应重复做 8 个位，只为了量。</remarks>
    Positional,

    /// <summary>
    /// 全因子。挑几个变量，各给一串取值，做笛卡尔积。
    /// </summary>
    /// <remarks>
    /// 筛条件用的：温度 4 档 × 溶剂 3 种 = 12 个位。
    /// <b>只有配方开放了修改的变量才能当因子</b>——否则 DOE 会悄悄改掉
    /// 配方作者认定不该动的东西，而这正是两层模型要防的事。
    /// </remarks>
    FullFactorial,

    /// <summary>
    /// 工作单导入。一行一个样品，列名对应变量名。
    /// </summary>
    /// <remarks>上游 LIMS 或者一张 Excel 排好的表，直接贴进来。</remarks>
    Worklist
}

/// <summary>这一批的各行怎么跑。</summary>
/// <remarks>
/// <b>不是显示选项，是排程的输入。</b>并行下多行同时占用共享设备
/// （移液、称量、控温都是全台面共享的），排程要按争抢来排；
/// 串行下一次只有一行在跑，共享设备不会撞车，但总时长是各行之和。
///
/// 放在批次上而不是配方上：同一份配方，八个位赶工期时并行、
/// 复现关键实验时串行，配方本身没有变。
/// </remarks>
public enum BatchExecution
{
    /// <summary>并行。保温、静置这类等待期间共享设备让给别的行。</summary>
    Parallel,

    /// <summary>串行。一位跑完再跑下一位，互不抢占。</summary>
    Serial
}

/// <summary>批次的状态。</summary>
public enum BatchStatus
{
    /// <summary>在编。</summary>
    Draft,

    /// <summary>已发布。参数冻结，可以交给排程。</summary>
    Released
}

/// <summary>
/// 一个目标位——「哪台设备的哪一组的哪个位子」。
/// </summary>
/// <remarks>
/// 做成不可变记录：改目标位这件事在审计里应该显示成"移除 01 号位、加入 02 号位"，
/// 而不是"某个目标位的地址属性变了"。前者读得懂，后者读不懂。
///
/// <b>三段合起来才是一个完整的地址。</b>两台反应块上都有 01 号位，
/// 只说 01 号位是不够的；一台设备上也可能有两组位（过滤单元的上样位与收集位），
/// 只说 01 号位同样不够。少任何一段，指到别处去的时候不会报错。
/// </remarks>
/// <param name="InstrumentId">台面上那台设备。</param>
/// <param name="GroupId">设备上的哪一组位，对应 <see cref="ZoneGroup.Id"/>。</param>
/// <param name="Address">组里的位号，对应 <see cref="Zone.Address"/>。</param>
/// <param name="Label">给人看的说法，通常是设备实例名。存下来是为了设备改名后旧批次仍然读得懂。</param>
public sealed record BatchTarget(
    Guid Id, Guid? InstrumentId, string GroupId, string Address, string Label)
{
    public string Describe()
        => string.IsNullOrWhiteSpace(Label) ? Address : $"{Label} {Address}";
}

/// <summary>全因子里的一个因子。</summary>
/// <param name="VariableKey">哪个变量。必须是配方里开放修改的那些。</param>
/// <param name="Levels">这个变量取哪几个值。</param>
public sealed record BatchFactor(string VariableKey, IReadOnlyList<string> Levels);

/// <summary>
/// 一个批次——把配方落到具体的位置和具体的值上。
/// </summary>
/// <remarks>
/// <b>批次里没有步骤。</b>这是刻意的：操作员改不了步骤，不是因为界面把它藏了，
/// 是因为这个数据结构里根本没有存步骤的地方。权限边界和数据结构边界重合，
/// 才不会出现"界面禁用了但接口还能调"这种事。
///
/// 批次钉的是配方的**某一个版本**（<see cref="RecipeId"/>），不是配方族。
/// 配方升版之后老批次仍然指向老版本——已经跑过的批次不能因为
/// 别人改了配方而变成另一件事。
/// </remarks>
public sealed class Batch
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "批次";

    private string _name;
    private string _note = string.Empty;
    private BatchExpansion _expansion = BatchExpansion.Positional;
    private BatchExecution _execution = BatchExecution.Parallel;
    private BatchStatus _status = BatchStatus.Draft;
    private IReadOnlyDictionary<string, string> _overrides = ArgumentMap.Empty;
    private IReadOnlyDictionary<Guid, IReadOnlyDictionary<string, string>> _rowOverrides
        = new Dictionary<Guid, IReadOnlyDictionary<string, string>>();
    private IReadOnlyList<IReadOnlyDictionary<string, string>> _worklist
        = Array.Empty<IReadOnlyDictionary<string, string>>();

    public Batch(Guid id, string name, Guid recipeId, string recipeName, int recipeVersion)
    {
        Id = id;
        _name = name;
        RecipeId = recipeId;
        RecipeName = recipeName;
        RecipeVersion = recipeVersion;

        Targets.CollectionChanged += OnTargetsChanged;
        Factors.CollectionChanged += OnFactorsChanged;

        // 取消记录也要让方法变脏。不订阅的话，"取消勾了一个位子"这个动作
        // 在只改动了这张单子的时候不会被标脏，关窗口时会被无声地吞掉。
        RetiredTargets.CollectionChanged += OnRetiredChanged;
    }

    public Guid Id { get; }

    public string Name
    {
        get => _name;
        set => Set(ref _name, value);
    }

    /// <summary>引用的配方版本。不可变——换配方等于换一件事，应该新建批次。</summary>
    public Guid RecipeId { get; }

    /// <summary>配方名的快照。配方改名之后，这里仍然是当时的名字。</summary>
    public string RecipeName { get; }

    /// <summary>配方版本号的快照。</summary>
    public int RecipeVersion { get; }

    public string Note
    {
        get => _note;
        set => Set(ref _note, value);
    }

    public BatchExpansion Expansion
    {
        get => _expansion;
        set => Set(ref _expansion, value);
    }

    /// <summary>各行并行还是串行。排程的输入，不是显示选项。</summary>
    public BatchExecution Execution
    {
        get => _execution;
        set => Set(ref _execution, value);
    }

    public BatchStatus Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    /// <summary>目标位。顺序就是展开出来的行序。</summary>
    public ObservableCollection<BatchTarget> Targets { get; } = new();

    /// <summary>全因子的因子。只在 <see cref="BatchExpansion.FullFactorial"/> 下用。</summary>
    public ObservableCollection<BatchFactor> Factors { get; } = new();

    /// <summary>
    /// 取消勾选、但那一行的取值还留着的位子。
    /// </summary>
    /// <remarks>
    /// <b>连 <see cref="BatchTarget.Id"/> 一起留着，不是留一份副本。</b>
    /// 每行单独填的值按目标位的 Id 存（<see cref="RowOverrides"/>），
    /// 重新勾上时若换了个新 Id，用户刚才填的那一行就凭空没了——
    /// 而他做的动作只是"手滑取消了一下又勾回来"。
    ///
    /// <b>随方法存盘，不是只活在这一次会话里。</b>只放在界面层的话，
    /// 存盘再打开，<see cref="RowOverrides"/> 里那条记录还在，而重新勾选
    /// 会生成新的 Id——于是那一行的取值永远够不着：删不掉，也调不出来。
    ///
    /// 里面只放<b>确实有取值</b>的位子，见 <see cref="Retire"/>。
    /// </remarks>
    public ObservableCollection<BatchTarget> RetiredTargets { get; } = new();

    /// <summary>
    /// 取消勾选一个位子。
    /// </summary>
    /// <remarks>
    /// 它那一行的取值留着，重新勾上就回来（<see cref="Restore"/>）。
    ///
    /// <b>没填过东西的位子不进这张单子。</b>留下来只会让方法文件里多一条
    /// 永远用不上的记录，而"重新勾上能拿回什么"这件事，在没有取值时
    /// 本来就没有区别。
    /// </remarks>
    public void Retire(BatchTarget target)
    {
        if (!Targets.Remove(target))
        {
            return;
        }

        if (_rowOverrides.ContainsKey(target.Id))
        {
            RetiredTargets.Add(target);
        }
    }

    /// <summary>
    /// 把一个取消过的位子原样勾回来——连 Id 一起，它那一行的取值才回得来。
    /// </summary>
    /// <remarks>
    /// 按「哪台设备的哪一组的哪个位号」找，不按 Id 找：用户点的是台面上那个位子，
    /// 他并不知道有个 Id。三段缺一不可——两台反应块上都有 01 号位。
    /// </remarks>
    /// <returns>找回来的那一条；没有取消记录时返回 null，由调用方新建一个。</returns>
    public BatchTarget? Restore(Guid? instrumentId, string groupId, string address)
    {
        var found = RetiredTargets.FirstOrDefault(t =>
            t.InstrumentId == instrumentId
            && string.Equals(t.GroupId, groupId, StringComparison.Ordinal)
            && string.Equals(t.Address, address, StringComparison.Ordinal));

        if (found is null)
        {
            return null;
        }

        RetiredTargets.Remove(found);
        Targets.Add(found);

        return found;
    }

    /// <summary>把一条取消记录彻底扔掉，连它那一行的取值一起。</summary>
    /// <remarks>台面改了、那个位子再也不会回来时用它。</remarks>
    public void DropRetired(Guid targetId)
    {
        ClearRowOverrides(targetId);

        if (RetiredTargets.FirstOrDefault(t => t.Id == targetId) is { } found)
        {
            RetiredTargets.Remove(found);
        }
    }

    /// <summary>
    /// 全批统一的取值覆盖。
    /// </summary>
    /// <remarks>
    /// 「这一批换用甲苯」这类改动放这里，不用每行都填一遍。
    /// 键必须是配方里 <see cref="RecipeVariable.IsBatchEditable"/> 的变量，
    /// 否则展开时会被报成错误——这是安全区在运行前的最后一道闸。
    /// </remarks>
    public IReadOnlyDictionary<string, string> Overrides
    {
        get => _overrides;
        set
        {
            var next = ArgumentMap.Copy(value);
            if (ArgumentMap.SameContent(_overrides, next))
            {
                return;
            }

            var old = _overrides;
            _overrides = next;

            Raise(new ModelChange(AuditKind, Id, _name, nameof(Overrides),
                ArgumentMap.Format(old), ArgumentMap.Format(next)));
        }
    }

    /// <summary>改一项覆盖值。</summary>
    public void SetOverride(string key, string? value)
        => Overrides = ArgumentMap.With(_overrides, key, value);

    /// <summary>
    /// 单独某一个目标位上的取值。<b>按目标位的 Id 存，不按行号。</b>
    /// </summary>
    /// <remarks>
    /// 逐位映射的原意是"每行参数都一样，只为了量"，但平行筛选恰恰要
    /// 八个位跑八种硼酸——那是这个界面最常见的用法，不是例外。
    ///
    /// 按下标存会在删除目标位时把后面所有行的值集体串位，
    /// 而<b>串位之后每一行看起来都还是合法的</b>：位号对、值也对，
    /// 只是对错了位。这种错在跑完之前发现不了，跑完也未必发现得了。
    ///
    /// 删掉的目标位留下的那一条会成为孤儿，无害——展开时按目标位查，
    /// 查不到就用不上；而把目标位加回来时，原来填的值还在。
    /// </remarks>
    public IReadOnlyDictionary<Guid, IReadOnlyDictionary<string, string>> RowOverrides
    {
        get => _rowOverrides;
        set
        {
            var next = (value ?? new Dictionary<Guid, IReadOnlyDictionary<string, string>>())
                .ToDictionary(p => p.Key, p => ArgumentMap.Copy(p.Value));

            if (SameRows(_rowOverrides, next))
            {
                return;
            }

            var old = _rowOverrides;
            _rowOverrides = next;

            Raise(new ModelChange(AuditKind, Id, _name, nameof(RowOverrides),
                $"{old.Count} 个位有单独取值", $"{next.Count} 个位有单独取值"));
        }
    }

    /// <summary>读某一个位上这一项的值。没单独填过返回 null。</summary>
    public string? RowOverride(Guid targetId, string key)
        => _rowOverrides.TryGetValue(targetId, out var row) && row.TryGetValue(key, out var value)
            ? value
            : null;

    /// <summary>
    /// 改某一个位上的一项。
    /// </summary>
    /// <remarks>
    /// 值为空就把这一项删掉，而不是存一个空串：留着空串的话，
    /// 展开时它会盖掉配方缺省值，于是"我把它清空了"变成"这一位没有值"。
    /// 清空的本意是"回到全批统一的那个值"。
    /// </remarks>
    public void SetRowOverride(Guid targetId, string key, string? value)
    {
        var row = _rowOverrides.TryGetValue(targetId, out var found) ? found : ArgumentMap.Empty;
        var next = ArgumentMap.With(row, key, value);

        var all = new Dictionary<Guid, IReadOnlyDictionary<string, string>>(_rowOverrides);

        if (next.Count == 0)
        {
            all.Remove(targetId);
        }
        else
        {
            all[targetId] = next;
        }

        RowOverrides = all;
    }

    /// <summary>把某一个位恢复成全批统一的取值。</summary>
    public void ClearRowOverrides(Guid targetId)
    {
        if (!_rowOverrides.ContainsKey(targetId))
        {
            return;
        }

        var all = new Dictionary<Guid, IReadOnlyDictionary<string, string>>(_rowOverrides);
        all.Remove(targetId);

        RowOverrides = all;
    }

    private static bool SameRows(
        IReadOnlyDictionary<Guid, IReadOnlyDictionary<string, string>> left,
        IReadOnlyDictionary<Guid, IReadOnlyDictionary<string, string>> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        foreach (var pair in left)
        {
            if (!right.TryGetValue(pair.Key, out var other)
                || !ArgumentMap.SameContent(pair.Value, other))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 工作单。只在 <see cref="BatchExpansion.Worklist"/> 下用。一项一行，键是变量名。
    /// </summary>
    public IReadOnlyList<IReadOnlyDictionary<string, string>> Worklist
    {
        get => _worklist;
        set
        {
            var next = (value ?? Array.Empty<IReadOnlyDictionary<string, string>>())
                .Select(ArgumentMap.Copy).ToArray();

            if (_worklist.Count == next.Length
                && _worklist.Zip(next).All(pair => ArgumentMap.SameContent(pair.First, pair.Second)))
            {
                return;
            }

            var old = _worklist;
            _worklist = next;

            Raise(new ModelChange(AuditKind, Id, _name, nameof(Worklist),
                $"{old.Count} 行", $"{next.Length} 行"));
        }
    }

    public event EventHandler<ModelChangedEventArgs>? Changed;

    /// <summary>已发布的批次不该再改。</summary>
    public bool IsEditable => Status == BatchStatus.Draft;

    /// <summary>
    /// 发布。参数就此冻结，可以交给排程。
    /// </summary>
    /// <exception cref="BatchReleaseRefusedException">
    /// 没有权限，配方不可用，或者展开时有错误。
    /// </exception>
    /// <remarks>
    /// <b>闸门在这一个方法里，不在界面上。</b>
    /// 界面上的禁用按钮只是提前告诉用户结果，真正的拒绝在这里——
    /// 否则将来任何一条新的调用路径（脚本、接口、定时任务）都会绕过它，
    /// 而且绕过得悄无声息。
    /// </remarks>
    public BatchPlan Release(IIdentityContext identity, Recipe recipe, IProcessOperationCatalog catalog)
    {
        if (identity.Current is null)
        {
            throw new BatchReleaseRefusedException("没有登录，不能发布批次。");
        }

        if (!identity.Can(LabPermission.RunBatch))
        {
            throw new BatchReleaseRefusedException(
                $"{identity.Current.DisplayName} 的角色没有发布批次的权限。");
        }

        if (recipe.Id != RecipeId)
        {
            throw new BatchReleaseRefusedException(
                $"给错了配方：这个批次引用的是 {RecipeName} v{RecipeVersion}。");
        }

        if (!recipe.IsUsable)
        {
            throw new BatchReleaseRefusedException(recipe.ApprovalBroken
                ? $"配方「{recipe.Name}」在批准之后被改过，签名已经对不上。要么重新批准，要么另存为新版本。"
                : $"配方「{recipe.Name}」还没有批准放行，不能拿来跑。");
        }

        var recipeIssues = RecipeValidator.Validate(recipe, catalog);
        if (recipeIssues.FirstOrDefault(i => i.Severity == IssueSeverity.Error) is { } recipeError)
        {
            throw new BatchReleaseRefusedException($"配方本身有问题：{recipeError.Message}。{recipeError.Remedy}。");
        }

        var plan = BatchExpander.Expand(this, recipe);
        if (plan.Issues.FirstOrDefault(i => i.Severity == IssueSeverity.Error) is { } error)
        {
            throw new BatchReleaseRefusedException($"{error.Message}。{error.Remedy}。");
        }

        Status = BatchStatus.Released;
        return plan;
    }

    /// <summary>
    /// 读盘时恢复状态。<b>只有存储层该调它。</b>
    /// </summary>
    /// <remarks>
    /// 读盘不能走 <see cref="Release"/>：那会重新跑一遍权限判断和展开校验，
    /// 于是「用当年的配方发布的批次」会因为今天打开文件的人没有权限、
    /// 或者今天的驱动少了某个动词而被拒绝，历史就此消失。
    /// 也不往流水里记——恢复历史不是新发生的事。
    /// </remarks>
    public void RestoreStatus(BatchStatus status) => _status = status;

    /// <summary>退回在编。</summary>
    /// <remarks>
    /// 单独一个动作而不是让 <see cref="Status"/> 可写：
    /// 退回发布是一件需要在审计里看得见的事，不是一次属性赋值。
    /// </remarks>
    public void Reopen(string? reason = null)
    {
        if (Status == BatchStatus.Draft)
        {
            return;
        }

        Status = BatchStatus.Draft;

        Raise(new ModelChange(AuditKind, Id, _name, "退回在编", null, reason ?? "（未填写理由）"));
    }

    private void OnTargetsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            Raise(new ModelChange(AuditKind, Id, _name, "目标位", null, "整体替换"));
            return;
        }

        foreach (BatchTarget target in e.OldItems ?? Array.Empty<object>())
        {
            Raise(ModelChange.Remove("目标位", target.Id, target.Describe()));
        }

        foreach (BatchTarget target in e.NewItems ?? Array.Empty<object>())
        {
            Raise(ModelChange.Add("目标位", target.Id, target.Describe()));
        }
    }

    /// <remarks>
    /// 记成「取消勾选」/「重新勾上」，不记成"某张单子加了一条"。
    /// 审计流水是给人读的，读的人关心的是那个位子还跑不跑。
    /// </remarks>
    private void OnRetiredChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            Raise(new ModelChange(AuditKind, Id, _name, "取消勾选的位子", null, "整体替换"));
            return;
        }

        foreach (BatchTarget target in e.OldItems ?? Array.Empty<object>())
        {
            Raise(new ModelChange(
                AuditKind, Id, _name, "取消勾选的位子", target.Describe(), null));
        }

        foreach (BatchTarget target in e.NewItems ?? Array.Empty<object>())
        {
            Raise(new ModelChange(
                AuditKind, Id, _name, "取消勾选的位子", null, target.Describe()));
        }
    }

    private void OnFactorsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            Raise(new ModelChange(AuditKind, Id, _name, "因子", null, "整体替换"));
            return;
        }

        foreach (BatchFactor factor in e.OldItems ?? Array.Empty<object>())
        {
            Raise(new ModelChange(AuditKind, Id, _name, "因子",
                $"{factor.VariableKey}：{string.Join(" / ", factor.Levels)}", null));
        }

        foreach (BatchFactor factor in e.NewItems ?? Array.Empty<object>())
        {
            Raise(new ModelChange(AuditKind, Id, _name, "因子",
                null, $"{factor.VariableKey}：{string.Join(" / ", factor.Levels)}"));
        }
    }

    private void Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        var old = field;
        field = value;

        Raise(new ModelChange(AuditKind, Id, _name, property ?? string.Empty,
            ModelChange.Format(old), ModelChange.Format(value)));
    }

    private void Raise(ModelChange change)
        => Changed?.Invoke(this, new ModelChangedEventArgs(change));
}

/// <summary>批次发布被拒绝。</summary>
/// <remarks>
/// 单独一个类型，让界面能原样把原因说给用户听。
/// 拒绝必须说清楚为什么——含糊的拒绝会让人去找绕过的办法。
/// </remarks>
public sealed class BatchReleaseRefusedException : Exception
{
    public BatchReleaseRefusedException(string message) : base(message)
    {
    }
}
