namespace BioFoundry.Next.Core.Values;

/// <summary>
/// 一个值是什么类型。
/// </summary>
/// <remarks>
/// 配方变量和操作参数共用这一套类型。放在中立的命名空间里，
/// 是为了不让"操作目录"和"配方"互相依赖——两边都只依赖这里。
///
/// <b>类型不是为了序列化，是为了引导。</b>目标用户是客户的工程师，
/// 不是天天用这个软件的人。知道一个参数是"温度（数值，°C，−20~150）"
/// 还是"溶剂（从这 4 个里选）"，界面才能给出对的输入控件和对的校验，
/// 客户才敢自己改。类型信息缺失的地方，最后一定退化成一个自由文本框，
/// 而自由文本框等于把校验责任推给用户。
/// </remarks>
public enum ValueKind
{
    /// <summary>数值。带单位、上下限。温度、转速、体积、当量。</summary>
    Number,

    /// <summary>时长。滴加时间、保温时间、停留时间。</summary>
    Duration,

    /// <summary>自由文本。批号、备注这类不参与计算的东西。</summary>
    Text,

    /// <summary>从固定候选里选一个。溶剂、气氛、洗涤方式。</summary>
    Choice,

    /// <summary>是 / 否。</summary>
    Boolean,

    /// <summary>
    /// 物料。试剂、溶剂、催化剂。
    /// </summary>
    /// <remarks>
    /// 目前只当作文本校验（非空）。<b>不要假装有物料库。</b>
    /// 真正的物料库（CAS 号、浓度、危险性、库存位置、有效期）要等
    /// 驱动层和库存服务接进来。在那之前给一个假下拉，用户会以为
    /// 选了就有校验，而实际上什么都没校验。
    /// 标成这个类型的意义是：将来物料库接进来时，能一次性把所有
    /// 物料变量升级成真下拉，而不用去猜哪些文本框其实是物料。
    /// </remarks>
    Material,

    /// <summary>
    /// 可寻址位。反应块上的 01 号位、料架上的 A03 瓶位。
    /// </summary>
    /// <remarks>
    /// 值是 <c>Zone.Address</c>。
    ///
    /// <b>这一层校验不了它，因为配方不知道台面。</b>一份配方要能拷到另一个
    /// 工作站去跑，它不该知道任何一台具体设备的存在，自然也不知道那台设备上
    /// 有哪些位子。位号真伪由 <c>ReadinessValidator</c> 在展开成流程之后、
    /// 对着具体台面查——那才是唯一知道答案的地方。
    /// </remarks>
    Zone,

    /// <summary>
    /// 判据。「内温 ≤ 25 且 压力 ≤ 1.2」这种。
    /// </summary>
    /// <remarks>
    /// 存的文字形式就是给人读的那句话，结构由
    /// <c>Conditions.ConditionText</c> 来回翻译。
    ///
    /// <b>单列一个类型，是为了把自由文本框换掉。</b>条件当文本存的时候，
    /// 软件查不了单位、查不了台面上有没有设备能报这个量、参数列里也只能
    /// 原样把那句话印出来——而这三件事正是让客户的工程师敢自己改条件的前提。
    /// </remarks>
    Condition
}

public static class ValueKindExtensions
{
    /// <summary>参与数值比较，因此可以有上下限。</summary>
    public static bool IsNumeric(this ValueKind kind)
        => kind is ValueKind.Number or ValueKind.Duration;

    /// <summary>取值来自一个固定集合，因此可以有候选列表。</summary>
    public static bool HasChoices(this ValueKind kind)
        => kind is ValueKind.Choice;

    /// <summary>
    /// 在<b>配方这一层</b>只能做非空校验。
    /// </summary>
    /// <remarks>
    /// 界面据此显示"这一层不校验"的说明。<b>把"这里不查"明说出来</b>，
    /// 比让用户以为有校验然后在真机上发现没有要好。
    ///
    /// 两者的原因不同，不要混为一谈：
    /// <see cref="ValueKind.Zone"/> 是<b>查不了</b>——配方不知道台面，
    /// 真伪由 <c>ReadinessValidator</c> 对着具体台面查，那一关是有的；
    /// <see cref="ValueKind.Material"/> 是<b>还没做</b>——物料库还没接进来，
    /// 目前整条链路上都没有人查它。
    /// </remarks>
    public static bool IsUncheckedPlaceholder(this ValueKind kind)
        => kind is ValueKind.Material or ValueKind.Zone;

    public static string ToDisplayName(this ValueKind kind) => kind switch
    {
        ValueKind.Number => "数值",
        ValueKind.Duration => "时长",
        ValueKind.Text => "文本",
        ValueKind.Choice => "选项",
        ValueKind.Boolean => "是否",
        ValueKind.Material => "物料",
        ValueKind.Zone => "位号",
        ValueKind.Condition => "判据",
        _ => kind.ToString()
    };
}
