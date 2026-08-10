using System.Collections.ObjectModel;
using Avalonia;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Conditions;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>步骤表里的一行。</summary>
/// <remarks>
/// 原型的四列：步骤（图标 + 序号）· 动作 · 参数（<c>{}</c> 为配方变量）· 说明。
///
/// 「参数」这一列是从<b>参数声明</b>拼出来的，不是一句自由文本。
/// 自由文本看着灵活，代价是没人知道这一步到底填全了没有——
/// 而"这一步没填全"必须是软件当场能发现的事实，不能等到黑灯运行时才暴露。
/// </remarks>
public sealed class RecipeStepViewModel : ObservableObject
{
    private readonly RecipeStep _model;
    private readonly ProcessOperation? _operation;
    private bool _isSelected;

    public RecipeStepViewModel(
        RecipeStep model, ProcessOperation? operation, string number, int depth,
        bool canCollapse, bool isCollapsed, RelayCommand toggleCollapse)
    {
        _model = model;
        _operation = operation;
        Number = number;
        Depth = depth;
        CanCollapse = canCollapse;
        IsCollapsed = isCollapsed;
        ToggleCollapseCommand = toggleCollapse;

        _model.Changed += OnModelChanged;
    }

    public RecipeStep Model => _model;

    public ProcessOperation? Operation => _operation;

    /// <summary>层次编号，形如 <c>2.1</c>。平铺时就是一个数字。</summary>
    /// <remarks>
    /// <b>嵌套之后不能再用一串流水号。</b>循环块里的第三步和块外面的第三步
    /// 是两回事，同一套编号会让人以为它们平级——而"这一步在不在循环里"
    /// 恰恰是读方法时最需要一眼看出来的事。
    /// </remarks>
    public string Number { get; }

    /// <summary>嵌了几层。0 是顶层。</summary>
    public int Depth { get; }

    /// <summary>
    /// 行首缩进。
    /// </summary>
    /// <remarks>
    /// <b>11 是这一列本来就有的左右内边距，不能被缩进吃掉。</b>
    /// 上一版直接写成 <c>Depth * 18</c>，顶层 Depth=0 于是 Margin 变成全 0，
    /// 整列图标贴着表格左边框——所有行都受影响，而问题是嵌套引入的。
    ///
    /// 每层 14 而不是 18：第一列宽 150 是固定的，18 一层到第四层就把
    /// 编号和红点挤进「动作」列里叠字。14 配上校验器五层的上限刚好放得下。
    /// </remarks>
    public Thickness Indent => new(11 + (Depth * 14), 0, 11, 0);

    /// <summary>在块里面。界面据此画左边那条竖线。</summary>
    public bool IsNested => Depth > 0;

    /// <summary>这一步能装子步骤。</summary>
    public bool IsContainer => _operation?.IsContainer == true;

    /// <summary>
    /// 给不给折叠钮。
    /// </summary>
    /// <remarks>
    /// <b>由外面算好传进来，这里不自己判断。</b>「否则」能不能折，
    /// 取决于它后面还有没有同层步骤——那是兄弟关系，行对象看不到；
    /// 而步骤树上没有父指针（那是有意的），从这里回头找一遍既绕又慢。
    /// 摊平那一趟本来就在按顺序走列表，顺手就知道了。
    /// </remarks>
    public bool CanCollapse { get; }

    /// <summary>「否则」是分支块里那条分隔线，它自己就是"否则那一支"的标题行。</summary>
    public bool IsArmDivider
        => string.Equals(_model.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal);

    /// <summary>折起来了。</summary>
    public bool IsCollapsed { get; }

    /// <summary>块头那一行有没有第二行说明。分隔线折起来时也要有。</summary>
    public bool HasBlockSummary => IsContainer || (IsArmDivider && IsCollapsed);

    public RelayCommand ToggleCollapseCommand { get; }

