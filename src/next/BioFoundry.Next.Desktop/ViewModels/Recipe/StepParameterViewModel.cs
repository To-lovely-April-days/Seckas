using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Conditions;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>
/// 底部参数面板里的一行：一个可填的参数。
/// </summary>
/// <remarks>
/// 行的内容来自动词的<b>参数声明</b>（第二刀加的），不是手写的表单。
/// 拖进来一步「滴加」，该填的格子——加什么、加多少、多久加完、内温守在哪——
/// 立刻自己摆出来。这就是「把 SOP 抽象成模块」在界面上的兑现。
///
/// 值可以是字面量，也可以是 <c>{变量}</c>。<b>「插入变量」不是锦上添花</b>：
/// 想让某个参数可以被批次安全地改，唯一的办法就是把它提成变量再引用，
/// 所以这个入口必须就在填值的地方，不能藏在别处。
/// </remarks>
public sealed class StepParameterViewModel : ObservableObject
{
    private readonly Func<string> _read;
    private readonly Action<string> _write;

    public StepParameterViewModel(
        string key,
        string displayName,
        ValueKind kind,
        string? unit,
        bool isRequired,
        string? note,
        IReadOnlyList<string> choices,
        IReadOnlyList<string> variableOptions,
        Func<string> read,
        Action<string> write)
    {
        Key = key;
        DisplayName = displayName;
        Kind = kind;
        Unit = unit;
        IsRequired = isRequired;
        Note = note;
        Choices = new ObservableCollection<string>(choices);

        _read = read;
        _write = write;

        // 每个变量项自带命令，不靠祖先查找。
        // 弹出层（Flyout）是独立的视觉树，$parent[...] 走不出去——
        // 而绑定失败在 Avalonia 里是**静默的**，点了没反应，也不会有任何日志。
        foreach (var token in variableOptions)
        {
            var captured = token;
            VariableOptions.Add(new VariableTokenViewModel(
                captured, new RelayCommand(() => Value = captured)));
        }
    }

    public string Key { get; }

    public string DisplayName { get; }

    public ValueKind Kind { get; }

    public string? Unit { get; }

    public bool HasUnit => !string.IsNullOrWhiteSpace(Unit);

    public bool IsRequired { get; }

    public string? Note { get; }

    public bool HasNote => !string.IsNullOrWhiteSpace(Note);

    /// <summary>选项类的候选。空表示不是选项类。</summary>
    public ObservableCollection<string> Choices { get; }

    /// <summary>可以插进来的变量引用，形如 <c>{反应温度}</c>。</summary>
    public ObservableCollection<VariableTokenViewModel> VariableOptions { get; } = new();

    public bool HasVariableOptions => VariableOptions.Count > 0;

    /// <summary>判据类的参数，用专门的行编辑器。</summary>
    public ConditionEditorViewModel? Condition { get; private set; }

    public bool IsCondition => Condition is not null;

    /// <summary>用下拉选值（候选是死的），还是用输入框（可以写变量）。</summary>
    public bool IsChoice => !IsCondition && Choices.Count > 0;

    public bool IsFreeText => !IsCondition && !IsChoice;

    /// <summary>
    /// 挂上判据编辑器。
    /// </summary>
    /// <remarks>
    /// 构造之后再挂，是因为编辑器要拿这一行的读写通道，
    /// 而那两个委托在构造函数里才凑齐。走同一个通道的好处是
    /// 撤销、合并、审计一行都不用改——判据在模型那边仍然只是一个字符串。
    /// </remarks>
    public void AttachCondition(IQuantityCatalog quantities)
        => Condition = new ConditionEditorViewModel(
            quantities, VariableOptions.ToList(), _read, v => Value = v);

    public string Value
    {
        get => _read();
        set
        {
            if (string.Equals(_read(), value, StringComparison.Ordinal))
            {
                return;
            }

            _write(value ?? string.Empty);
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(IsEmpty));
            RaisePropertyChanged(nameof(IsMissingRequired));
        }
    }

    public bool IsEmpty => string.IsNullOrWhiteSpace(Value);

    /// <summary>必填却空着。界面上把标签标红——错误要出现在填它的地方。</summary>
    public bool IsMissingRequired => IsRequired && IsEmpty;

    /// <summary>模型那边被别的路径改了，重新读一遍。</summary>
    public void Reload()
    {
        RaisePropertyChanged(nameof(Value));
        RaisePropertyChanged(nameof(IsEmpty));
        RaisePropertyChanged(nameof(IsMissingRequired));

        // 判据编辑器拿的是拆开之后的结构，值被别的路径改了（撤销、换步骤）
        // 就得整个重读——不重读的话，撤销之后屏幕上还是撤销前那几行，
        // 而下一次改动会以那几行为准，把刚撤销掉的判据写回去。
        Condition?.Reload();
    }
}

/// <summary>「插入变量」菜单里的一项。自带命令，所以放进任何弹出层都能用。</summary>
public sealed class VariableTokenViewModel
{
    public VariableTokenViewModel(string token, RelayCommand command)
    {
        Token = token;
        Command = command;
    }

    /// <summary>形如 <c>{反应温度}</c>。</summary>
    public string Token { get; }

    public RelayCommand Command { get; }
}
