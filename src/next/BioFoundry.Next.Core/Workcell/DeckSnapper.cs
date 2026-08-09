namespace BioFoundry.Next.Core.Workcell;

/// <summary>台面上的一块占地矩形（毫米）。</summary>
/// <remarks>
/// 按**未旋转**的占地算，和 <see cref="Deck.Clamp"/> 保持同一套口径。
/// 旋转后的真实包围盒更大，这里不追求精确——吸附是为了让人不用手算毫米，
/// 不是碰撞检测。两处口径必须一致，否则会出现"吸附到边缘却被 Clamp 推回来"的抖动。
/// </remarks>
public readonly record struct FootprintRect(double Left, double Top, double Width, double Depth)
{
    public double Right => Left + Width;

    public double Bottom => Top + Depth;

    public double CenterX => Left + Width / 2;

    public double CenterY => Top + Depth / 2;
}

/// <summary>吸附结果。两条参考线各自可能没有。</summary>
/// <param name="LeftInMillimeters">吸附后的左上角横坐标。</param>
/// <param name="TopInMillimeters">吸附后的左上角纵坐标。</param>
/// <param name="VerticalGuideInMillimeters">命中的竖直参考线位置，没吸上则为 null。</param>
/// <param name="HorizontalGuideInMillimeters">命中的水平参考线位置，没吸上则为 null。</param>
public readonly record struct SnapOutcome(
    double LeftInMillimeters,
    double TopInMillimeters,
    double? VerticalGuideInMillimeters,
    double? HorizontalGuideInMillimeters);

/// <summary>
/// 拖动时的对齐吸附。
/// </summary>
/// <remarks>
/// 做成纯函数（无状态、不碰 UI）是因为这是最容易算错、也最需要单独验证的一块。
/// 两个方向完全独立：横向吸左边/中线/右边，纵向吸上边/中线/下边，互不影响。
/// </remarks>
public static class DeckSnapper
{
    /// <param name="gridInMillimeters">
    /// 网格步长。没吸上任何基准线时，坐标退到最近的网格点上；传 0 表示不用网格。
    /// </param>
    /// <remarks>
    /// <b>网格是吸附的主体，对齐是点缀。</b>
    /// 基准线只有台面的 3 条加每台仪器的 3 条——台面上只有一两台仪器时，
    /// 3000mm 宽的台面上能吸的位置不到 6%，用户的体感就是"点了没用"。
    /// 网格覆盖每一个位置，才让"拖完坐标一定是整数"这件事成立。
    /// </remarks>
    public static SnapOutcome Snap(
        FootprintRect moving,
        IReadOnlyList<FootprintRect> others,
        double deckWidthInMillimeters,
        double deckDepthInMillimeters,
        double toleranceInMillimeters,
        double gridInMillimeters = 0)
    {
        if (toleranceInMillimeters <= 0)
        {
            return new SnapOutcome(
                SnapToGrid(moving.Left, gridInMillimeters),
                SnapToGrid(moving.Top, gridInMillimeters),
                null, null);
        }

        // 台面本身的三条基准线：左边缘、中线、右边缘（纵向同理）。
        // 台面中线单列出来，是因为"把这台仪器摆正中间"是个高频意图，
        // 靠手填毫米很难对准。
        var targetsX = new List<double>(3 + others.Count * 3)
        {
            0, deckWidthInMillimeters / 2, deckWidthInMillimeters
        };

        var targetsY = new List<double>(3 + others.Count * 3)
        {
            0, deckDepthInMillimeters / 2, deckDepthInMillimeters
        };

        foreach (var other in others)
        {
            targetsX.Add(other.Left);
            targetsX.Add(other.CenterX);
            targetsX.Add(other.Right);

            targetsY.Add(other.Top);
            targetsY.Add(other.CenterY);
            targetsY.Add(other.Bottom);
        }

        var x = FindBest([moving.Left, moving.CenterX, moving.Right], targetsX, toleranceInMillimeters);
        var y = FindBest([moving.Top, moving.CenterY, moving.Bottom], targetsY, toleranceInMillimeters);

        // 两个方向各自决定：吸上了基准线就用基准线（并画参考线），
        // 没吸上才退到网格。基准线优先——对齐到另一台仪器的边，
        // 比对齐到一个看不见的网格点有意义得多。
        return new SnapOutcome(
            x is { } vx ? moving.Left + vx.Delta : SnapToGrid(moving.Left, gridInMillimeters),
            y is { } vy ? moving.Top + vy.Delta : SnapToGrid(moving.Top, gridInMillimeters),
            x?.Guide,
            y?.Guide);
    }

    /// <summary>退到最近的网格点。网格不画参考线——满屏的线比没有线还难看。</summary>
    private static double SnapToGrid(double value, double gridInMillimeters)
        => gridInMillimeters > 0
            ? Math.Round(value / gridInMillimeters) * gridInMillimeters
            : value;

    /// <summary>
    /// 在容差内找最近的一对「移动边 ↔ 目标线」。
    /// </summary>
    /// <remarks>
    /// 取最近而不是取第一个命中：仪器挨得近的时候，左边缘和中线可能同时落在容差内，
    /// 取第一个会让吸附结果取决于遍历顺序，看起来就是"随机跳"。
    /// </remarks>
    private static (double Delta, double Guide)? FindBest(
        double[] movingEdges, IReadOnlyList<double> targets, double tolerance)
    {
        var bestDistance = double.MaxValue;
        (double Delta, double Guide) best = default;

        foreach (var target in targets)
        {
            foreach (var edge in movingEdges)
            {
                var delta = target - edge;
                var distance = Math.Abs(delta);

                if (distance <= tolerance && distance < bestDistance)
                {
                    bestDistance = distance;
                    best = (delta, target);
                }
            }
        }

        return bestDistance <= tolerance ? best : null;
    }
}
