using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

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
    private double _widthInMillimeters = 3000;
    private double _depthInMillimeters = 1800;

    public Deck()
    {
        Instruments.CollectionChanged += OnInstrumentsChanged;
    }

    /// <summary>台面宽度（毫米）。默认值是一个常见的中型工作站尺寸。</summary>
    public double WidthInMillimeters
    {
        get => _widthInMillimeters;
        set => Set(ref _widthInMillimeters, value);
    }

    /// <summary>台面进深（毫米）。</summary>
    public double DepthInMillimeters
    {
        get => _depthInMillimeters;
        set => Set(ref _depthInMillimeters, value);
    }

    public ObservableCollection<PlacedInstrument> Instruments { get; } = new();

    /// <summary>
    /// 台面上任何东西变了都会触发：尺寸、增删仪器、以及某台仪器的名称/位置/角度。
    /// </summary>
    /// <remarks>
    /// 做成"从模型往外冒"而不是"每个调用点自己记得标脏"，是因为后者一定会漏。
    /// 属性面板里改个名字、拖动改坐标、键盘微调——只要有一条路忘了标脏，
    /// 用户就会在关窗口时被无声地吞掉改动。这类静默丢失是最不能接受的。
    /// </remarks>
    public event EventHandler? Changed;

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

    private void OnInstrumentsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Reset 时 OldItems 是空的，拿不到被移走的那些，只能整表重挂。
        // 重复 -= 是安全的（没订阅过就是空操作），所以先减后加不会累积重复订阅。
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            foreach (var instrument in Instruments)
            {
                instrument.PropertyChanged -= OnInstrumentPropertyChanged;
                instrument.PropertyChanged += OnInstrumentPropertyChanged;
            }
        }
        else
        {
            foreach (PlacedInstrument instrument in e.OldItems ?? Array.Empty<object>())
            {
                instrument.PropertyChanged -= OnInstrumentPropertyChanged;
            }

            foreach (PlacedInstrument instrument in e.NewItems ?? Array.Empty<object>())
            {
                instrument.PropertyChanged += OnInstrumentPropertyChanged;
            }
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void OnInstrumentPropertyChanged(object? sender, PropertyChangedEventArgs e)
        => Changed?.Invoke(this, EventArgs.Empty);

    private void Set(ref double field, double value)
    {
        if (Math.Abs(field - value) < 1e-9)
        {
            return;
        }

        field = value;
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