    /// <summary>
    /// 块头上那句话：这个循环怎么走、走几轮。
    /// </summary>
    /// <remarks>
    /// 走法必须写在块头上，不能只藏在下面的参数面板里。
    /// 「重复」两个字看不出是做三次、还是做到条件满足为止、
    /// 还是至少做一次再判断——而这三种在化学上是完全不同的工序。
    /// </remarks>
    public string BlockSummary
    {
        get
        {
            if (IsArmDivider)
            {
                return IsCollapsed ? "这一支已折叠" : string.Empty;
            }

            if (!IsContainer)
            {
                return string.Empty;
            }

            if (string.Equals(_model.OperationId, BlockOperations.Branch, StringComparison.Ordinal))
            {
                return BranchSummary();
            }

            if (string.Equals(_model.OperationId, BlockOperations.Guard, StringComparison.Ordinal))
            {
                return GuardSummary();
            }

            _model.Arguments.TryGetValue(RepeatModes.Keys.Mode, out var mode);

            var rounds = mode switch
            {
                RepeatModes.FixedCount => Argument(RepeatModes.Keys.Count) is { } n
                    ? $"{n} 轮"
                    : "轮数未填",
                RepeatModes.CheckFirst or RepeatModes.CheckAfter =>
                    Argument(RepeatModes.Keys.Condition) is { } c
                        ? $"{c}，最多 {Argument(RepeatModes.Keys.MaximumRounds) ?? "?"} 轮"
                        : "条件未填",
                RepeatModes.EachZone => Argument(RepeatModes.Keys.ZoneGroup) ?? "位号组未填",
                _ => "走法未选"
            };

            // 折起来时必须写明藏了几步。只画一个箭头的话，
            // 折着的块和空块长得一模一样，而这两件事差得很远。
            var body = _model.Children.Count == 0
                ? "空块"
                : IsCollapsed
                    ? $"{_model.Children.Count} 步（已折叠）"
                    : $"{_model.Children.Count} 步";

            return string.IsNullOrEmpty(mode)
                ? $"{rounds} · {body}"
                : $"{mode} · {rounds} · {body}";
        }
    }

    /// <summary>分支块头：条件是什么、不成立时怎么走、里面几步。</summary>
    private string BranchSummary()
    {
        var condition = Argument(BranchModes.Keys.Condition) ?? "条件未填";
        var otherwise = Argument(BranchModes.Keys.Otherwise) ?? BranchModes.Skip;

        var arms = _model.Children.Count(c =>
            string.Equals(c.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal));

        // 两支各有几步要分开数。合起来说"5 步"的话，
        // 看的人不知道成立那一支到底有没有内容。
        var body = arms > 0
            ? Split()
            : _model.Children.Count == 0 ? "空块" : $"{_model.Children.Count} 步";

        var tail = string.Equals(otherwise, BranchModes.OtherArm, StringComparison.Ordinal)
            ? "否则走另一支"
            : "否则跳过";

        return $"{condition} · {tail} · {body}";

        string Split()
        {
            var head = 0;
            foreach (var child in _model.Children)
            {
                if (string.Equals(child.OperationId, BlockOperations.Otherwise, StringComparison.Ordinal))
                {
                    break;
                }

                head++;
            }

            return $"成立 {head} 步 / 否则 {_model.Children.Count - head - 1} 步";
        }
    }

    /// <summary>失败保护块头：出错怎么办、重试几次、护着几步。</summary>
    private string GuardSummary()
    {
        var onError = Argument("出错时") ?? "未选处置";
        var retries = Argument("重试次数");

        var retry = string.IsNullOrEmpty(retries) || retries == "0"
            ? "不重试"
            : $"重试 {retries} 次";

        var body = _model.Children.Count == 0 ? "空块" : $"护着 {_model.Children.Count} 步";

        return $"{onError} · {retry} · {body}";
    }

    private string? Argument(string key)
        => _model.Arguments.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : null;

    /// <summary>动作列。目录里找不到这个动词时退回显示 Id，并标成缺失。</summary>
    public string OperationName => _operation?.DisplayName ?? _model.OperationId;

    /// <summary>本机没有这个动词。方法多半来自装了别的驱动的机器。</summary>
    public bool IsUnknownOperation => _operation is null;

    public string IconKey => _operation is null ? "Misc" : TaskIcons.KeyFor(_operation);

    public string CategoryKey => _operation?.Category.ToString() ?? "Misc";

    public string Note => _model.Note;

    /// <summary>参数列，拆成一串可着色的小块。</summary>
    public ObservableCollection<TemplateSegmentViewModel> Segments { get; } = new();

