namespace BioFoundry.Next.Core.Workcell;

/// <summary>问题的严重程度。</summary>
public enum LayoutIssueSeverity
{
    /// <summary>
    /// 值得看一眼，但不一定是错的。
    /// </summary>
    /// <remarks>
    /// 判据本身依赖估算值（比如作业半径）的检查一律只到这一级。
    /// 拿一个估出来的数去否决用户的摆位，结果只会是用户学会无视所有提示——
    /// 那样连真正的错误也一起被无视了。
    /// </remarks>
    Warning,

    /// <summary>几何上确定错了，跟任何估算值无关。</summary>
    Error
}

/// <summary>台面布局的一条问题。</summary>
/// <param name="Severity">严重程度。</param>
/// <param name="Message">给人看的一句话，要说清楚是哪台仪器、错在哪。</param>
/// <param name="InstrumentId">相关仪器。界面据此让用户点一下就选中它。台面级问题为 null。</param>
public sealed record LayoutIssue(
    LayoutIssueSeverity Severity,
    string Message,
    Guid? InstrumentId = null);

/// <summary>校验用的一台仪器。</summary>
public readonly record struct PlacedFootprint(
    Guid Id,
    string Name,
    FootprintRect Rect,
    bool IsRobot,
    double? ReachInMillimeters);

/// <summary>
/// 台面布局校验。
/// </summary>
/// <remarks>
/// 和 <see cref="DeckSnapper"/> 一样做成纯函数：这些判据将来会被
/// 流程页、运行前检查复用，不能长在某个 ViewModel 上。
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
        CheckReach(items, issues);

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
                        items[i].Id));
                }
            }
        }
    }

    /// <summary>机械臂够不够得着。</summary>
    /// <remarks>
    /// 用中心到中心的距离近似。真正的约束是机械臂能否够到那台仪器的**取放位**，
    /// 而取放位现在还没有建模（示教点是驱动层的事）。
    /// 在那之前这只是个粗筛，所以只报警告。
    /// </remarks>
    private static void CheckReach(IReadOnlyList<PlacedFootprint> items, List<LayoutIssue> issues)
    {
        var robots = items.Where(i => i.IsRobot && i.ReachInMillimeters is > 0).ToList();

        if (robots.Count == 0)
        {
            issues.Add(new LayoutIssue(
                LayoutIssueSeverity.Warning,
                items.Any(i => i.IsRobot)
                    ? "台面上的机械臂没有填作业半径，无法判断其他仪器够不够得着"
                    : "台面上没有机械臂，板子没法在仪器之间转移"));
            return;
        }

        foreach (var item in items)
        {
            if (item.IsRobot)
            {
                continue;
            }

            var reachable = robots.Any(robot =>
            {
                var dx = robot.Rect.CenterX - item.Rect.CenterX;
                var dy = robot.Rect.CenterY - item.Rect.CenterY;
                return Math.Sqrt(dx * dx + dy * dy) <= robot.ReachInMillimeters!.Value;
            });

            if (!reachable)
            {
                issues.Add(new LayoutIssue(
                    LayoutIssueSeverity.Warning,
                    $"「{item.Name}」不在任何机械臂的作业半径内",
                    item.Id));
            }
        }
    }
}
