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

    /// <summary>
    /// 工作站流程。
    /// </summary>
    /// <remarks>
    /// 这是在 schemaVersion 1 上**追加**的字段，没有升版本：
    /// 早于它的文件里没有这一项，读出来是空列表，语义正确（那时候还没有流程）。
    /// 升版本要留给"读不出来或会读错"的改动，追加可选字段不算。
    /// </remarks>
    public List<WorkcellProcessDocument> Processes { get; set; } = new();

    /// <summary>
    /// 变更流水。
    /// </summary>
    /// <remarks>
    /// 跟着方法走：方法拷到另一台机器，它的历史也要跟过去。
    /// 黑灯运行没有目击者，这份记录就是唯一的目击者。
    /// </remarks>
    public List<ChangeEntryDocument> Journal { get; set; } = new();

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
}

public sealed class WorkcellProcessDocument
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>启动工序。运行开始时跑一次。</summary>
    public ProcessSequenceDocument Startup { get; set; } = new();

    /// <summary>收尾工序。运行结束时跑一次。</summary>
    public ProcessSequenceDocument Shutdown { get; set; } = new();

    public List<ProcessSequenceDocument> Sequences { get; set; } = new();
}

public sealed class ProcessSequenceDocument
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>容器规格（批式）或流路标识（流动）。</summary>
    public string VesselSpec { get; set; } = string.Empty;

    public List<ProcessStepDocument> Steps { get; set; } = new();
}

public sealed class ProcessStepDocument
{
    public Guid Id { get; set; }

    /// <summary>对应 ProcessOperation.Id。目录里找不到时这一步会被跳过并记一条警告。</summary>
    public string OperationId { get; set; } = string.Empty;

    /// <summary>执行这一步的仪器。<b>存 GUID，不存实例名</b>——名字随时会改。</summary>
    public Guid? InstrumentId { get; set; }

    public string DisplayName { get; set; } = string.Empty;
}

/// <summary>审计流水里的一条。</summary>
/// <remarks>
/// 刻意写成扁平结构而不是嵌套 ModelChange：审计记录要能直接映射成一张表，
/// 也要能在不认识本程序模型的工具里读懂（合规审计常常用 Excel 看）。
/// </remarks>
public sealed class ChangeEntryDocument
{
    public long Sequence { get; set; }

    public DateTimeOffset At { get; set; }

    public string ActorId { get; set; } = string.Empty;

    public string ActorName { get; set; } = string.Empty;

    public string ActorRole { get; set; } = string.Empty;

    public string TargetKind { get; set; } = string.Empty;

    public Guid TargetId { get; set; }

    public string TargetName { get; set; } = string.Empty;

    public string Property { get; set; } = string.Empty;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? Reason { get; set; }
}
