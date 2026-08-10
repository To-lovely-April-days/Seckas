using BioFoundry.Next.Core.Conditions;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>判据里的一行：某个量 和 某个值 怎么比。</summary>
public sealed class ConditionTermViewModel : ObservableObject
{
    /// <summary>
    /// 比较方式的中文说法。<b>下拉里显示这些，不显示符号</b>——
    /// 「≥」对天天用的人是常识，对一年改两次方法的工程师不是。
    /// </summary>
    /// <remarks>
    /// 顺序必须和 <see cref="ConditionComparison"/> 的成员顺序一一对应，
    /// 转换靠下标。数组而不是 IReadOnlyList：后者没有 IndexOf。
    /// </remarks>
    private static readonly string[] Names =
        ["不小于", "不大于", "等于", "不等于", "在区间内", "在区间外"];

    public static IReadOnlyList<string> ComparisonNames => Names;

    private readonly IQuantityCatalog _quantities;

    private string _quantityName;
    private ConditionComparison _comparison;
    private string _value;
    private string _secondValue;

    public ConditionTermViewModel(
        ConditionTerm term,
        IQuantityCatalog quantities,
        IReadOnlyList<string> quantityOptions,
        IReadOnlyList<VariableTokenViewModel> variableOptions)
    {
        _quantities = quantities;
        QuantityOptions = quantityOptions;
        _quantityName = term.QuantityName;
        _comparison = term.Comparison;
        _value = term.Value;
        _secondValue = term.SecondValue ?? string.Empty;

        // 每一项自带命令，不靠祖先查找——弹出层是独立视觉树，
        // $parent 走不出去，而绑定失败在 Avalonia 里是静默的。
        VariableOptions = variableOptions
            .Select(v => new VariableTokenViewModel(v.Token, new RelayCommand(() => Value = v.Token)))
            .ToList();

        RemoveCommand = new RelayCommand(() => Removed?.Invoke(this, EventArgs.Empty));
    }

    public event EventHandler? Changed;

    public event EventHandler? Removed;

    public RelayCommand RemoveCommand { get; }

    public IReadOnlyList<VariableTokenViewModel> VariableOptions { get; }

    public bool HasVariableOptions => VariableOptions.Count > 0;

    /// <summary>
    /// 挑量的下拉。
    /// </summary>
    /// <remarks>
    /// <b>放在每一项自己身上，不去问祖先。</b>这一行的模板嵌在
    /// ItemsControl 里，而 <c>$parent[...]</c> 跨不过弹出层和模板边界——
    /// 更要命的是跨不过去时绑定<b>静默失败</b>：下拉是空的，没有任何报错。
    /// 这一条在变量胶囊和 MenuFlyout 上已经各踩过一次。
    /// </remarks>
    public IReadOnlyList<string> QuantityOptions { get; }

    public IReadOnlyList<string> ComparisonOptions => ComparisonNames;

    public string QuantityName
    {
        get => _quantityName;
        set
        {
            if (Set(ref _quantityName, value ?? string.Empty))
            {
                RaiseDerived();
                Changed?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public string Comparison
    {
        get => ComparisonNames[(int)_comparison];
        set
        {
            var index = Array.IndexOf(Names, value ?? string.Empty);

            // 认不出来就什么都不做。IndexOf 找不到返回 −1，
            // 拿它去转枚举会落到第一个值——把「在区间内」悄悄变成「不小于」，
            // 而绑定在中间态传一次空值就够触发这件事。
            if (index < 0 || (ConditionComparison)index == _comparison)
            {
                return;
            }

            _comparison = (ConditionComparison)index;

            RaisePropertyChanged();
            RaiseDerived();
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public string Value
    {
        get => _value;
        set
        {
            if (Set(ref _value, value ?? string.Empty))
            {
                Changed?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public string SecondValue
    {
        get => _secondValue;
        set
        {
            if (Set(ref _secondValue, value ?? string.Empty))
            {
                Changed?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>区间才有第二个值。</summary>
    public bool HasSecondValue
        => _comparison is ConditionComparison.Between or ConditionComparison.Outside;

    /// <summary>单位跟着量走，不让人填——填的和目录里的对不上，校验就成了摆设。</summary>
    public string? Unit => Quantity?.Unit;

    public bool HasUnit => !string.IsNullOrWhiteSpace(Unit);

    /// <summary>这个量什么时候才有值。分析类的要提醒一句。</summary>
    public string? SourceHint => Quantity?.Source switch
    {
        QuantitySource.Analysis => "要先跑过一步分析才有值",
        QuantitySource.Tally => "调度器自己记的账，不需要设备",
        _ => null
    };

    public bool HasSourceHint => SourceHint is not null;

    /// <summary>目录里没有这个量。多半是方法来自装了别的驱动的机器。</summary>
    public bool IsUnknownQuantity => Quantity is null && !string.IsNullOrWhiteSpace(_quantityName);

    private Quantity? Quantity => _quantities.FindByName(_quantityName);

    public ConditionTerm ToTerm()
        => new(_quantityName, _comparison, _value, HasSecondValue ? _secondValue : null);

    private void RaiseDerived()
    {
        RaisePropertyChanged(nameof(HasSecondValue));
        RaisePropertyChanged(nameof(Unit));
        RaisePropertyChanged(nameof(HasUnit));
        RaisePropertyChanged(nameof(SourceHint));
        RaisePropertyChanged(nameof(HasSourceHint));
        RaisePropertyChanged(nameof(IsUnknownQuantity));
    }
}
