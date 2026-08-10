using BioFoundry.Next.Core.Alarms;
using BioFoundry.Next.Core.Values;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 这个动词从哪一项参数取料、按哪一项参数算量。
/// </summary>
/// <remarks>
/// <b>由动词自己声明，不由算的人按 Id 猜。</b>「滴加」有三个数值参数
/// （加入量、速率、控温上限），只有加入量是消耗；这件事只有写动词的人知道。
/// 按 Id 写一串 if 的话，驱动接进来一个我们没听说过的加料动词，
/// 它加的料就永远不进物料表——而表看起来仍然是完整的。
/// 和能力用开放字符串是同一条理由。
/// </remarks>
/// <param name="MaterialKey">哪一项说的是"用什么"。</param>
/// <param name="AmountKey">哪一项说的是"用掉多少"。单位取那一项声明的单位。</param>
/// <param name="TimesKey">
/// 要乘的次数。洗涤那种是"每次用量 × 洗几次"。<c>null</c> 表示不乘。
/// </param>
public sealed record MaterialUse(string MaterialKey, string AmountKey, string? TimesKey = null);

/// <summary>
/// 一个操作需要填的一项参数。
/// </summary>
/// <remarks>
/// <b>这是 SOP 抽象成软件模块的落点。</b>「滴加」这个动词本身不含信息量，
/// 有信息量的是它要求你交代清楚：加什么、加多少、多久加完、加的时候维持什么温度。
/// 把这些写进声明，编辑器才能在用户拖进一步「滴加」时立刻把该填的格子摆出来，
/// 而不是给一个空白的备注框。
///
/// 声明还让"这一步没填全"变成可检查的事实。没有声明，缺参数只能等到
/// 驱动执行时才发现——黑灯运行里那已经太晚了。
///
/// 目录现在是写死的。真实来源应当是驱动程序集声明"我承担这个动词，
/// 需要这些参数"，驱动层还原后换实现，这个类型不用变。
/// </remarks>
/// <param name="Key">参数名，写进方法文件。形如 <c>温度</c> <c>转速</c>，对使用者可见。</param>
/// <param name="DisplayName">界面上的标签。</param>
/// <param name="Kind">值类型，决定用什么输入控件、怎么校验。</param>
/// <param name="Unit">单位。数值类才有意义。</param>
/// <param name="IsRequired">不填就不能跑。</param>
/// <param name="DefaultValue">拖进来时预填的值。留空表示不预填。</param>
/// <param name="Choices"><see cref="ValueKind.Choice"/> 的候选。</param>
/// <param name="Note">给填值的人的一句提示。</param>
/// <param name="OnlyWhenKey">
/// 只在同一步的另一项参数取到 <paramref name="OnlyWhenValues"/> 之一时才用得上。
/// <c>null</c> 表示总是要填。
/// </param>
/// <param name="OnlyWhenValues">配合 <paramref name="OnlyWhenKey"/> 使用。</param>
public sealed record OperationParameter(
    string Key,
    string DisplayName,
    ValueKind Kind,
    string? Unit = null,
    bool IsRequired = false,
    string? DefaultValue = null,
    IReadOnlyList<string>? Choices = null,
    string? Note = null,
    string? OnlyWhenKey = null,
    IReadOnlyList<string>? OnlyWhenValues = null)
{
    /// <summary>
    /// 在当前这组取值下，这一项要不要出现。
    /// </summary>
    /// <remarks>
    /// 「重复」按固定次数走时不该显示条件和位号组，按条件走时不该显示次数。
    /// 一次把五个格子全摆出来，填的人得先猜哪几个和自己有关——
    /// 而<b>猜错的那几个格子会被真的填上值</b>，然后谁也说不清这一步到底按什么跑。
    ///
    /// 不适用的参数一并不参与必填校验：否则会出现"这一项必填但你根本不该填"。
    /// </remarks>
    public bool AppliesTo(IReadOnlyDictionary<string, string> arguments)
    {
        if (OnlyWhenKey is null || OnlyWhenValues is null || OnlyWhenValues.Count == 0)
        {
            return true;
        }

        return arguments.TryGetValue(OnlyWhenKey, out var value)
            && OnlyWhenValues.Contains(value, StringComparer.Ordinal);
    }
}

/// <summary>
/// 一步操作在时间上的形态。
/// </summary>
/// <remarks>
/// GBG 的步骤全是"发一条指令、等它回来"的原子动作。化学不是：
/// 滴加、升温、保温都是**持续一段时间、期间还带着设定值**的过程，
/// 而且常常需要在途反馈（按温度调滴速、按压力调流量）。
/// 这个区分必须进模型，否则调度器无法知道一台设备会被占用多久，
/// 界面也无法表达"这一步现在进行到哪了"。
/// </remarks>
public enum OperationShape
{
    /// <summary>原子动作。发出去、等回来，时长基本固定。称量、取样、开合阀。</summary>
    Discrete,

    /// <summary>保持在某个设定值上一段时间。保温、搅拌、维持惰性气氛。</summary>
    Hold,

