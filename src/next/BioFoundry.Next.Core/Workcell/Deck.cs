using System.Collections.ObjectModel;

namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 台面。一个工作站的物理布局。
/// </summary>
/// <remarks>
/// 毫米是唯一权威单位。老代码这一点做对了（WorkcellItem 全部以 mm 存），
/// 必须保住——实验室软件的坐标要能对应到真实世界，
/// 换算只允许发生在界面层，模型里不出现像素。
/// </remarks>
public sealed class Deck
{
    /// <summary>台面宽度（毫米）。默认值是一个常见的中型工作站尺寸。</summary>
    public double WidthInMillimeters { get; set; } = 3000;

    /// <summary>台面进深（毫米）。</summary>
    public double DepthInMillimeters { get; set; } = 1800;

    public ObservableCollection<PlacedInstrument> Instruments { get; } = new();

    /// <summary>按 ID 找一台仪器。找不到返回 null。</summary>
    public PlacedInstrument? Find(Guid id) => Instruments.FirstOrDefault(i => i.Id == id);

    /// <summary>
    /// 把一个落点约束在台面范围内。
    /// </summary>
    /// <remarks>
    /// 按未旋转的占地矩形算。旋转后的实际包围盒会更大，这里不追求精确——
    /// 目的是防止仪器被拖到台面外面找不回来，不是做碰撞检测。
    /// 仪器比台面还大时退化为贴左上角，而不是产生负数坐标。
    /// </remarks>
    public (double Left, double Top) Clamp(double leftInMillimeters, double topInMillimeters,
        double itemWidthInMillimeters, double itemDepthInMillimeters)
    {
        var maxLeft = Math.Max(0, WidthInMillimeters - itemWidthInMillimeters);
        var maxTop = Math.Max(0, DepthInMillimeters - itemDepthInMillimeters);

        return (Math.Clamp(leftInMillimeters, 0, maxLeft),
                Math.Clamp(topInMillimeters, 0, maxTop));
    }

    /// <summary>
    /// 生成一个不重复的实例名，形如「Incubator」「Incubator 2」。
    /// </summary>
    /// <remarks>
    /// 名字只用于显示，重名不会破坏任何引用（引用一律走 <see cref="PlacedInstrument.Id"/>），
    /// 但重名会让操作员分不清，所以放置时自动去重。
    /// </remarks>
    public string SuggestInstanceName(string baseName)
    {
        if (Instruments.All(i => i.InstanceName != baseName))
        {
            return baseName;
        }

        for (var n = 2; ; n++)
        {
            var candidate = $"{baseName} {n}";
            if (Instruments.All(i => i.InstanceName != candidate))
            {
                return candidate;
            }
        }
    }
}
