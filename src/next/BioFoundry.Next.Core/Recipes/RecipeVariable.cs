using System.Runtime.CompilerServices;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Recipes;

/// <summary>
/// 配方里的一个变量。
/// </summary>
/// <remarks>
/// <b>这是整个产品的支点。</b>
///
/// 客户的工程师现在不敢自己改方法，不是因为不懂化学，是因为改哪儿都可能出事，
/// 而软件不告诉他哪儿能改。<see cref="IsBatchEditable"/> 就是把"能改的地方"
/// 从口头约定变成模型里的一位——写方法的人明确划出安全区，
/// 用方法的人在安全区里改，越界的事情根本没有入口。
///
/// 这一位只有在**同时给出边界**时才有意义。所以校验器强制要求：
/// 可改的数值必须有上下限，可改的选项必须有候选。
/// 没有边界的"可改"等于没有安全区，只是把责任转移给了用户。
/// </remarks>
public sealed class RecipeVariable
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "配方变量";

    private string _displayName;
    private ValueKind _kind;
    private string _unit = string.Empty;
    private string _defaultValue = string.Empty;
    private double? _minimum;
    private double? _maximum;
    private IReadOnlyList<string> _choices = Array.Empty<string>();
    private bool _isBatchEditable;
    private bool _isRequired;
    private string _note = string.Empty;

    public RecipeVariable(Guid id, string key, string displayName, ValueKind kind)
    {
        Id = id;
        Key = key;
        _displayName = displayName;
        _kind = kind;
    }

    /// <summary>稳定标识。改名换姓之后审计还能连上同一个变量。</summary>
    public Guid Id { get; }

    /// <summary>
    /// 步骤模板里 <c>{…}</c> 引用的名字。
    /// </summary>
    /// <remarks>
    /// 只能通过 <see cref="Recipe.RenameVariable"/> 改。那条路径会同时重写
    /// 所有引用它的步骤模板；直接改这里会留下一堆指向不存在变量的 <c>{旧名}</c>，
    /// 而且不报错——展开时才发现，那时候批次已经建好了。
    /// </remarks>
    public string Key { get; private set; }

    public string DisplayName
    {
        get => _displayName;
        set => Set(ref _displayName, value);
    }

    public ValueKind Kind
    {
        get => _kind;
        set => Set(ref _kind, value);
    }

    /// <summary>单位，例如 <c>°C</c> <c>mL</c> <c>rpm</c>。时长变量填 <c>min</c> 这类，纯数字按它换算。</summary>
    public string Unit
    {
        get => _unit;
        set => Set(ref _unit, value);
    }

    /// <summary>
    /// 缺省值。<see cref="IsRequired"/> 为真时留空——那种变量必须由批次给出。
    /// </summary>
    public string DefaultValue
    {
        get => _defaultValue;
        set => Set(ref _defaultValue, value);
    }

    /// <summary>数值下限。<see cref="IsBatchEditable"/> 且为数值类型时必填。</summary>
    public double? Minimum
    {
        get => _minimum;
        set => Set(ref _minimum, value);
    }

    /// <summary>数值上限。</summary>
    public double? Maximum
    {
        get => _maximum;
        set => Set(ref _maximum, value);
    }

    /// <summary>
    /// 候选值。<see cref="ValueKind.Choice"/> 才用得上。
    /// </summary>
    /// <remarks>
    /// 整表替换而不是逐项增删：审计要拿到完整的前后值，
    /// 而"候选里少了一项"这件事，只有对比整张表才看得出来。
    /// </remarks>
    public IReadOnlyList<string> Choices
    {
        get => _choices;
        set => SetList(ref _choices, value ?? Array.Empty<string>());
    }

    /// <summary>
    /// 批次里可以改。这就是"安全的修改区域"。
    /// </summary>
    public bool IsBatchEditable
    {
        get => _isBatchEditable;
        set => Set(ref _isBatchEditable, value);
    }

    /// <summary>
    /// 必须由批次给出值，配方里不预设。
    /// </summary>
    /// <remarks>
    /// 底物、投料量、批号这类"每批都不一样"的东西属于这一类。
    /// 它蕴含 <see cref="IsBatchEditable"/>——不可改却又必须由批次给出，
    /// 意味着这个配方永远跑不起来。校验器会把这种组合报成错误，
    /// 而不是在这里悄悄替用户勾上：勾选框自己会动的界面，用户就不再相信它了。
    /// </remarks>
    public bool IsRequired
    {
        get => _isRequired;
        set => Set(ref _isRequired, value);
    }

    /// <summary>
    /// 给填值的人看的一句话。
    /// </summary>
    /// <remarks>
    /// 「为什么是这个范围」比「范围是多少」更能防止误操作。
    /// 目标用户不是天天用这个软件的人，写清楚一次，省掉一次电话。
    /// </remarks>
    public string Note
    {
        get => _note;
        set => Set(ref _note, value);
    }

    public event EventHandler<ModelChangedEventArgs>? Changed;

    /// <summary>只给 <see cref="Recipe"/> 用。改名同时重写引用是它的责任。</summary>
    internal ModelChange RenameTo(string newKey)
    {
        var old = Key;
        Key = newKey;

        var change = new ModelChange(
            AuditKind, Id, _displayName, nameof(Key), old, newKey);

        Changed?.Invoke(this, new ModelChangedEventArgs(change));
        return change;
    }

    /// <summary>
    /// 复制一份，用于派生新版本。Id 与 Key 都保留，好让两个版本能对着比。
    /// </summary>
    /// <remarks>
    /// 直接写字段、绕开 <see cref="Changed"/>：复制不是"用户改了什么"，
    /// 记进流水只会把版本派生的那一刻淹没在几十条噪音里。
    /// 派生这件事本身由 <see cref="Recipe.CreateNextVersion"/> 记一条。
    /// </remarks>
    internal RecipeVariable Clone()
    {
        var copy = new RecipeVariable(Id, Key, _displayName, _kind);

        copy._unit = _unit;
        copy._defaultValue = _defaultValue;
        copy._minimum = _minimum;
        copy._maximum = _maximum;
        copy._choices = _choices.ToArray();
        copy._isBatchEditable = _isBatchEditable;
        copy._isRequired = _isRequired;
        copy._note = _note;

        return copy;
    }

    private void Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        var old = field;
        field = value;

        Changed?.Invoke(this, new ModelChangedEventArgs(new ModelChange(
            AuditKind, Id, _displayName, property ?? string.Empty,
            ModelChange.Format(old), ModelChange.Format(value))));
    }

    private void SetList(
        ref IReadOnlyList<string> field, IReadOnlyList<string> value,
        [CallerMemberName] string? property = null)
    {
        if (field.SequenceEqual(value, StringComparer.Ordinal))
        {
            return;
        }

        var old = field;
        field = value.ToArray();

        Changed?.Invoke(this, new ModelChangedEventArgs(new ModelChange(
            AuditKind, Id, _displayName, property ?? string.Empty,
            string.Join(" / ", old), string.Join(" / ", field))));
    }
}