    /// <summary>沿一条轨迹变化。升温曲线、滴加速率曲线、流量爬坡。</summary>
    Ramp
}

/// <summary>
/// 一种可以放进流程的操作——把标准操作程序（SOP）里的一个动作抽象成软件模块。
/// </summary>
/// <remarks>
/// 命名对齐化学人写 SOP 时说的话：加热、搅拌、滴加、淬灭、萃取。
/// <b>不要用驱动的指令名当操作名</b>——那样每换一个厂商的设备，
/// 方法就要重写一遍；而 SOP 动词是跨厂商稳定的。
///
/// 真实来源最终应该是驱动程序集声明"我能承担哪些 SOP 动词"，
/// 驱动层还原之前先用声明式目录顶上。
/// </remarks>
public sealed record ProcessOperation
{
    /// <summary>稳定标识，形如 <c>thermal.heat</c>。写进方法文件，不要改。</summary>
    public required string Id { get; init; }

    /// <summary>SOP 里的说法。</summary>
    public required string DisplayName { get; init; }

    /// <summary>
    /// 在动词库里归到哪一组。<b>纯显示用途</b>——分组、色条、图标。
    /// </summary>
    /// <remarks>
    /// <b>不许拿它做任何调度或匹配判断。</b>"谁能做这件事"由
    /// <see cref="RequiredCapabilities"/> 回答，那是唯一的依据。
    ///
    /// 老代码把整个调度世界压进 <c>ProcessCategory</c> 的六个值，
    /// 2136 行调度逻辑的每一处特例都建立在那六个值上。
    /// 接入一台不属于那六类的设备，意味着改调度器。那不是插件架构。
    /// </remarks>
    public required InstrumentCategory Category { get; init; }

    /// <summary>
    /// 承担这个动词需要的能力。空表示不绑定硬件的流程控制步骤。
    /// </summary>
    /// <remarks>
    /// <b>是一组，不是一项。</b>能力按驱动实际暴露的指令切
    /// （见 <see cref="CapabilityIds"/>），所以一个动词往往要好几项：
    /// 「搅拌」要 <c>agitation.start</c> + <c>agitation.setSpeed</c>，
    /// 「保温」要 <c>thermal.hold</c> + <c>thermal.read</c>——
    /// 读不到内温的保温是开环加热，那不是保温。
    ///
    /// <b>一台设备要把这一组<i>全部</i>提供齐才算能做这一步。</b>
    /// 差一项就派不出去：能加热却读不到温度的设备去跑保温，
    /// 白天有人守着还能看着办，夜里没人时它会一直加下去。
    ///
    /// 标成 <c>required</c> 而不是给一个缺省值：<b>每个动词都必须表态</b>。
    /// 忘了填就默认成"不需要设备"的话，一个真正要设备的动词会被
    /// 静默当成流程控制步骤——排程时不占用任何资源，运行时才发现没人执行它。
    /// </remarks>
    public required IReadOnlyList<string> RequiredCapabilities { get; init; }

    /// <summary>一句话说明它干什么。</summary>
    public required string Description { get; init; }

    /// <summary>时间形态。决定界面上要不要给时长和设定值，也决定调度器怎么占用资源。</summary>
    public required OperationShape Shape { get; init; }

    /// <summary>
    /// 要填哪些参数。
    /// </summary>
    /// <remarks>
    /// 空列表表示这个动词不需要参数（目前只有少数几个）。
    /// <b>不要为了"看起来完整"编参数。</b>编出来的参数会让用户以为设备支持，
    /// 填了之后驱动根本不读，而这种失效是安静的。
    /// </remarks>
    public IReadOnlyList<OperationParameter> Parameters { get; init; } = Array.Empty<OperationParameter>();

    /// <summary>必填参数的名字。校验器据此判断"这一步没填全"。</summary>
    public IEnumerable<string> RequiredParameterKeys
        => Parameters.Where(p => p.IsRequired).Select(p => p.Key);

    /// <summary>在当前取值下真正必填的那些。不适用的参数不算漏填。</summary>
    public IEnumerable<string> RequiredParameterKeysFor(IReadOnlyDictionary<string, string> arguments)
        => Parameters.Where(p => p.IsRequired && p.AppliesTo(arguments)).Select(p => p.Key);

    /// <summary>
    /// 这一步能不能装子步骤。
    /// </summary>
    /// <remarks>
    /// <b>之前的判断是错的，这里改过来。</b>原来说"分支用标记 + 条件跳转表达，
    /// 不做嵌套块，SOP 本身是线性的"。SOP 是线性的没错，但这个产品要解决的是
    /// 「让客户的工程师自己改方法」，而<b>标记 + 回跳恰恰是汇编的表达方式</b>：
    /// 「萃取三次」写成 标记A … 重复(起始标记=A, 次数=3)，读的人得先在脑子里
    /// 把循环体重新拼出来，还看不出边界在哪、更没法把一步拖进循环里。
    ///
    /// 装得下子步骤，循环体就成了看得见的一块，"放进重复里面"才是一个动作
    /// 而不是一次推理。数据结构复杂一点，换编辑门槛低一截，这笔是划算的。
    /// </remarks>
    public bool IsContainer { get; init; }

