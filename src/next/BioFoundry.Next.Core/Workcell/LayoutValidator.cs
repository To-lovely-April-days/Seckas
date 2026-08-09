namespace BioFoundry.Next.Core.Workcell;

/// <summary>问题的严重程度。</summary>
public enum LayoutIssueSeverity
{
    /// <summary>
    /// 值得看一眼，但不一定是错的。
    /// </summary>
    /// <remarks>
    /// 目前没有检查产出这一级——留着是给将来判据本身依赖估算值的检查用的。
    /// 那类检查一律只能到这一级：拿一个估出来的数去否决用户，
    /// 结果只会是用户学会无视所有提示，连真正的错误也一起被无视。
    /// </remarks>
    Warning,

    /// <summary>几何上确定错了，跟任何估算值无关。</summary>
    Error
}

/// <summary>台面布局的一条问题。</summary>
/// <param name="Severity">严重程度。</param>
/// <param name="Message">哪儿不对。一句话，要点明是哪台仪器。</param>
/// <param name="Remedy">
/// 怎么办。
/// </param>
/// <param name="InstrumentId">相关仪器。界面据此让用户点一下就选中它。台面级问题为 null。</param>
/// <remarks>
/// <b>问题和处置必须分成两句。</b>只说"××超出了台面范围"，用户知道错了却不知道下一步做什么；
/// 尤其是我们的目标用户是客户的工程师，不是天天用这个软件的人。
/// 每加一条检查都要同时想清楚"那他该怎么办"——想不出处置办法的检查，
/// 本身就该重新考虑要不要做。
/// </remarks>
public sealed record LayoutIssue(
    LayoutIssueSeverity Severity,
    string Message,
    string Remedy,
    Guid? InstrumentId = null);

/// <summary>校验用的一台仪器。</summary>
public readonly record struct PlacedFootprint(Guid Id, string Name, FootprintRect Rect);

/// <summary>
/// 台面布局校验。
/// </summary>
/// <remarks>
/// 和 <see cref="DeckSnapper"/> 一样做成纯函数：这些判据将来会被
/// 流程页、运行前检查复用，不能长在某个 ViewModel 上。
///
/// <b>只检查画得对不对，不检查摆得对不对。</b>
/// 官方手册（GBG 2015，第 8、11 页）明确写着台面是一张示意图：
/// 「no measurements are used; distances between instruments do not need to be to scale」、
/// 「instrument locations do not have to reflect actual positions ...
/// distances between instruments are not used except for visual effect」。
/// 所以任何依赖**相对位置为真**的判据（比如机械臂够不够得着）都不做——
/// 用户按示意随手摆是被允许的，那种检查只会一直响，最后连真问题也被无视。
///
/// 但同一份手册也写了「Hardware dimensions are to scale」：仪器**尺寸**是真的。
/// 重叠和超界只依赖尺寸，所以留着——它们说的是"这张图画错了"，不是"这个工作站搭错了"。
///
/// 全部按**未旋转**的占地矩形算，与 <see cref="Deck.Clamp"/>、
/// <see cref="DeckSnapper"/> 三处口径一致。
/// </remarks>
public static class LayoutValidator
{
    /// <summary>
    /// 重叠判定的容差（毫米）。
    /// </summary>
    /// <remarks>
    /// 吸附会让两台仪器边贴边，此时 a.Right 与 b.Left 理论上相等，
    /// 但浮点运算后可能差个 1e-13。没有容差的话，每次吸附对齐都会
    /// 立刻报一条"重叠"——那比不做检查还糟。
    /// </remarks>
    private const double OverlapToleranceInMillimeters = 0.5;

    public static IReadOnlyList<LayoutIssue> Validate(
        IReadOnlyList<PlacedFootprint> items,
        double deckWidthInMillimeters,
        double deckDepthInMillimeters)
    {
        var issues = new List<LayoutIssue>();

        if (items.Count == 0)
        {
            return issues;
        }

        CheckBounds(items, deckWidthInMillimeters, deckDepthInMillimeters, issues);
        CheckOverlap(items, issues);

        return issues;
    }

    /// <summary>超出台面。</summary>
    /// <remarks>
    /// 拖动时有 <see cref="Deck.Clamp"/> 挡着，正常摆不出去。
    /// 但**把台面改小**会把原本在里面的仪器留在外面——那条路径没有任何约束，
    /// 而且改台面尺寸的人多半不会挨个去看每台仪器还在不在。
    /// </remarks>
    private static void CheckBounds(
        IReadOnlyList<PlacedFootprint> items, double deckWidth, double deckDepth, List<LayoutIssue> issues)
    {
        foreach (var item in items)
        {
            if (item.Rect.Left < -OverlapToleranceInMillimeters
                || item.Rect.Top < -OverlapToleranceInMillimeters
                || item.Rect.Right > deckWidth + OverlapToleranceInMillimeters
                || item.Rect.Bottom > deckDepth + OverlapToleranceInMillimeters)
            {
                issues.Add(new LayoutIssue(
                    LayoutIssueSeverity.Error,
                    $"「{item.Name}」超出了台面范围",
                    "把它拖回台面内，或者在右侧把台面尺寸改大到装得下",
                    item.Id));
            }
        }
    }

    /// <summary>互相重叠。</summary>
    private static void CheckOverlap(IReadOnlyList<PlacedFootprint> items, List<LayoutIssue> issues)
    {
        for (var i = 0; i < items.Count; i++)
        {
            for (var j = i + 1; j < items.Count; j++)
            {
                var a = items[i].Rect;
                var b = items[j].Rect;

                var overlaps =
                    a.Left < b.Right - OverlapToleranceInMillimeters &&
                    b.Left < a.Right - OverlapToleranceInMillimeters &&
                    a.Top < b.Bottom - OverlapToleranceInMillimeters &&
                    b.Top < a.Bottom - OverlapToleranceInMillimeters;

                if (overlaps)
                {
                    issues.Add(new LayoutIssue(
                        LayoutIssueSeverity.Error,
                        $"「{items[i].Name}」和「{items[j].Name}」占地重叠",
                        "把其中一台挪开。挪的时候靠近另一台会自动贴边对齐",
                        items[i].Id));
                }
            }
        }
    }
}
