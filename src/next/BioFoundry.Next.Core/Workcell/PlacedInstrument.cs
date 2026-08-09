using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BioFoundry.Next.Core.Workcell;

/// <summary>台面上已放置的一台仪器。</summary>
public sealed class PlacedInstrument : INotifyPropertyChanged
{
    private string _instanceName = string.Empty;
    private double _leftInMillimeters;
    private double _topInMillimeters;
    private double _rotationInDegrees;
    private double? _reachInMillimeters;

    public PlacedInstrument(Guid id, string definitionId)
    {
        Id = id;
        DefinitionId = definitionId;
    }

    /// <summary>
    /// 实例的稳定标识。
    /// </summary>
    /// <remarks>
    /// <b>所有引用这台仪器的东西都必须用这个 ID，不许用 InstanceName。</b>
    /// 老代码把示教点存成 <c>&lt;实例名&gt; Locations.xml</c>、
    /// 库存表命名为 <c>&lt;实例名&gt;_&lt;配置名&gt;_Stacks</c>、
    /// 变量叫 <c>Plate On &lt;实例名&gt;</c>，而布局里重命名设备没有配套改名逻辑——
    /// 丢示教点等于机械臂撞机。这个坑从第一天就要堵死。
    /// </remarks>
    public Guid Id { get; }

    /// <summary>对应 <see cref="InstrumentDefinition.Id"/>。</summary>
    public string DefinitionId { get; }

    /// <summary>显示名。可以随便改，不承担任何标识职责。</summary>
    public string InstanceName
    {
        get => _instanceName;
        set => Set(ref _instanceName, value);
    }

    /// <summary>左上角横坐标（毫米，台面左边缘起算）。</summary>
    public double LeftInMillimeters
    {
        get => _leftInMillimeters;
        set => Set(ref _leftInMillimeters, value);
    }

    /// <summary>左上角纵坐标（毫米，台面上边缘起算）。</summary>
    public double TopInMillimeters
    {
        get => _topInMillimeters;
        set => Set(ref _topInMillimeters, value);
    }

    /// <summary>绕自身中心的旋转角，顺时针为正。</summary>
    public double RotationInDegrees
    {
        get => _rotationInDegrees;
        set => Set(ref _rotationInDegrees, value);
    }

    /// <summary>
    /// 这一台的实际作业半径（毫米）。null 表示沿用型号的默认值。
    /// </summary>
    /// <remarks>
    /// 单独存一份而不是只用型号默认值：同一型号装在不同高度、配不同夹爪、
    /// 加不加导轨，可达范围都不一样。这是只有现场知道的数，必须能改并且要存下来。
    /// </remarks>
    public double? ReachInMillimeters
    {
        get => _reachInMillimeters;
        set => Set(ref _reachInMillimeters, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