    /// <summary>按名字找一项参数声明。方法文件可能来自装了别的驱动的机器，找不到返回 null。</summary>
    public OperationParameter? FindParameter(string key)
        => Parameters.FirstOrDefault(p => string.Equals(p.Key, key, StringComparison.Ordinal));

    /// <summary>
    /// 这个操作默认的时序等级。
    /// </summary>
    /// <remarks>
    /// 每个操作自带一个合理默认，用户可以在步骤上改。
    /// 滴加、淬灭这类默认就是 <see cref="TimingTolerance.Critical"/>——
    /// 让用户自己想起来去调高，等于指望没人会忘。
    /// </remarks>
    public TimingTolerance DefaultTolerance { get; init; } = TimingTolerance.Bounded;

    /// <summary>
    /// 取料步骤：物料由此进入这条工序。
    /// </summary>
    /// <remarks>
    /// 一条主工序通常以取料开头、以存回结尾。记下这两个标记，
    /// 是为了能提示"这条序列没交代物料从哪来"。只提示，不拦人——
    /// 物料也可能是上一条序列交接过来的。
    /// </remarks>
    public bool IsEntry { get; init; }

    /// <summary>存回步骤：物料由此离开这条工序。</summary>
    public bool IsExit { get; init; }

    /// <summary>
    /// 只在流动化学里可用，批式配方的动词库里不该列出来。
    /// </summary>
    /// <remarks>
    /// 明写一位，不从类别推。从类别推的话，加一个既能批式又能流动的动词
    /// （比如在线分析）就得先去改类别的语义，而类别是给人看的分组，
    /// 不该因为一个动词的可用范围而变形。
    /// </remarks>
    public bool IsFlowOnly { get; init; }

    /// <summary>不绑定硬件的流程控制步骤。</summary>
    public bool IsWorkflow => RequiredCapabilities.Count == 0;

    /// <summary>要哪几项能力，写成一行给人看。</summary>
    public string DescribeCapabilities()
        => RequiredCapabilities.Count == 0 ? "不绑定硬件" : string.Join(" + ", RequiredCapabilities);

    /// <summary>
    /// 这一步失败时预先备好的安全动作。<c>null</c> 表示停下来等人就行。
    /// </summary>
    /// <remarks>
    /// 放热失控、超压、失去惰性气氛，都不能"暂停并弹窗问操作员"——
    /// 等人来看的那几十秒就是事故。GBG 的错误处理全是"暂停并询问"，
    /// 那套模型在化学里不够用。
    ///
    /// <b>原来这里是一个 bool，而那个 bool 没有任何读它的地方。</b>
    /// 十一个动词上标着 true，谁也不做什么——一个没人读的安全标志
    /// 比没有更糟，它让人以为这件事已经有人管了。
    /// 换成动作集之后，<c>ReadinessValidator</c> 会在开跑之前
    /// 逐项核对这个台面做不做得到。
    /// </remarks>
    public SafeAction? SafeStateOnFault { get; init; }

    /// <summary>
    /// 这一步失败时报到哪一级。
    /// </summary>
    /// <remarks>
    /// 缺省是<b>故障</b>：这一条工序停下，台面上别的工序继续。
    /// 调到「安全停车」的门槛应当很高——那会连累所有不相干的活。
    /// </remarks>
    public AlarmLevel FaultLevel { get; init; } = AlarmLevel.Fault;

    /// <summary>失败时有备好的动作要执行。</summary>
    public bool RequiresSafeStateOnFault => SafeStateOnFault is { IsEmpty: false };

    /// <summary>
    /// 这一步会用掉料。<c>null</c> 表示不用，或者用量算不出来。
    /// </summary>
    /// <remarks>
    /// 「泵送」有料名但这里是 null：用量要靠流量乘时长，而流量还可能爬坡。
    /// <b>算不出来就不声明，别声明一个凑数的。</b>物料计算那边会把
    /// 这类动词单独列出来说"用了料但算不出量"——比给一个错数强得多。
    /// </remarks>
    public MaterialUse? Consumes { get; init; }
}

/// <summary>流程操作目录。</summary>
/// <remarks>
/// <b>这里没有"按类别取动词"的方法，是有意的。</b>
/// 「哪台设备能做哪些动词」由能力匹配回答（见 <c>DeckCapabilityIndex.OperationsFor</c>），
/// 目录这一层只管"有哪些动词"。留一个按类别筛的入口，
/// 就等于给回到类别驱动留了一条路。
/// </remarks>
public interface IProcessOperationCatalog
{
    /// <summary>全部动词。配方编辑器要用——配方不依赖任何台面，所以不能按设备筛。</summary>
    IReadOnlyList<ProcessOperation> All { get; }

    /// <summary>不绑定硬件的流程控制步骤。</summary>
    IReadOnlyList<ProcessOperation> GetWorkflowOperations();

    /// <summary>按 Id 找。找不到返回 null——方法文件可能来自装了别的驱动的机器。</summary>
    ProcessOperation? Find(string operationId);
}
