namespace BioFoundry.Next.Core.Programs;

/// <summary>
/// 方法文件的磁盘格式。
/// </summary>
/// <remarks>
/// <b>这一层刻意与运行时模型分开。</b>
///
/// 老代码用 XmlSerializer 直接序列化领域对象，结果是 CLR 类名即元素名、
/// 属性名即字段名——反编译产生的 <c>IsSelectedPrivate</c> 这类名字直接写进了用户文件，
/// 之后想改类名就会让老文件打不开，改属性名则会静默丢数据
/// （比如 IsInSimulationMode 丢了会变成 false，直接跑真机）。
///
/// 有了这一层，运行时模型怎么重构都不影响文件格式；
/// 文件格式要变时，改的是这里的映射，而且看得见。
/// </remarks>
public sealed class ProgramDocument
{
    /// <summary>格式版本。老代码三种文件都没有版本号也没有迁移代码，不要重蹈。</summary>
    public int SchemaVersion { get; set; } = CurrentSchemaVersion;

    /// <summary>标记这是本程序的方法文件，用于把它和同扩展名的别的文件区分开。</summary>
    public string Kind { get; set; } = DocumentKind;

    public string Name { get; set; } = string.Empty;

    public DeckDocument Deck { get; set; } = new();

    public const int CurrentSchemaVersion = 1;

    public const string DocumentKind = "biofoundry.program";
}

public sealed class DeckDocument
{
    public double WidthInMillimeters { get; set; } = 3000;

    public double DepthInMillimeters { get; set; } = 1800;

    public List<PlacedInstrumentDocument> Instruments { get; set; } = new();
}

public sealed class PlacedInstrumentDocument
{
    /// <summary>实例的稳定标识。示教点、库存表等一切引用都指向它，不能重新生成。</summary>
    public Guid Id { get; set; }

    /// <summary>型号定义 Id，对应仪器目录里的条目。</summary>
    public string DefinitionId { get; set; } = string.Empty;

    public string InstanceName { get; set; } = string.Empty;

    public double LeftInMillimeters { get; set; }

    public double TopInMillimeters { get; set; }

    public double RotationInDegrees { get; set; }

    /// <summary>作业半径覆盖值。null 表示沿用型号默认值——不要写成 0，0 是"够不着任何东西"。</summary>
    public double? ReachInMillimeters { get; set; }
}
