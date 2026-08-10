using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Recipes;

namespace BioFoundry.Next.Core.Batches;

/// <summary>批次里一个在台面上已经找不到的目标位。</summary>
/// <param name="TargetId">对应 <see cref="BatchTarget.Id"/>。</param>
/// <param name="Label">批次文件里存着的说法，形如「反应块 A 05」。</param>
/// <param name="Reason">为什么找不到。</param>
public sealed record OrphanTarget(Guid TargetId, string Label, string Reason);

/// <summary>批次里一项对不上当前配方的取值。</summary>
/// <param name="Key">变量名。这是批次文件里存着的那个键。</param>
/// <param name="DisplayName">给人看的名字。变量还在（只是不再开放）时用它的显示名，否则只能是键本身。</param>
/// <param name="Reason">为什么对不上。</param>
/// <param name="InShared">全批统一值里有这一项。</param>
/// <param name="RowCount">有几行单独填了这一项。</param>
public sealed record OrphanValue(
    string Key, string DisplayName, string Reason, bool InShared, int RowCount)
{
    /// <summary>「溶剂：3 行 + 全批统一值」。</summary>
    public string Describe()
    {
        var where = (InShared, RowCount) switch
        {
            (true, 0) => "全批统一值",
            (true, _) => $"全批统一值 + {RowCount} 行",
            (_, _) => $"{RowCount} 行"
        };

        return $"{DisplayName}（{where}）：{Reason}";
    }
}

/// <summary>
/// 配方改了之后，批次里留下了哪些够不着的取值。
/// </summary>
/// <remarks>
/// <b>这是两层模型必然会有的一个缝。</b>方法工程师在配方里删掉一个变量、
/// 改了名、或者取消它的「批次可改」，而批次文件里那一项的值还在。
///
/// 批次页的矩阵是<b>按配方当前开放的变量</b>生成列的，所以这些值
/// 立刻从界面上消失——用户看不见它们，也就删不掉它们。
/// 而 <c>BatchExpander</c> 展开时会把它们报成错误，处置办法写的是
/// "删掉这一项"。<b>一条让人去做界面上做不到的事的提示，比不提示更糟</b>：
/// 用户会反复点校核，反复看到同一条，然后打电话过来。
///
/// 所以这一层单独把它们找出来，界面上摆一条带「清掉」的提示。
///
/// <b>不自动清。</b>「换用甲苯」这个值被藏起来了是麻烦事，但悄悄删掉是
/// 数据丢失——而且多半发生在配方刚升版、人还没来得及看的时候。
/// 摆出来让人看一眼再决定。
///
/// 改名认不出来：删一个加一个，和改名在文件里长得一模一样。
/// 所以只报"对不上"，由人去对照新版本的变量表。
/// </remarks>
public static class BatchDrift
{
    public static IReadOnlyList<OrphanValue> Find(Batch batch, Recipe recipe)
    {
        var rows = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var row in batch.RowOverrides.Values)
        {
            foreach (var key in row.Keys)
            {
                rows[key] = rows.TryGetValue(key, out var n) ? n + 1 : 1;
            }
        }

        var orphans = new List<OrphanValue>();

        foreach (var key in batch.Overrides.Keys.Concat(rows.Keys)
                     .Distinct(StringComparer.Ordinal)
                     .OrderBy(k => k, StringComparer.Ordinal))
        {
            var variable = recipe.FindVariable(key);

            if (variable is not null && variable.IsBatchEditable)
            {
                continue;
            }

            orphans.Add(new OrphanValue(
                key,
                variable?.DisplayName ?? key,
                variable is null
                    ? $"配方 {recipe.Name} v{recipe.Version} 里已经没有这个变量"
                    : "配方不再把它开放给批次",
                batch.Overrides.ContainsKey(key),
                rows.TryGetValue(key, out var count) ? count : 0));
        }

