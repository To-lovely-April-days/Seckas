using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Recipes;

/// <summary>
/// 配方里的一步——一条<b>模板</b>，还没有具体的值。
/// </summary>
/// <remarks>
/// 和 <see cref="ProcessStep"/> 的区别是"待代入"与"已代入"：
/// 这里的参数值可以写成 <c>{温度}</c>，展开成批次时才变成 <c>80</c>。
///
/// 两个类没有合并，是因为它们的不变式相反：
/// 配方步骤<b>允许</b>存在未解析的引用（正在编的配方本来就到处是变量），
/// 流程步骤<b>不允许</b>（拿去跑的东西必须是确定的值）。
/// 合成一个类的话，这条不变式就只能靠约定，而约定在黑灯运行里不成立。
/// </remarks>
public sealed class RecipeStep
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "配方步骤";

    private string _displayName = string.Empty;
    private IReadOnlyDictionary<string, string> _arguments = ArgumentMap.Empty;
    private TimingTolerance _tolerance = TimingTolerance.Bounded;
    private string _duration = string.Empty;
    private string _minimumDuration = string.Empty;
    private string _maximumDuration = string.Empty;
    private Guid? _instrumentId;
    private string _note = string.Empty;

    public RecipeStep(Guid id, string operationId)
    {
        Id = id;
        OperationId = operationId;

        Children.CollectionChanged += OnChildrenChanged;
    }

    public Guid Id { get; }

    /// <summary>对应 <see cref="ProcessOperation.Id"/>。</summary>
    public string OperationId { get; }

    /// <summary>
    /// 块里面的步骤。只有 <see cref="ProcessOperation.IsContainer"/> 的动词才会有。
    /// </summary>
    /// <remarks>
    /// <b>不放父指针。</b>父子两边各存一份关系，就有两处可以不同步；
    /// 移动一步时漏掉一边，树会分叉成两棵，而这种错在界面上看不出来。
    /// 要找父节点就从根遍历一次——步骤数量是几十的量级，这点开销不值得
    /// 用一个恒需维护的不变式去换。
    /// </remarks>
    public ObservableCollection<RecipeStep> Children { get; } = new();

    /// <summary>自己和全部后代，先序。改名、算哈希、校验都走这里。</summary>
    public IEnumerable<RecipeStep> SelfAndDescendants()
    {
        yield return this;

        foreach (var child in Children)
        {
            foreach (var node in child.SelfAndDescendants())
            {
                yield return node;
            }
        }
    }

    /// <summary>卡片上的一行字。可以带变量，例如 <c>用 {溶剂} 洗涤</c>。</summary>
    public string DisplayName
    {
        get => _displayName;
        set => Set(ref _displayName, value);
    }

    /// <summary>
    /// 参数模板。键对应 <see cref="OperationParameter.Key"/>，值是可带 <c>{变量}</c> 的文本。
    /// </summary>
    public IReadOnlyDictionary<string, string> Arguments
    {
        get => _arguments;
        set
        {
            var next = ArgumentMap.Copy(value);
            if (ArgumentMap.SameContent(_arguments, next))
            {
                return;
            }

            var old = _arguments;
            _arguments = next;

            Raise(nameof(Arguments), ArgumentMap.Format(old), ArgumentMap.Format(next));
        }
    }

    /// <summary>改一个参数。底下仍然是整表替换，审计拿到的是完整前后值。</summary>
    public void SetArgument(string key, string? value)
        => Arguments = ArgumentMap.With(_arguments, key, value);

    /// <summary>
    /// 超时的后果等级。
    /// </summary>
    /// <remarks>
    /// 只有它是死值，三个时长都可以是变量。等级不该由填值的人改：
    /// 「这一步超时会不会出事」是化学性质，不随批次变。
    /// </remarks>
    public TimingTolerance Tolerance
    {
        get => _tolerance;
        set => Set(ref _tolerance, value);
    }

    /// <summary>目标时长，可带变量，例如 <c>{滴加时间}</c> 或 <c>30 min</c>。</summary>
    public string Duration
    {
        get => _duration;
        set => Set(ref _duration, value);
    }

    /// <summary>时长下限。</summary>
    public string MinimumDuration
    {
        get => _minimumDuration;
        set => Set(ref _minimumDuration, value);
    }

    /// <summary>时长上限。</summary>
    public string MaximumDuration
    {
        get => _maximumDuration;
        set => Set(ref _maximumDuration, value);
    }

    /// <summary>
    /// 固定指派给某台设备。
    /// </summary>
    /// <remarks>
    /// 绝大多数步骤应当留空，由调度器按能力去挑设备（第三刀）。
    /// 填死设备等于放弃并行——同一台设备上的两个批次只能排队。
    /// 留着这个字段是因为确实存在"只能用那台"的情况（示教过的、校准过的）。
    /// </remarks>
    public Guid? InstrumentId
    {
        get => _instrumentId;
        set => Set(ref _instrumentId, value);
    }

    /// <summary>给操作与复核的人看的说明。</summary>
    public string Note
    {
        get => _note;
        set => Set(ref _note, value);
    }

    public event EventHandler<ModelChangedEventArgs>? Changed;

    /// <summary>这一步用到的全部变量名。</summary>
    public IReadOnlyList<string> References
    {
        get
        {
            var keys = new List<string>();

            void Collect(string text)
            {
                foreach (var key in new ValueTemplate(text).References)
                {
                    if (!keys.Contains(key, StringComparer.Ordinal))
                    {
                        keys.Add(key);
                    }
                }
            }

            Collect(_displayName);
            Collect(_duration);
            Collect(_minimumDuration);
            Collect(_maximumDuration);

            foreach (var value in _arguments.Values)
            {
                Collect(value);
            }

            return keys;
        }
    }

    /// <summary>把所有模板里的 <c>{oldKey}</c> 改写成 <c>{newKey}</c>。只给 <see cref="Recipe"/> 用。</summary>
    internal bool RewriteReference(string oldKey, string newKey)
    {
        var changed = false;

        changed |= Replace(ref _displayName, oldKey, newKey);
        changed |= Replace(ref _duration, oldKey, newKey);
        changed |= Replace(ref _minimumDuration, oldKey, newKey);
        changed |= Replace(ref _maximumDuration, oldKey, newKey);

        var arguments = new Dictionary<string, string>(StringComparer.Ordinal);
        var argumentsChanged = false;

        foreach (var pair in _arguments)
        {
            var text = pair.Value;
            argumentsChanged |= Replace(ref text, oldKey, newKey);
            arguments[pair.Key] = text;
        }

        if (argumentsChanged)
        {
            _arguments = arguments;
            changed = true;
        }

        return changed;
    }

    /// <summary>复制一份，用于派生新版本。理由同 <see cref="RecipeVariable.Clone"/>。</summary>
    internal RecipeStep Clone()
    {
        var copy = new RecipeStep(Id, OperationId);

        copy._displayName = _displayName;
        copy._arguments = ArgumentMap.Copy(_arguments);
        copy._tolerance = _tolerance;
        copy._duration = _duration;
        copy._minimumDuration = _minimumDuration;
        copy._maximumDuration = _maximumDuration;
        copy._instrumentId = _instrumentId;
        copy._note = _note;

        // 子步骤要一起复制。漏掉的话派生新版本会得到一个空壳循环，
        // 而外面看起来一切正常——直到跑的时候什么都没做。
        foreach (var child in Children)
        {
            copy.Children.Add(child.Clone());
        }

        return copy;
    }

    /// <summary>
    /// 只替换真正的引用，不做字符串查找替换。
    /// </summary>
    /// <remarks>
    /// 直接 <c>Replace("{a}", "{b}")</c> 会漏掉 <c>{ a }</c> 这种带空格的写法，
    /// 也会误伤转义过的 <c>{{a}}</c>。走解析器重建，两种情况都不会错。
    /// </remarks>
    private static bool Replace(ref string text, string oldKey, string newKey)
    {
        var template = new ValueTemplate(text);
        if (!template.References.Contains(oldKey, StringComparer.Ordinal))
        {
            return false;
        }

        var rebuilt = string.Concat(template.Segments.Select(s => s.IsReference
            ? "{" + (string.Equals(s.Text, oldKey, StringComparison.Ordinal) ? newKey : s.Text) + "}"
            : s.Text.Replace("{", "{{").Replace("}", "}}")));

        text = rebuilt;
        return true;
    }

    /// <summary>
    /// 子步骤的变更沿着树往上传。
    /// </summary>
    /// <remarks>
    /// 这样 <see cref="Recipe"/> 只需要盯住顶层那几步，
    /// 不必在每次增删子步骤时重新铺一遍订阅——那种"记得两处都要改"的代码
    /// 迟早会漏掉一处，而漏掉的表现是审计里少了一条记录，没人会发现。
    /// </remarks>
    private void OnChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var child in Children)
            {
                child.Changed -= OnChildChanged;
                child.Changed += OnChildChanged;
            }

            Raise("子步骤", null, "整体替换");
            return;
        }

        foreach (RecipeStep child in e.OldItems ?? Array.Empty<object>())
        {
            child.Changed -= OnChildChanged;
            Raise("子步骤", child.DisplayName, null);
        }

        foreach (RecipeStep child in e.NewItems ?? Array.Empty<object>())
        {
            child.Changed += OnChildChanged;
            Raise("子步骤", null, child.DisplayName);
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

        Raise(property ?? string.Empty, ModelChange.Format(old), ModelChange.Format(value));
    }

    private void Raise(string property, string? oldValue, string? newValue)
        => Changed?.Invoke(this, new ModelChangedEventArgs(new ModelChange(
            AuditKind, Id, _displayName, property, oldValue, newValue)));
}
