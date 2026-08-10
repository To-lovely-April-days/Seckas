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
///
/// <b>枚举一律存字符串字面量，不写 <c>nameof(SomeEnum.Value)</c>。</b>
/// 写 nameof 是把文件格式绑到了 CLR 标识符上：有人把 <c>Draft</c> 改名成
/// <c>Editing</c>，编译照过，但从此存出去的是另一个字符串，
/// 而所有老文件读回来会静默落到兜底值。
///
/// 配套的规矩在 <see cref="JsonProgramStore"/>：枚举与字符串之间
/// <b>逐个列出来映射</b>，不用 <c>Enum.TryParse</c> 兜底。
/// 这样改枚举名会当场编译不过，逼人决定要不要写迁移，
/// 而不是等用户报告"打开老方法之后状态全变成草稿了"。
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

    /// <summary>配方库。同 <see cref="Processes"/>，是在 schemaVersion 1 上追加的。</summary>
    public List<RecipeDocument> Recipes { get; set; } = new();

    /// <summary>批次。</summary>
    public List<BatchDocument> Batches { get; set; } = new();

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

    /// <summary>
    /// 这一台的连接参数：IP、串口号、从站号这些。
    /// </summary>
    /// <remarks>
    /// <b>跟着方法存，不放全局设置里。</b>台面属于方法，连接参数属于台面上的那一台——
    /// 把一份方法拷到备用机上，它描述的仍然是同一套硬件接线。
    ///
    /// 只存<b>按台填的那些</b>：模板里已经有值的（波特率、TLS）不重复存一遍，
    /// 存了的话驱动升级换了默认值，老方法会把旧默认值当成用户的选择带回来。
    /// </remarks>
    public Dictionary<string, string> Connection { get; set; } = new();

    /// <summary>这一台走仿真。</summary>
    /// <remarks>
    /// 必须存盘。一份"跑通了"的记录，如果其中一台是仿真的，那句"跑通了"的含义完全不同，
    /// 而这件事只有存下来才追得回去。
    /// </remarks>
    public bool IsSimulated { get; set; }
}

public sealed class WorkcellProcessDocument
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>由哪个批次展开出来的。手写的流程为空。</summary>
    public Guid? SourceBatchId { get; set; }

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

    /// <summary>批式还是流动。</summary>
    public string Subject { get; set; } = "Vessel";

    /// <summary>展开时落在哪台设备上。手写的工序为空。</summary>
    public Guid? TargetInstrumentId { get; set; }

    /// <summary>落在设备上的哪一组位。位号本身在 VesselSpec。</summary>
    public string TargetZoneGroupId { get; set; } = string.Empty;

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

    /// <summary>已经代入过的参数值。这一层不该再有 <c>{变量}</c>。</summary>
    public Dictionary<string, string> Arguments { get; set; } = new();

    /// <summary>
    /// 时序。
    /// </summary>
    /// <remarks>
    /// 时长存成秒数而不是 <c>TimeSpan</c>：JSON 里的 TimeSpan 是
    /// <c>"01:30:00"</c> 这种格式字符串，用别的语言读要额外写解析。
    /// 审计和运行记录都可能被外部系统读，数字最省事。
    /// </remarks>
    public double? TargetSeconds { get; set; }

    public double? MinimumSeconds { get; set; }

    public double? MaximumSeconds { get; set; }

    /// <summary>超限的后果等级。<b>缺省是 Bounded 不是 Flexible</b>，理由见 TimingTolerance。</summary>
    public string Tolerance { get; set; } = "Bounded";
}

/// <summary>一份配方（某一个版本）。</summary>
public sealed class RecipeDocument
{
    /// <summary>这个版本的标识。批次钉的是它。</summary>
    public Guid Id { get; set; }

    /// <summary>跨版本不变的族标识。</summary>
    public Guid FamilyId { get; set; }

    public int Version { get; set; } = 1;

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>批式还是流动。</summary>
    public string Subject { get; set; } = "Vessel";

    /// <summary>草稿 / 复核中 / 已批准 / 已停用。</summary>
    public string Status { get; set; } = "Draft";

    public List<RecipeVariableDocument> Variables { get; set; } = new();

    public List<RecipeStepDocument> Steps { get; set; } = new();

    /// <summary>电子签名。<b>内容哈希一起存</b>，否则事后无从判断签的是不是当前这份。</summary>
    public List<SignatureDocument> Signatures { get; set; } = new();
}

public sealed class RecipeVariableDocument
{
    public Guid Id { get; set; }

    /// <summary>步骤模板里 <c>{…}</c> 引用的名字。</summary>
    public string Key { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    /// <summary>数值 / 时长 / 文本 / 选项 / 是否 / 物料 / 位号。</summary>
    public string Kind { get; set; } = "Text";

    public string Unit { get; set; } = string.Empty;

    public string DefaultValue { get; set; } = string.Empty;

    public double? Minimum { get; set; }

    public double? Maximum { get; set; }

    public List<string> Choices { get; set; } = new();

    /// <summary>批次可改。这就是"安全的修改区域"那一位。</summary>
    public bool IsBatchEditable { get; set; }

    /// <summary>必须由批次给出值。</summary>
    public bool IsRequired { get; set; }

    public string Note { get; set; } = string.Empty;
}

public sealed class RecipeStepDocument
{
    public Guid Id { get; set; }