        return orphans;
    }

    /// <summary>
    /// 批次选中的目标位里，哪些在台面上已经找不到了。
    /// </summary>
    /// <remarks>
    /// <b>和上面那半是同一个毛病，只是这一头连着台面。</b>
    /// 有人把八位反应块换成四位的、或者干脆把一台设备从台面上删了，
    /// 批次文件里那几个目标位还写着。
    ///
    /// 批次页左栏那棵位子树是<b>按台面现有设备</b>生成的，所以这些位子
    /// 在树上根本不出现——勾都勾不到，自然也取消不了。而矩阵那一栏是照
    /// <c>batch.Targets</c> 列的，所以那几行照常显示。
    /// <b>看得见的删不掉，删得掉的看不见。</b>
    ///
    /// <c>ReadinessValidator</c> 会在展开之后把它报成错误（"指定的设备
    /// 已经不在台面上了"），但那时人已经写完整份方法了；而且它给的办法是
    /// "回批次页重新选目标位"——回来之后会发现无从下手。
    /// </remarks>
    public static IReadOnlyList<OrphanTarget> FindTargets(Batch batch, DeckCapabilityIndex index)
    {
        var orphans = new List<OrphanTarget>();

        Scan(batch.Targets, string.Empty);

        // 取消勾选的那些也要查，而且更要紧：它们在界面上本来就不出现，
        // 只有"重新勾上"这一条路能把它们的取值调回来。台面上那个位子没了之后，
        // 那条路也断了——那份取值就成了谁也够不着的死数据。
        Scan(batch.RetiredTargets, "（已取消勾选）");

        return orphans;

        void Scan(IEnumerable<BatchTarget> targets, string suffix)
        {
            foreach (var target in targets)
            {
                // 没绑设备的目标位这里判不了。它本来就该被展开那一关拦住，
                // 在这儿再报一遍只会变成两条说法不同的提示。
                if (target.InstrumentId is not { } instrumentId)
                {
                    continue;
                }

                var label = target.Describe() + suffix;

                if (index.DefinitionOf(instrumentId) is null)
                {
                    orphans.Add(new OrphanTarget(target.Id, label, "这台设备已经不在台面上了"));
                    continue;
                }

                if (index.FindZoneGroup(instrumentId, target.GroupId) is not { } group)
                {
                    orphans.Add(new OrphanTarget(
                        target.Id, label, $"这台设备上已经没有位组 {target.GroupId}"));
                    continue;
                }

                if (!group.Contains(target.Address))
                {
                    orphans.Add(new OrphanTarget(
                        target.Id, label,
                        $"这台设备的{group.DisplayName}上已经没有 {target.Address} 号位"));
                }
            }
        }
    }

    /// <summary>
    /// 把这些目标位从批次里删掉，连同它们各自那一行的取值。
    /// </summary>
    /// <remarks>
    /// 行上的取值要一起删：留着的话它们就成了没有主人的记录——
    /// <c>RowOverrides</c> 按 <see cref="BatchTarget.Id"/> 存，
    /// 目标位没了就再也没有任何界面能到达那一行。
    /// </remarks>
    public static void ClearTargets(Batch batch, IEnumerable<OrphanTarget> orphans)
    {
        foreach (var orphan in orphans)
        {
            // 取消勾选的那张单子上的也一并扔掉。<c>DropRetired</c> 连取值一起清，
            // 而"在用的"这一条要先摘掉再清——摘的时候 Retire 不参与，
            // 因为这台位子已经不存在了，留一条取消记录只会让它下次又被报一遍。
            batch.DropRetired(orphan.TargetId);

            if (batch.Targets.FirstOrDefault(t => t.Id == orphan.TargetId) is { } target)
            {
                batch.Targets.Remove(target);
                batch.ClearRowOverrides(orphan.TargetId);
            }
        }
    }

    /// <summary>把这些值从批次里删干净：全批统一值和每一行的都删。</summary>
    /// <remarks>
    /// 逐个 key 删而不是整表重建：删除本身要进变更流水，
    /// 而"删掉了溶剂这一项"比"覆盖表整体替换"读得懂得多。
    /// </remarks>
    public static void Clear(Batch batch, IEnumerable<OrphanValue> orphans)
    {
        foreach (var orphan in orphans)
        {
            batch.SetOverride(orphan.Key, null);

            foreach (var targetId in batch.RowOverrides.Keys.ToList())
            {
                batch.SetRowOverride(targetId, orphan.Key, null);
            }
        }
    }
}
