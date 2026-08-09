using System.Globalization;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Desktop.Mvvm;
using CoreRecipe = BioFoundry.Next.Core.Recipes.Recipe;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>
/// 右栏下半部分的变量编辑器。
/// </summary>
/// <remarks>
/// 做成常驻面板而不是弹窗。编配方时改变量是高频动作——
/// 每改一次弹一次窗，等于每改一次就把步骤表遮住一次，
/// 而"改完变量马上看步骤里的引用变了没有"正是这里最需要的反馈。
///
/// <b>「批次可覆盖」勾上之后，上下限就变成必填。</b>
/// 这一条不在这里拦，交给校验器报错误——界面上勾选框自己会动、
/// 或者弹出"请先填范围"的对话框，都会让人不再相信这个勾选框。
/// 规矩是：界面负责说明白，校验器负责挡住。
/// </remarks>
public sealed class VariableEditorViewModel : ObservableObject
{
    private readonly CoreRecipe _recipe;
    private readonly RecipeVariable _model;
    private readonly EditStack _edits;
    private readonly Action _changed;

    private string _key;
    private string? _keyError;

    public VariableEditorViewModel(
        CoreRecipe recipe, RecipeVariable model, EditStack edits, Action changed)
    {
        _recipe = recipe;
        _model = model;
        _edits = edits;
        _changed = changed;
        _key = model.Key;

        RenameCommand = new RelayCommand(Rename, () => _key != _model.Key);
    }

    public RecipeVariable Model => _model;

