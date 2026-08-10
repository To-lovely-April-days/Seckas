using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Workcell;

namespace BioFoundry.Next.Core.Capabilities;

/// <summary>
/// 台面上现有设备各自能做什么。
/// </summary>
/// <remarks>
/// 每次用完就扔的快照，不订阅任何事件。台面一变就重建一个——
/// 让它跟着台面增量更新，等于再造一份需要同步的状态，
/// 而这类"影子状态"不同步的时候不会报错，只会给出过时的答案。
///
/// 建一次的代价是遍历台面上的几十台设备，可以忽略。
/// </remarks>
public sealed class DeckCapabilityIndex
{
    /// <remarks>
    /// 用记录类而不是值元组：值元组的 <c>FirstOrDefault</c> 找不到时返回
    /// 一个所有字段都是 null 的"空元组"，而字段的类型标注仍然是非空的——
    /// 编译器不会拦，运行时直接 NRE。记录类找不到时返回 null，可空性是真的。
    /// </remarks>
    private sealed record Placed(Guid Id, string Name, InstrumentDefinition Definition);

    private readonly List<Placed> _placed = new();

    /// <param name="deck">当前台面。</param>
    /// <param name="definitions">仪器目录。目录里找不到型号的实例会被跳过。</param>
    public DeckCapabilityIndex(Deck deck, IReadOnlyList<InstrumentDefinition> definitions)
    {
        var byId = definitions.ToDictionary(d => d.Id, StringComparer.Ordinal);

        foreach (var instrument in deck.Instruments)
        {
            if (byId.TryGetValue(instrument.DefinitionId, out var definition))
            {
                _placed.Add(new Placed(instrument.Id, instrument.InstanceName, definition));
            }
            else
            {
                // 台面上有它，目录里没有它的型号。台面页已经报过一次，
                // 这里只记下缺了什么，不重复刷屏。
                Unknown.Add(instrument.DefinitionId);
            }
        }
    }

    /// <summary>台面上引用了、但目录里没有的型号 Id。</summary>
    public List<string> Unknown { get; } = new();

    /// <summary>台面上一共认得几台设备。</summary>
    public int Count => _placed.Count;

    /// <summary>这台设备声明的全部能力。不在台面上或型号未知时返回空。</summary>
    public IReadOnlyList<CapabilityGrant> CapabilitiesOf(Guid instrumentId)
        => Find(instrumentId)?.Definition.Capabilities ?? Array.Empty<CapabilityGrant>();

    /// <summary>这台设备的型号定义。不在台面上时返回 null。</summary>
    public InstrumentDefinition? DefinitionOf(Guid instrumentId) => Find(instrumentId)?.Definition;

    /// <summary>这台设备的实例名。</summary>
    public string? NameOf(Guid instrumentId) => Find(instrumentId)?.Name;

    /// <summary>台面上有这台设备。</summary>
    public bool Contains(Guid instrumentId) => Find(instrumentId) is not null;

    private Placed? Find(Guid instrumentId) => _placed.FirstOrDefault(p => p.Id == instrumentId);

    /// <summary>台面上全部设备。批次页选目标位时要遍历它们的位组。</summary>
    public IEnumerable<(Guid Id, string Name, InstrumentDefinition Definition)> Instruments
        => _placed.Select(p => (p.Id, p.Name, p.Definition));

    /// <summary>这台设备上的某一组位。找不到返回 null。</summary>
    public ZoneGroup? FindZoneGroup(Guid instrumentId, string groupId)
        => Find(instrumentId)?.Definition.FindZoneGroup(groupId);

    /// <summary>
    /// 「这台设备的这一组的这个位号」存在。
    /// </summary>
    /// <remarks>
    /// 三段缺一不可。少任何一段的检查都会放过"指到别的设备上去了"这种错，
    /// 而这种错在运行前看不出来——两台反应块上都有 01 号位。
    /// </remarks>
    public bool HasZone(Guid instrumentId, string groupId, string address)
        => FindZoneGroup(instrumentId, groupId)?.Contains(address) == true;

    /// <summary>台面上所有可寻址位，按设备与组展开。批次页的目标位选择器用它。</summary>
    public IEnumerable<(Guid InstrumentId, string InstrumentName, ZoneGroup Group, Zone Zone)> AllZones()
    {
        foreach (var placed in _placed)
        {
            foreach (var group in placed.Definition.ZoneGroups)
            {
                foreach (var zone in group.Zones)
                {
                    yield return (placed.Id, placed.Name, group, zone);
                }
            }
        }
    }

    /// <summary>
    /// 台面上每一台设备对这一步的评估结果，<b>包括做不了的</b>。
    /// </summary>
    /// <remarks>
    /// 做不了的也要返回：界面上要能显示"这三台都不行，各自因为什么"。
    /// 只返回能做的，用户看到空列表，除了打电话给我们别无办法。
    /// </remarks>
    public IReadOnlyList<InstrumentCandidate> Evaluate(
        ProcessOperation operation, IReadOnlyDictionary<string, string> arguments)
        => _placed
            .Select(p => new InstrumentCandidate(
                p.Id, p.Name, p.Definition,
                CapabilityMatcher.Evaluate(operation, arguments, p.Definition)))
            .ToList();

    /// <summary>台面上有没有任何一台设备声明了这个能力。</summary>
    /// <remarks>
    /// 只问有没有，不问限值。判据里的量只需要"有人报得出"，
    /// 而限值是针对某一步的具体取值的——两件事不能混。
    /// </remarks>
    public bool Supports(string capabilityId)
        => _placed.Any(p => p.Definition.Capabilities.Any(
            c => string.Equals(c.CapabilityId, capabilityId, StringComparison.Ordinal)));

    /// <summary>能承担这一步的设备。</summary>
    public IReadOnlyList<InstrumentCandidate> Usable(
        ProcessOperation operation, IReadOnlyDictionary<string, string> arguments)
        => Evaluate(operation, arguments).Where(c => c.IsUsable).ToList();

    /// <summary>
    /// 这台设备能承担哪些动词。
    /// </summary>
    /// <remarks>
    /// 流程页左侧按设备列动词用的就是它。<b>过滤依据是能力，不是类别</b>——
    /// 按类别列的话，一台声明了 <c>thermal.control</c> 的反应块
    /// 会因为类别是 Reactor 而列不出"保温"，而它明明做得到。
    ///
    /// 这一层不带参数值，所以只比能力标识，不比限值：
    /// 拖进来的时候还没填温度，此时用限值去筛会把设备筛没。
    /// 限值在填完参数之后由 <see cref="Evaluate"/> 判。
    /// </remarks>
    public IReadOnlyList<ProcessOperation> OperationsFor(
        Guid instrumentId, IReadOnlyList<ProcessOperation> operations)
    {
        var granted = CapabilitiesOf(instrumentId)
            .Select(c => c.CapabilityId)
            .ToHashSet(StringComparer.Ordinal);

        return operations
            .Where(o => o.RequiredCapability is { } required && granted.Contains(required))
            .ToList();
    }
}
