namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>拖动时显示的一条对齐参考线。</summary>
/// <remarks>
/// 直接给像素矩形，视图只负责摆——和台面上的仪器一个路子，
/// 不在 XAML 里挂转换器算坐标。
///
/// 线画满整个台面宽/高，而不是只连接对齐的两台仪器。
/// 后者更精致，但需要算出参与对齐的所有对象的包围范围；
/// 画满一条在这个尺度下已经足够看清"对上了"，先取简单可靠的那个。
/// </remarks>
public sealed class AlignmentGuideViewModel
{
    private const double ThicknessInPixels = 1;

    public AlignmentGuideViewModel(bool isVertical, double positionInPixels, double lengthInPixels)
    {
        if (isVertical)
        {
            Left = positionInPixels;
            Top = 0;
            Width = ThicknessInPixels;
            Height = lengthInPixels;
        }
        else
        {
            Left = 0;
            Top = positionInPixels;
            Width = lengthInPixels;
            Height = ThicknessInPixels;
        }
    }

    public double Left { get; }

    public double Top { get; }

    public double Width { get; }

    public double Height { get; }
}