    /// <summary>
    /// 变量名。改名要按一下按钮才生效。
    /// </summary>
    /// <remarks>
    /// 不做成"输入即改名"：改名会重写所有步骤模板里的引用，
    /// 边打字边改的话，打到一半的名字会被写进几十个步骤里。
    /// </remarks>
    public string Key
    {
        get => _key;
        set
        {
            if (Set(ref _key, value))
            {
                KeyError = Validate(value);
                RenameCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string? KeyError
    {
        get => _keyError;
        private set
        {
            if (Set(ref _keyError, value))
            {
                RaisePropertyChanged(nameof(HasKeyError));
            }
        }
    }

    public bool HasKeyError => _keyError is not null;

    public RelayCommand RenameCommand { get; }

    public string DisplayName
    {
        get => _model.DisplayName;
        set => Edit("改显示名", _model.DisplayName, value ?? string.Empty,
            v => _model.DisplayName = v, "DisplayName");
    }

    public IReadOnlyList<string> KindOptions { get; } =
        Enum.GetValues<ValueKind>().Select(k => k.ToDisplayName()).ToList();

    public string Kind
    {
        get => _model.Kind.ToDisplayName();
        set
        {
            // 匹配不上就什么都不做。FirstOrDefault 找不到时返回枚举的第一个值，
            // 那会把类型悄悄改成「数值」——绑定在中间态传一次空值就够毁掉一个变量。
            var match = Enum.GetValues<ValueKind>()
                .Where(k => k.ToDisplayName() == value)
                .Select(k => (ValueKind?)k)
                .FirstOrDefault();

            if (match is { } kind)
            {
                Edit("改变量类型", _model.Kind, kind, v => _model.Kind = v, "Kind");
            }
        }
    }

    /// <summary>数值和时长才有上下限。</summary>
    public bool IsNumeric => _model.Kind.IsNumeric();

    /// <summary>选项类才有候选。</summary>
    public bool HasChoices => _model.Kind.HasChoices();

    /// <summary>这个类型的校验说明。<b>"这里不查"要明说出来</b>，否则用户以为有校验。</summary>
    public string? KindHint => _model.Kind switch
    {
        ValueKind.Zone => "位号真伪由运行前检查对着具体台面查。配方不知道要跑在哪个台面上，这一层只查非空",
        ValueKind.Material => "物料库还没接进来，这一项填错了软件发现不了。要求写在下面的说明里",
        _ => null
    };

    public bool HasKindHint => KindHint is not null;

    public string Unit
    {
        get => _model.Unit;
        set => Edit("改单位", _model.Unit, value ?? string.Empty, v => _model.Unit = v, "Unit");
    }

    public string DefaultValue
    {
        get => _model.DefaultValue;
        set => Edit("改默认值", _model.DefaultValue, value ?? string.Empty,
            v => _model.DefaultValue = v, "DefaultValue");
    }

    public string Minimum
    {
        get => Number(_model.Minimum);
        set => Edit("改下限", _model.Minimum, ParseNumber(value), v => _model.Minimum = v, "Minimum");
    }

    public string Maximum
    {
        get => Number(_model.Maximum);
        set => Edit("改上限", _model.Maximum, ParseNumber(value), v => _model.Maximum = v, "Maximum");
    }

    /// <summary>候选值，一行一个。整表替换——审计要拿到完整的前后值。</summary>
    public string Choices
    {
        get => string.Join(Environment.NewLine, _model.Choices);
        set
        {
            var next = (value ?? string.Empty)
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            if (_model.Choices.SequenceEqual(next, StringComparer.Ordinal))
            {
                return;
            }

            // 列表按内容比。EqualityComparer 对 List 是引用比较，永远"不相等"，
            // 于是每次失焦都往撤销栈里压一条什么也没改的记录。
            var before = _model.Choices;
            _model.Choices = next;
            RaiseAll();

            _edits.Push("改候选值",
                () => { _model.Choices = before; RaiseAll(); _changed(); },
                () => { _model.Choices = next; RaiseAll(); _changed(); },
                $"var:{_model.Id}:Choices");

            _changed();
        }
    }

    /// <summary>安全的修改区域就是这一位。</summary>
    public bool IsBatchEditable
    {
        get => _model.IsBatchEditable;
        set => Edit(value ? "开放给批次修改" : "收回批次修改权",
            _model.IsBatchEditable, value, v => _model.IsBatchEditable = v, null);
    }

    public bool IsRequired
    {
        get => _model.IsRequired;
        set => Edit(value ? "标为必填" : "取消必填",
            _model.IsRequired, value, v => _model.IsRequired = v, null);
    }

    /// <summary>勾了「批次可覆盖」但没给范围时的提醒。挡住是校验器的事，这里只说明。</summary>
    public string? BoundsHint
        => _model.IsBatchEditable && _model.Kind.IsNumeric() && (_model.Minimum is null || _model.Maximum is null)
            ? "可改的数值必须给出上下限。没有范围的「可改」等于没有安全区"
            : null;

    public bool HasBoundsHint => BoundsHint is not null;

    public string Note
    {
        get => _model.Note;
        set => Edit("改说明", _model.Note, value ?? string.Empty, v => _model.Note = v, "Note");
    }

    /// <summary>
    /// 改一个属性：写模型 + 登记互逆动作 + 通知界面。
    /// </summary>
    /// <remarks>
    /// <b>每一处属性写入都必须走这里。</b>漏掉一处，撤销就变成"部分撤销"——
    /// 用户改完变量上限按 Ctrl+Z，退回去的是上一次的步骤编辑，
    /// 而变量上限纹丝不动。那比不能撤糟得多。
    /// </remarks>
    private void Edit<T>(string label, T before, T after, Action<T> apply, string? coalesceSuffix)
    {
        if (EqualityComparer<T>.Default.Equals(before, after))
        {
            return;
        }

        apply(after);
        RaiseAll();

        _edits.Push(label,
            () => { apply(before); RaiseAll(); _changed(); },
            () => { apply(after); RaiseAll(); _changed(); },
            coalesceSuffix is null ? null : $"var:{_model.Id}:{coalesceSuffix}");

        _changed();
    }

    /// <summary>
    /// 一次全部重发。
    /// </summary>
    /// <remarks>
    /// 撤销会绕过 setter 直接写模型，所以不能靠 <c>[CallerMemberName]</c> 只发一个。
    /// 逐个列出来又会在加字段时漏——漏了的那一项撤销之后界面不刷新，
    /// 而下一次编辑会以界面上那个旧值为准，把刚撤销掉的改动写回去。
    /// </remarks>
    private void RaiseAll()
    {
        RaisePropertyChanged(nameof(DisplayName));
        RaisePropertyChanged(nameof(Kind));
        RaisePropertyChanged(nameof(IsNumeric));
        RaisePropertyChanged(nameof(HasChoices));
        RaisePropertyChanged(nameof(KindHint));
        RaisePropertyChanged(nameof(HasKindHint));
        RaisePropertyChanged(nameof(Unit));
        RaisePropertyChanged(nameof(DefaultValue));
        RaisePropertyChanged(nameof(Minimum));
        RaisePropertyChanged(nameof(Maximum));
        RaisePropertyChanged(nameof(Choices));
        RaisePropertyChanged(nameof(IsBatchEditable));
        RaisePropertyChanged(nameof(IsRequired));
        RaisePropertyChanged(nameof(BoundsHint));
        RaisePropertyChanged(nameof(HasBoundsHint));
        RaisePropertyChanged(nameof(Note));
    }

    private string? Validate(string candidate)
    {
        if (string.IsNullOrWhiteSpace(candidate))
        {
            return "变量名不能为空";
        }

        if (candidate.Contains('{') || candidate.Contains('}'))
        {
            return "变量名里不能有花括号——那是引用的语法";
        }

        if (!string.Equals(candidate, _model.Key, StringComparison.Ordinal)
            && _recipe.FindVariable(candidate) is not null)
        {
            return $"已经有一个叫「{candidate}」的变量了";
        }

        return null;
    }

    private void Rename()
    {
        if (Validate(_key) is not null)
        {
            return;
        }

        // 走 Recipe 的改名入口，它会把所有步骤模板里的 {旧名} 一起改掉。
        // 直接写字段会留下一堆指向不存在变量的引用，而且展开之前不会有任何症状。
        var before = _model.Key;
        var after = _key;
        _recipe.RenameVariable(before, after);

        _edits.Push($"变量改名 {before} → {after}",
            () => { _recipe.RenameVariable(after, before); _changed(); },
            () => { _recipe.RenameVariable(before, after); _changed(); });

        RenameCommand.RaiseCanExecuteChanged();
        _changed();
    }

    private static string Number(double? value)
        => value?.ToString("0.###", CultureInfo.InvariantCulture) ?? string.Empty;

    private static double? ParseNumber(string? text)
        => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
}
