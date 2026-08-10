using BioFoundry.Next.Core.Audit;
using Avalonia.Media.Imaging;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Services;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>台面画布上的一台仪器。</summary>
/// <remarks>
/// 模型里只有毫米，像素只存在于这一层。缩放变化时由 <see cref="ApplyScale"/> 重算，
/// 不用 MultiBinding + 转换器——那样每个属性都要挂一套转换链，
/// 出错时也很难查是哪一环。
/// </remarks>
public sealed class PlacedInstrumentViewModel : ObservableObject
{
    private readonly PlacedInstrument _model;
    private double _scale;
    private bool _isSelected;

    public PlacedInstrumentViewModel(PlacedInstrument model, InstrumentDefinition definition, double scale)
    {
        _model = model;
        Definition = definition;
        _scale = scale;

        DriverText = InstrumentDetails.DescribeDriver(definition);
        Connections = InstrumentDetails.Connections(model, definition);
        Capabilities = InstrumentDetails.Capabilities(definition);
        Specifications = InstrumentDetails.Specifications(definition);
        Telemetry = InstrumentDetails.Telemetry(definition);

        _model.Changed += OnModelChanged;
    }

    /// <summary>
    /// 断开与模型的订阅。重建画布前必须对旧的每一个都调一次。
    /// </summary>
    /// <remarks>
    /// 模型比视图模型活得久（模型属于方法，视图模型属于当前这次渲染）。
    /// 不断开的话，每来回切一次页面就在每台仪器上多挂一个处理器，
    /// 旧视图模型也被事件列表拽着不放——回调次数和内存都会随切换次数线性涨。
    /// </remarks>
    public void Detach() => _model.Changed -= OnModelChanged;

    private void OnModelChanged(object? sender, ModelChangedEventArgs e)
    {
        // 名字不参与几何计算，单独转发，免得每改一个字就把四个像素值全刷一遍。
        if (e.Change.Property == nameof(PlacedInstrument.InstanceName))
        {
            RaisePropertyChanged(nameof(InstanceName));

            // 名字现在只在悬停提示里露面，改了名不刷这一条的话，
            // 提示上会一直是旧名字——而台面上再没有第二处能看出不对。
            RaisePropertyChanged(nameof(ToolTipText));
            return;
        }

        if (e.Change.Property == nameof(PlacedInstrument.IsSimulated))
        {
            RaisePropertyChanged(nameof(IsSimulated));
            return;
        }

        // 连接参数由 ConnectionFieldViewModel 自己通知，这里没有要刷的。
        // 但必须拦下来：在 IP 框里敲一个字符就是一次 Changed，
        // 掉进下面的几何刷新等于每敲一下重排一次台面。
        if (e.Change.Property == nameof(PlacedInstrument.Connection))
        {
            return;
        }

        RaiseGeometryChanged();
    }

    public InstrumentDefinition Definition { get; }

    public Guid Id => _model.Id;

    public string InstanceName
    {
        get => _model.InstanceName;
        set
        {
            if (_model.InstanceName != value)
            {
                _model.InstanceName = value;
                RaisePropertyChanged();
            }
        }
    }

    /// <summary>矢量图形键，界面拼成 <c>Shape.{0}</c>。照片缺失时回落到它。</summary>
    public string ShapeKey => Definition.ShapeKey;

    /// <summary>
    /// 悬停提示：名字、型号、占地。
    /// </summary>
    /// <remarks>
    /// 台面上不画名字牌了（那里只有设备本身），所以名字必须在这儿找得到。
    /// 尺寸没核实过的要在这句话里说出来——台面布局的全部意义就在尺寸真实，
    /// 而"估的"和"量过的"在屏幕上长得一模一样。
    /// </remarks>
    public string ToolTipText
    {
        get
        {
            var name = string.IsNullOrWhiteSpace(InstanceName)
                ? Definition.DisplayName
                : $"{InstanceName}\n{Definition.DisplayName}";

            return Definition.DimensionsVerified
                ? $"{name}\n占地 {FootprintText}"
                : $"{name}\n占地 {FootprintText}（估算值，未按厂商规格核实）";
        }
    }

    /// <summary>设备照片。null 表示还没放图。</summary>
    public Bitmap? Photo { get; init; }

    public bool HasPhoto => Photo is not null;

    /// <summary>属性面板上那张大图（<c>{驱动id}@2x.png</c>）。</summary>
    /// <remarks>
    /// 台面上那张是几十像素见方的缩略图，放大到属性面板会糊。
    /// 缺大图时<b>退回用缩略图</b>而不是留白：糊一点也比一块空白强，
    /// 空白会让人以为这台设备没配好。缺哪张图由「图片自检」如实报。
    /// </remarks>
    public Bitmap? LargePhoto { get; init; }

    /// <summary>属性面板上显示哪一张：优先大图，其次缩略图，都没有就不显示。</summary>
    public Bitmap? PanelPhoto => LargePhoto ?? Photo;

    public bool HasPanelPhoto => PanelPhoto is not null;

    // ==================== 接入 ====================

    /// <summary>器皿：只占台面位置，没有驱动也没有能力。</summary>
    public bool IsWare => Definition.IsWare;

    public bool HasDriver => !Definition.IsWare;

    /// <summary>形如「SiLA 2 · 1.4.2」，器皿则是「器皿，不带驱动」。</summary>
    public string DriverText { get; }

