using System.Runtime.CompilerServices;
using BioFoundry.Next.Core.Audit;

namespace BioFoundry.Next.Core.Workcell;

/// <summary>台面上已放置的一台设备。</summary>
public sealed class PlacedInstrument
{
    /// <summary>审计记录里这类对象的名称。</summary>
    public const string AuditKind = "设备";

    private string _instanceName = string.Empty;
    private double _leftInMillimeters;
    private double _topInMillimeters;
    private double _rotationInDegrees;

    public PlacedInstrument(Guid id, string definitionId)
    {
        Id = id;
        DefinitionId = definitionId;
    }

    /// <summary>
    /// 实例的稳定标识。
    /// </summary>
    /// <remarks>
    /// <b>所有引用这台设备的东西都必须用这个 ID，不许用 InstanceName。</b>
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
    /// 变了。载荷里带着改了哪个属性、旧值和新值。
    /// </summary>
    /// <remarks>
    /// 刻意不用 <c>INotifyPropertyChanged</c>：那个接口只说"某个属性变了"，
    /// 不带旧值，审计就补不出"从 900 改成了 1200"。
    /// 两套通知机制并存迟早会不一致，所以只留这一套，界面层自己适配。
    /// </remarks>
    public event EventHandler<ModelChangedEventArgs>? Changed;

    private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        var old = field;
        field = value;

        Changed?.Invoke(this, new ModelChangedEventArgs(new ModelChange(
            AuditKind, Id, _instanceName,
            name ?? string.Empty,
            ModelChange.Format(old),
            ModelChange.Format(value))));
    }
}
