using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Conditions;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>
/// 判据编辑器：一行一项，量从目录里挑。
/// </summary>
/// <remarks>
/// <b>这是把"条件"从自由文本框换成结构化输入的那一半。</b>
/// 模型那一半（量目录、且/或、文字往返）在 Core 里，这里只负责让人好填。
///
/// 三条设计：
///
/// 1. <b>量必须从目录里挑，不给自由输入。</b>自由输入回来了，
///    单位、设备可用性、参数列的结构化显示三件事就又都没了——
///    那正是这次要解决的问题。目录里没有的量，要等驱动接进来。
///
/// 2. <b>拆不开的判据退回纯文本框，绝不改写。</b>方法可能来自装了别的驱动的
///    机器，那边的条件我们未必认识。硬套结构会把人家的判据改坏，
///    而改坏一句看不懂的话，比看不懂本身糟得多。
///
/// 3. 任何一处改动都立刻重新拼成那句话写回去，走的还是参数原来的写入通道——
///    撤销、合并、审计因此一行都不用改。
/// </remarks>
public sealed class ConditionEditorViewModel : ObservableObject
{
    private readonly IQuantityCatalog _quantities;
    private readonly Func<string> _read;
    private readonly Action<string> _write;

    private bool _loading;

    public ConditionEditorViewModel(
        IQuantityCatalog quantities,
        IReadOnlyList<VariableTokenViewModel> variableOptions,
        Func<string> read,
        Action<string> write)
    {
        _quantities = quantities;
        _read = read;
        _write = write;

        VariableOptions = variableOptions;
        QuantityNames = quantities.All.Select(q => q.DisplayName).ToList();

        AddTermCommand = new RelayCommand(AddTerm);

        Load();
    }

    /// <summary>目录里全部量的显示名。挑量的下拉用它。</summary>
    public IReadOnlyList<string> QuantityNames { get; }

    /// <summary>可以插进值里的变量引用。</summary>
    public IReadOnlyList<VariableTokenViewModel> VariableOptions { get; }

    public ObservableCollection<ConditionTermViewModel> Terms { get; } = new();

    public RelayCommand AddTermCommand { get; }

    private ConditionJoin _join = ConditionJoin.All;

    public ConditionJoin Join
    {
        get => _join;
        set
        {
            if (Set(ref _join, value))
            {
                RaisePropertyChanged(nameof(IsAll));
                RaisePropertyChanged(nameof(IsAny));
                Commit();
            }
        }
    }

    /// <summary>
    /// 「全部满足 / 任一满足」两个单选钮各绑一个。
    /// </summary>
    /// <remarks>
    /// <b>只认 true，false 一律不理。</b>单选钮是两两互斥的：点中「任一满足」时，
    /// Avalonia 会顺手把同一个面板里的另一个钮置成未选中，也就是往这里写一次
    /// <c>IsAll = false</c>。要是照着 false 也去改 <see cref="Join"/>，
    /// 那一次写入会把刚选好的 Any 又推回 All——两次写入的先后还不由我们决定。
    /// 未选中的那个钮不表达任何意思，它的 false 就该被丢掉。
    ///
    /// 用属性而不是命令，是因为单选钮的语义在 <c>IsChecked</c> 上：
    /// 挂命令的话，键盘方向键切换、以及模型那边（撤销、换步骤）反过来改 Join，
    /// 都不会让圆点跟着动。
    /// </remarks>
    public bool IsAll
    {
        get => _join == ConditionJoin.All;
        set
        {
            if (value)
            {
                Join = ConditionJoin.All;
            }
        }
    }

    public bool IsAny
    {
        get => _join == ConditionJoin.Any;
        set
        {
            if (value)
            {
                Join = ConditionJoin.Any;
            }
        }
    }

    /// <summary>只有一项时不用给「且 / 或」——一项谈不上怎么连。</summary>
    public bool HasJoin => Terms.Count > 1;

    /// <summary>这句话本机拆不开，退回纯文本。</summary>
    public bool IsRaw { get; private set; }

    public string RawText
    {
        get => _read();
        set
        {
            _write(value ?? string.Empty);
            RaisePropertyChanged();
        }
    }

    /// <summary>模型那边被别的路径改了（撤销、换步骤），整个重读。</summary>
    public void Reload() => Load();

    private void Load()
    {
        _loading = true;

        foreach (var term in Terms)
        {
            term.Changed -= OnTermChanged;
            term.Removed -= OnTermRemoved;
        }

        Terms.Clear();

        var text = _read();
        IsRaw = !ConditionText.TryParse(text, out var condition);

        if (!IsRaw)
        {
            _join = condition.Join;

            foreach (var term in condition.Terms)
            {
                Terms.Add(Attach(new ConditionTermViewModel(
                    term, _quantities, QuantityNames, VariableOptions)));
            }
        }

        _loading = false;

        RaisePropertyChanged(nameof(IsRaw));
        RaisePropertyChanged(nameof(RawText));
        RaisePropertyChanged(nameof(IsAll));
        RaisePropertyChanged(nameof(IsAny));
        RaisePropertyChanged(nameof(HasJoin));
    }

    private ConditionTermViewModel Attach(ConditionTermViewModel term)
    {
        term.Changed += OnTermChanged;
        term.Removed += OnTermRemoved;
        return term;
    }

    private void OnTermChanged(object? sender, EventArgs e) => Commit();

    private void OnTermRemoved(object? sender, EventArgs e)
    {
        if (sender is not ConditionTermViewModel term)
        {
            return;
        }

        term.Changed -= OnTermChanged;
        term.Removed -= OnTermRemoved;
        Terms.Remove(term);

        RaisePropertyChanged(nameof(HasJoin));
        Commit();
    }

    private void AddTerm()
    {
        // 新一项默认挑目录里第一个量。留空的话，这一行既不显示单位、
        // 也不知道该给什么控件，看起来像坏了。
        var first = _quantities.All.FirstOrDefault();

        Terms.Add(Attach(new ConditionTermViewModel(
            new ConditionTerm(first?.DisplayName ?? string.Empty, ConditionComparison.AtLeast, string.Empty),
            _quantities,
            QuantityNames,
            VariableOptions)));

        IsRaw = false;

        RaisePropertyChanged(nameof(IsRaw));
        RaisePropertyChanged(nameof(HasJoin));
        Commit();
    }

    /// <summary>
    /// 重新拼成那句话，写回参数。
    /// </summary>
    /// <remarks>
    /// 走参数原来的写入通道，撤销和审计因此不用另开一套。
    /// 加载期间不写：Load 里往集合里塞元素会触发变更事件，
    /// 那时候写回去等于用刚读出来的东西盖掉自己，还平白往撤销栈里压一条。
    /// </remarks>
    private void Commit()
    {
        if (_loading)
        {
            return;
        }

        _write(ConditionText.Format(new Condition(_join, Terms.Select(t => t.ToTerm()).ToList())));
    }
}
