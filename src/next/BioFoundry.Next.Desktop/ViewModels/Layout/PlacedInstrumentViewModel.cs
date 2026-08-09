using System.ComponentModel;
using BioFoundry.Next.Core.Workcell;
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

        _model.PropertyChanged += OnModelPropertyChanged;
    }

    /// <summary>
    /// 断开与模型的订阅。重建画布前必须对旧的每一个都调一次。
    /// </summary>
    /// <remarks>
    /// 模型比视图模型活得久（模型属于方法，视图模型属于当前这次渲染）。
    /// 不断开的话，每来回切一次页面就在每台仪器上多挂一个处理器，
    /// 旧视图模型也被事件列表拽着不放——回调次数和内存都会随切换次数线性涨。
    /// </remarks>
    public void Detach() => _model.PropertyChanged -= OnModelPropertyChanged;

    private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // 名字不参与几何计算，单独转发，免得每改一个字就把四个像素值全刷一遍。
        if (e.PropertyName == nameof(PlacedInstrument.InstanceName))
        {
            RaisePropertyChanged(nameof(InstanceName));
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

    /// <summary>类别键，界面拼成 <c>Category.{0}</c> 取色条颜色。</summary>
    public string CategoryKey => Definition.Category.ToString();

    /// <summary>矢量图形键，界面拼成 <c>Shape.{0}</c>。</summary>
    public string ShapeKey => Definition.ShapeKey;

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

    public bool IsRobot => Definition.Category == InstrumentCategory.Robot;

    /// <summary>
    /// 这一台的作业半径（毫米）。留空表示沿用型号默认值。
    /// </summary>
    /// <remarks>
    /// 属性面板直接绑这个。填 0 和留空是两回事：0 表示"够不着任何东西"，
    /// 留空表示"按型号默认值算"。所以类型是可空的，不能用 0 当哨兵值。
    /// </remarks>
    public double? ReachInMillimeters
    {
        get => _model.ReachInMillimeters;
        set
        {
            _model.ReachInMillimeters = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>实际生效的作业半径：优先用这一台的覆盖值，否则用型号默认值。</summary>
    public double? EffectiveReachInMillimeters
        => _model.ReachInMillimeters ?? Definition.ReachInMillimeters;

    /// <summary>有作业半径可画。</summary>
    public bool HasReach => EffectiveReachInMillimeters is > 0;

    public string ReachText => EffectiveReachInMillimeters is { } reach
        ? $"{reach:0} mm"
        : "—";

    // ---- 作业半径圆环（像素，相对台面左上角）----

    public double ReachDiameter => (EffectiveReachInMillimeters ?? 0) * 2 * _scale;

    public double ReachLeft => (_model.LeftInMillimeters + Definition.WidthInMillimeters / 2
                                - (EffectiveReachInMillimeters ?? 0)) * _scale;

    public double ReachTop => (_model.TopInMillimeters + Definition.DepthInMillimeters / 2
                               - (EffectiveReachInMillimeters ?? 0)) * _scale;

    /// <summary>形如 "1200 × 800 mm"，属性面板与提示上用。</summary>
    public string FootprintText =>
        $"{Definition.WidthInMillimeters:0} × {Definition.DepthInMillimeters:0} mm";

    // ---- 像素（由毫米 × 缩放推出，只读）----

    public double Left => _model.LeftInMillimeters * _scale;

    public double Top => _model.TopInMillimeters * _scale;

    public double Width => Definition.WidthInMillimeters * _scale;

    public double Height => Definition.DepthInMillimeters * _scale;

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
        RaisePropertyChanged(nameof(LeftInMillimeters));
        RaisePropertyChanged(nameof(TopInMillimeters));
        RaisePropertyChanged(nameof(RotationInDegrees));

        // 作业半径圆环跟着仪器走，位置和大小都要重算。
        RaisePropertyChanged(nameof(ReachInMillimeters));
        RaisePropertyChanged(nameof(EffectiveReachInMillimeters));
        RaisePropertyChanged(nameof(HasReach));
        RaisePropertyChanged(nameof(ReachText));
        RaisePropertyChanged(nameof(ReachDiameter));
        RaisePropertyChanged(nameof(ReachLeft));
        RaisePropertyChanged(nameof(ReachTop));
    }
}
