using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>
/// 一段参数文本里的一小块：要么是字面量，要么是一个变量引用。
/// </summary>
/// <remarks>
/// 原型里 <c>{反应温度}</c> 是一枚蓝色胶囊，代入预览后变成绿色胶囊，
/// 引用了不存在的变量则是红色。<b>三种颜色对应三件不同的事</b>，
/// 不能合并成一个"高亮"：蓝色是"这里会被批次填值"，绿色是"填完长这样"，
/// 红色是"这个引用是坏的"。
///
/// 拆成一串小段而不是一整条富文本，是因为 Avalonia 里
/// 富文本内联样式要走 <c>Inlines</c>，而 <c>Inlines</c> 不能数据绑定成集合。
/// 拆开之后用 ItemsControl + WrapPanel 就能排，样式也走正常的 Classes。
/// </remarks>
public sealed class TemplateSegmentViewModel
{
    private TemplateSegmentViewModel(string text, string kind, string? tooltip)
    {
        Text = text;
        Kind = kind;
        Tooltip = tooltip;
    }

    /// <summary>显示出来的字。引用段带着花括号，好让人看出它是引用。</summary>
    public string Text { get; }

    /// <summary>
    /// <c>Literal</c> / <c>Reference</c> / <c>Resolved</c> / <c>Missing</c>。
    /// 界面拼成 <c>Segment.{0}</c> 取样式。
    /// </summary>
    public string Kind { get; }

    public string? Tooltip { get; }

    public bool IsLiteral => Kind == "Literal";

    public bool IsChip => !IsLiteral;

    public static TemplateSegmentViewModel Literal(string text)
        => new(text, "Literal", null);

    /// <summary>还没代入的引用。</summary>
    public static TemplateSegmentViewModel Reference(string key, string? note)
        => new("{" + key + "}", "Reference", string.IsNullOrWhiteSpace(note) ? $"变量 {key}" : note);

    /// <summary>代入之后的值。</summary>
    public static TemplateSegmentViewModel Resolved(string key, string value)
        => new(string.IsNullOrWhiteSpace(value) ? "（空）" : value, "Resolved", $"变量 {{{key}}} 的取值");

    /// <summary>引用了配方里没有的变量。</summary>
    public static TemplateSegmentViewModel Missing(string key)
        => new("{" + key + "}", "Missing", $"配方里没有名为「{key}」的变量");

    /// <summary>
    /// 把一段模板拆成可显示的小块。
    /// </summary>
    /// <param name="text">模板文本。</param>
    /// <param name="lookup">按变量名取变量。返回 null 表示不存在。</param>
    /// <param name="values">代入用的取值。为 null 表示不代入，只显示引用。</param>
    public static IReadOnlyList<TemplateSegmentViewModel> Split(
        string text,
        Func<string, Core.Recipes.RecipeVariable?> lookup,
        IReadOnlyDictionary<string, string>? values)
    {
        var result = new List<TemplateSegmentViewModel>();

        foreach (var segment in new ValueTemplate(text).Segments)
        {
            if (!segment.IsReference)
            {
                result.Add(Literal(segment.Text));
                continue;
            }

            var variable = lookup(segment.Text);

            if (variable is null)
            {
                result.Add(Missing(segment.Text));
            }
            else if (values is not null && values.TryGetValue(segment.Text, out var value))
            {
                result.Add(Resolved(segment.Text, value));
            }
            else
            {
                result.Add(Reference(segment.Text, variable.Note));
            }
        }

        return result;
    }
}