    /// <summary>
    /// 这一台走仿真，不接真硬件。
    /// </summary>
    /// <remarks>
    /// 按台记，不按整个工作站记：调一份新方法时常常是十几台真的、一台还没到货。
    /// 只有全局开关的话，那一台没到货就得整台面仿真，而那样验出来的东西
    /// 说明不了任何问题。
    /// </remarks>
    public bool IsSimulated
    {
        get => _model.IsSimulated;
        set
        {
            _model.IsSimulated = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>连接参数的几格。模板里的键在前，实例上多出来的补在后面。</summary>
    public IReadOnlyList<ConnectionFieldViewModel> Connections { get; }

    public bool HasConnections => Connections.Count > 0;

    /// <summary>这台设备声明的能力，逐项带限值和规格。</summary>
    public IReadOnlyList<CapabilityRowViewModel> Capabilities { get; }

    public bool HasCapabilities => Capabilities.Count > 0;

    /// <summary>
    /// 带驱动却一项能力都没声明。
    /// </summary>
    /// <remarks>
    /// 器皿没有能力是正常的，所以这一条只对带驱动的设备成立。
    /// 不区分的话，每一件反应块的属性面板上都会挂一条"没有声明能力"的警告，
    /// 而那正是让人学会无视警告的做法。
    /// </remarks>
    public bool ShowNoCapabilityNote => HasDriver && Capabilities.Count == 0;

    /// <summary>型号自己的规格。只给人看，不参与判断。</summary>
    public IReadOnlyList<DetailRowViewModel> Specifications { get; }

    public bool HasSpecifications => Specifications.Count > 0;

    /// <summary>这台设备持续报上来的几路数。</summary>
    public IReadOnlyList<DetailRowViewModel> Telemetry { get; }

    public bool HasTelemetry => Telemetry.Count > 0;

    /// <summary>占地尺寸未经厂商规格核实。界面要把这件事说出来。</summary>
    public bool DimensionsUnverified => !Definition.DimensionsVerified;

    // ---- 毫米（权威值，双向绑定到属性面板）----

    public double LeftInMillimeters
    {
        get => _model.LeftInMillimeters;
        set
        {
            _model.LeftInMillimeters = value;
            RaisePropertyChanged();
        }
    }

    public double TopInMillimeters
    {
        get => _model.TopInMillimeters;
        set
        {
            _model.TopInMillimeters = value;
            RaisePropertyChanged();
        }
    }

    public double RotationInDegrees
    {
        get => _model.RotationInDegrees;
        set
        {
            _model.RotationInDegrees = value;
            RaisePropertyChanged();
        }
    }

    public double WidthInMillimeters => Definition.WidthInMillimeters;

    public double DepthInMillimeters => Definition.DepthInMillimeters;

    /// <summary>形如 "1200 × 800 mm"，属性面板与提示上用。</summary>
    public string FootprintText =>
        $"{Definition.WidthInMillimeters:0} × {Definition.DepthInMillimeters:0} mm";

    // ---- 像素（由毫米 × 缩放推出，只读）----

    public double Left => _model.LeftInMillimeters * _scale;

    public double Top => _model.TopInMillimeters * _scale;

    public double Width => Definition.WidthInMillimeters * _scale;

    public double Height => Definition.DepthInMillimeters * _scale;

    /// <summary>
    /// 设备图相对占地矩形的放大倍数。
    /// </summary>
    /// <remarks>
    /// <b>照片画得比占地矩形大，是对的，不是画错了。</b>
    /// 占地是<b>俯视</b>的那块地方，而设备照片是三刻四分之三视角的产品图——
    /// 它把设备的高度也画进去了。一台台面高度和进深差不多的仪器，
    /// 在 30~45° 的视角下，图的竖向范围大约是进深的 1.4 倍。
    /// 等距地图画房子也是这个道理：房子比它的地块高。
    ///
    /// 严格塞进占地矩形的话，设备会小得看不清型号，而<b>认设备靠的就是那张图</b>——
    /// 台面上已经没有名字牌了。真正的占地仍然随时问得到：悬停或选中时
    /// 那圈线画的就是它。
    ///
    /// 代价说清楚：<b>能点中的范围仍然是占地矩形</b>，不是照片。
    /// 点在探出去的那一圈上不会选中这台设备。让命中范围跟着照片走的话，
    /// 相邻两台的透明外圈会互相盖住，"点哪台"就变成了 z 序的函数——
    /// 那比"点设备落脚的地方"难解释得多。
    /// </remarks>
    public const double PhotoScale = 1.4;

    public double PhotoWidth => Width * PhotoScale;

    public double PhotoHeight => Height * PhotoScale;

    public bool IsSelected
    {
        get => _isSelected;
        set => Set(ref _isSelected, value);
    }

    public void ApplyScale(double scale)
    {
        if (Math.Abs(_scale - scale) < double.Epsilon)
        {
            return;
        }

        _scale = scale;
        RaiseGeometryChanged();
    }

    /// <summary>按毫米平移。拖拽和方向键都走这里，保证模型永远是权威值。</summary>
    public void MoveBy(double deltaXInMillimeters, double deltaYInMillimeters)
    {
        LeftInMillimeters += deltaXInMillimeters;
        TopInMillimeters += deltaYInMillimeters;
    }

    private void RaiseGeometryChanged()
    {
        RaisePropertyChanged(nameof(Left));
        RaisePropertyChanged(nameof(Top));
        RaisePropertyChanged(nameof(Width));
        RaisePropertyChanged(nameof(Height));
        RaisePropertyChanged(nameof(PhotoWidth));
        RaisePropertyChanged(nameof(PhotoHeight));
        RaisePropertyChanged(nameof(LeftInMillimeters));
        RaisePropertyChanged(nameof(TopInMillimeters));
        RaisePropertyChanged(nameof(RotationInDegrees));
    }
}