    public string OperationId { get; set; } = string.Empty;

    /// <summary>可以带 <c>{变量}</c>。</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>参数模板，值可以带 <c>{变量}</c>。</summary>
    public Dictionary<string, string> Arguments { get; set; } = new();

    /// <summary>
    /// 三个时长都存成<b>文本</b>而不是秒数。
    /// </summary>
    /// <remarks>
    /// 这一层的时长可能整段就是一个变量引用（<c>{滴加时间}</c>），
    /// 存成数字就没地方放它了。流程步骤那边才是数字——那一层已经代入完毕。
    /// </remarks>
    public string Duration { get; set; } = string.Empty;

    public string MinimumDuration { get; set; } = string.Empty;

    public string MaximumDuration { get; set; } = string.Empty;

    public string Tolerance { get; set; } = "Bounded";

    /// <summary>固定指派的设备。留空表示由调度器按能力挑。</summary>
    public Guid? InstrumentId { get; set; }

    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// 块里面的步骤。只有「重复」这类容器动词才会有。
    /// </summary>
    /// <remarks>
    /// <b>存盘必须带上它。</b>漏掉的话，建好一个重复块、存盘、再打开，
    /// 块里的步骤全没了——而界面上那个块还在，看起来只是"空块"，
    /// 谁也不会想到是存盘丢的。这类丢数据的错没有任何补救余地。
    ///
    /// 老文件里没有这个字段，反序列化出来是空表，正好等于"平铺的一步"。
    /// </remarks>
    public List<RecipeStepDocument> Children { get; set; } = new();
}

public sealed class SignatureDocument
{
    public string ActorId { get; set; } = string.Empty;

    public string ActorName { get; set; } = string.Empty;

    public string ActorRole { get; set; } = string.Empty;

    public DateTimeOffset At { get; set; }

    /// <summary>编写 / 复核 / 批准放行。</summary>
    public string Meaning { get; set; } = string.Empty;

    /// <summary>被签内容的哈希。内容一变，签名就对不上，这才叫签名。</summary>
    public string ContentHash { get; set; } = string.Empty;

    public string? Reason { get; set; }
}

public sealed class BatchDocument
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>引用的配方<b>版本</b>，不是配方族。</summary>
    public Guid RecipeId { get; set; }

    /// <summary>配方名的快照。配方改名之后，这里仍然是当时的名字。</summary>
    public string RecipeName { get; set; } = string.Empty;

    public int RecipeVersion { get; set; }

    /// <summary>逐位映射 / 全因子 / 工作单导入。</summary>
    public string Expansion { get; set; } = "Positional";

    /// <summary>并行 / 串行。缺省并行——老文件里没有这一项。</summary>
    public string Execution { get; set; } = "Parallel";

    /// <summary>在编 / 已发布。</summary>
    public string Status { get; set; } = "Draft";

    public string Note { get; set; } = string.Empty;

    public List<BatchTargetDocument> Targets { get; set; } = new();

    /// <summary>
    /// 取消勾选、但那一行的取值还留着的位子。
    /// </summary>
    /// <remarks>
    /// <b>连 Id 一起存。</b><see cref="RowOverrides"/> 按目标位的 Id 存，
    /// 不存这张单子的话，存盘再打开、把位子重新勾上会生成新的 Id——
    /// 于是那一行的取值永远够不着：界面上看不到，也删不掉。
    ///
    /// 只有确实填过取值的位子会进这张单子（见 <c>Batch.Retire</c>），
    /// 所以它不会随着来回勾选无限增长。
    /// </remarks>
    public List<BatchTargetDocument> RetiredTargets { get; set; } = new();

    public List<BatchFactorDocument> Factors { get; set; } = new();

    /// <summary>全批统一的取值覆盖。</summary>
    public Dictionary<string, string> Overrides { get; set; } = new();

    /// <summary>工作单。一项一行，键是变量名。</summary>
    public List<Dictionary<string, string>> Worklist { get; set; } = new();

    /// <summary>
    /// 单独某几个位上的取值。键是目标位的 Id。
    /// </summary>
    /// <remarks>
    /// 按目标位 Id 存而不是按行号，理由见 <c>Batch.RowOverrides</c>：
    /// 按行号的话，删掉一个目标位会让后面所有行的值集体串位，
    /// 而串位之后每一行看起来都还是合法的。
    ///
    /// Guid 不能直接当 JSON 的键，所以落成字符串；读回来认不出的键就丢掉——
    /// 那是它对应的目标位已经不在了，留着也没有归属。
    /// </remarks>
    public Dictionary<string, Dictionary<string, string>> RowOverrides { get; set; } = new();
}

public sealed class BatchTargetDocument
{
    public Guid Id { get; set; }

    /// <summary>哪台设备。</summary>
    public Guid? InstrumentId { get; set; }

    /// <summary>设备上的哪一组位，对应 ZoneGroup.Id。</summary>
    public string GroupId { get; set; } = string.Empty;

    /// <summary>组里的位号，对应 Zone.Address。三段合起来才是一个完整地址。</summary>
    public string Address { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public sealed class BatchFactorDocument
{
    public string VariableKey { get; set; } = string.Empty;

    public List<string> Levels { get; set; } = new();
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