    /// <summary>这一步缺必填参数。行首标红点，比等到发布时才报要早得多。</summary>
    public bool HasMissingRequired { get; private set; }

    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }

    /// <summary>
    /// 重算参数列。
    /// </summary>
    /// <param name="lookup">按变量名取变量。</param>
    /// <param name="values">代入用的取值。null 表示只显示引用，不代入。</param>
    public void Refresh(
        Func<string, RecipeVariable?> lookup,
        IReadOnlyDictionary<string, string>? values)
    {
        Segments.Clear();
        HasMissingRequired = false;

        if (_operation is null)
        {
            Segments.Add(TemplateSegmentViewModel.Literal($"未知动词 {_model.OperationId}"));
            RaiseAll();
            return;
        }

        var first = true;

        // 只看当前走法下用得上的参数。不过滤的话，「重复」按固定次数走时
        // 会把「条件」当成漏填的必填项——而那个格子在界面上根本不存在，
        // 用户看着一个红点却找不到要填哪里。
        // 校验器已经改用 RequiredParameterKeysFor，这里不跟上就是两处判据打架。
        foreach (var parameter in _operation.Parameters.Where(p => p.AppliesTo(_model.Arguments)))
        {
            _model.Arguments.TryGetValue(parameter.Key, out var raw);

            if (string.IsNullOrWhiteSpace(raw))
            {
                if (parameter.IsRequired)
                {
                    HasMissingRequired = true;

                    // 缺必填的直接在这一列写出来，而不是只在校验面板里报。
                    // 用户的眼睛在表格上，提示得出现在他看的地方。
                    Segments.Add(TemplateSegmentViewModel.Literal(Separator(ref first)));
                    Segments.Add(TemplateSegmentViewModel.Missing(parameter.Key + " 未填"));
                }

                continue;
            }

            Segments.Add(TemplateSegmentViewModel.Literal($"{Separator(ref first)}{parameter.DisplayName} "));

            // 判据拆开显示：量、比较方式、值、单位各自成块。
            // 整句话印出来的话，「内温 ≤ {上限} 且 压力 ≤ 1.2」里的变量
            // 就只是一串字符，和字面值长得一样——而"这一项能不能被批次改"
            // 恰恰是读方法时最想一眼看出来的事。
            if (parameter.Kind == ValueKind.Condition
                && ConditionText.TryParse(raw, out var condition)
                && !condition.IsEmpty)
            {
                AddConditionSegments(condition, lookup, values);
                continue;
            }

            foreach (var segment in TemplateSegmentViewModel.Split(raw, lookup, values))
            {
                Segments.Add(segment);
            }

            if (!string.IsNullOrWhiteSpace(parameter.Unit))
            {
                Segments.Add(TemplateSegmentViewModel.Literal(" " + parameter.Unit));
            }
        }

        // 时长不在参数声明里，但它是这一步"要跑多久"的唯一答案，必须显示。
        if (!string.IsNullOrWhiteSpace(_model.Duration))
        {
            Segments.Add(TemplateSegmentViewModel.Literal($"{Separator(ref first)}时长 "));

            foreach (var segment in TemplateSegmentViewModel.Split(_model.Duration, lookup, values))
            {
                Segments.Add(segment);
            }
        }

        if (first)
        {
            Segments.Add(TemplateSegmentViewModel.Literal("（无参数）"));
        }

        RaiseAll();
    }

    private static readonly IQuantityCatalog Quantities = new BuiltInQuantityCatalog();

    /// <summary>把一条判据摊成可着色的小块。</summary>
    /// <remarks>
    /// 单位从<b>量目录</b>取，不从判据文本里取——判据里本来就不存单位，
    /// 存了就会和目录对不上，而对不上的那一份还会被当成真的印出来。
    /// </remarks>
    private void AddConditionSegments(
        Condition condition,
        Func<string, RecipeVariable?> lookup,
        IReadOnlyDictionary<string, string>? values)
    {
        var join = condition.Join == ConditionJoin.All ? " 且 " : " 或 ";

        for (var i = 0; i < condition.Terms.Count; i++)
        {
            if (i > 0)
            {
                Segments.Add(TemplateSegmentViewModel.Literal(join));
            }

            var term = condition.Terms[i];
            var quantity = Quantities.FindByName(term.QuantityName);

            Segments.Add(TemplateSegmentViewModel.Literal(
                $"{term.QuantityName} {ConditionText.Symbol(term.Comparison)} "));

            foreach (var segment in TemplateSegmentViewModel.Split(term.Value, lookup, values))
            {
                Segments.Add(segment);
            }

            if (term.NeedsSecondValue)
            {
                Segments.Add(TemplateSegmentViewModel.Literal(" ~ "));

                foreach (var segment in TemplateSegmentViewModel.Split(
                             term.SecondValue ?? string.Empty, lookup, values))
                {
                    Segments.Add(segment);
                }
            }

            if (!string.IsNullOrWhiteSpace(quantity?.Unit))
            {
                Segments.Add(TemplateSegmentViewModel.Literal(" " + quantity!.Unit));
            }
        }
    }

    /// <summary>解除订阅。模型比视图模型活得久。</summary>
    public void Detach() => _model.Changed -= OnModelChanged;

    private static string Separator(ref bool first)
    {
        if (first)
        {
            first = false;
            return string.Empty;
        }

        return "   ·   ";
    }

    private void OnModelChanged(object? sender, ModelChangedEventArgs e) => RaiseAll();

    private void RaiseAll()
    {
        RaisePropertyChanged(nameof(Note));
        RaisePropertyChanged(nameof(HasMissingRequired));
        // 块头那句话跟着参数和子步骤走。漏了它，改完轮数块头还写着旧的数字，
        // 而块头正是大多数人唯一会看的那一行。
        RaisePropertyChanged(nameof(BlockSummary));
    }
}
