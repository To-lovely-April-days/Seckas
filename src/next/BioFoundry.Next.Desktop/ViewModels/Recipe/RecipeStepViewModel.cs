using System.Collections.ObjectModel;
using Avalonia;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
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
        RecipeStep model, ProcessOperation? operation, string number, int depth)
    {
        _model = model;
        _operation = operation;
        Number = number;
        Depth = depth;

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

    /// <summary>按层级缩进。每层 18，和左边那条竖导引线对齐。</summary>
    public Thickness Indent => new(Depth * 18, 0, 0, 0);

    /// <summary>在块里面。界面据此画左边那条竖线。</summary>
    public bool IsNested => Depth > 0;

    /// <summary>这一步能装子步骤。</summary>
    public bool IsContainer => _operation?.IsContainer == true;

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
            if (!IsContainer)
            {
                return string.Empty;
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

            var body = _model.Children.Count == 0 ? "空块" : $"{_model.Children.Count} 步";

            return string.IsNullOrEmpty(mode)
                ? $"{rounds} · {body}"
                : $"{mode} · {rounds} · {body}";
        }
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

        foreach (var parameter in _operation.Parameters)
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
