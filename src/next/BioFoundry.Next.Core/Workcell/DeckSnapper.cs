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
    public static SnapOutcome Snap(
        FootprintRect moving,
        IReadOnlyList<FootprintRect> others,
        double deckWidthInMillimeters,
        double deckDepthInMillimeters,
        double toleranceInMillimeters)
    {
        if (toleranceInMillimeters <= 0)
        {
            return new SnapOutcome(moving.Left, moving.Top, null, null);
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

        return new SnapOutcome(
            moving.Left + (x?.Delta ?? 0),
            moving.Top + (y?.Delta ?? 0),
            x?.Guide,
            y?.Guide);
    }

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
