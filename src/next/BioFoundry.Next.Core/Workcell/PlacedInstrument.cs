using System.Runtime.CompilerServices;
using BioFoundry.Next.Core.Audit;
using BioFoundry.Next.Core.Values;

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
    private IReadOnlyDictionary<string, string> _connection = ArgumentMap.Empty;
    private bool _simulated;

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
    /// <summary>
    /// 这一台的连接参数：IP、串口号、从站号这些。
    /// </summary>
    /// <remarks>
    /// 跟着<b>实例</b>走，不跟型号走：同一款泵摆两台，串口不同。
    /// 型号那边只给模板（传输方式、默认端口），见
    /// <c>InstrumentDefinition.ConnectionTemplate</c>。
    /// </remarks>
    public IReadOnlyDictionary<string, string> Connection
    {
        get => _connection;
        set
        {
            var next = ArgumentMap.Copy(value);

            if (ArgumentMap.SameContent(_connection, next))
            {
                return;
            }

            var old = _connection;
            _connection = next;

            Note(nameof(Connection), ArgumentMap.Format(old), ArgumentMap.Format(next));
        }
    }

    /// <summary>改一项连接参数。</summary>
    public void SetConnection(string key, string? value)
        => Connection = ArgumentMap.With(_connection, key, value);

    /// <summary>
    /// 这一台走仿真，不接真硬件。
    /// </summary>
    /// <remarks>
    /// <b>按台记，不按整个工作站记。</b>调一份新方法时常常是十几台真的、
    /// 一台还没到货的走仿真；只有全局开关的话，那一台没到货就得整台面仿真，
    /// 而那样验出来的东西说明不了任何问题。
    ///
    /// 运行页必须把仿真的那几台标出来——一份"跑通了"的记录，
    /// 如果其中一台是仿真的，那句"跑通了"的含义完全不同。
    /// </remarks>
    public bool IsSimulated
    {
        get => _simulated;
        set
        {
            if (_simulated == value)
            {
                return;
            }

            _simulated = value;
            Note(nameof(IsSimulated), (!value).ToString(), value.ToString());
        }
    }

    public event EventHandler<ModelChangedEventArgs>? Changed;

    /// <summary>
    /// 记一笔改动。
    /// </summary>
    /// <remarks>
    /// <see cref="Set{T}"/> 只认"比较得出相等"的值，而连接参数是一张表——
    /// 表和表的相等要按内容比。所以这一条单独走，但记账走同一个口子：
    /// 审计流水只能有一个入口，两个入口迟早有一个忘了写。
    /// </remarks>
    private void Note(string property, string? before, string? after)
        => Changed?.Invoke(this, new ModelChangedEventArgs(new ModelChange(
            AuditKind, Id, _instanceName, property, before, after)));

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
