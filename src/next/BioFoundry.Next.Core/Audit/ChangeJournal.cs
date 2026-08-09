using System.Collections.ObjectModel;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Time;

namespace BioFoundry.Next.Core.Audit;

/// <summary>审计流水里的一条。</summary>
/// <param name="Sequence">流水号。<b>连续且单调</b>——断号本身就是证据。</param>
/// <param name="At">发生时刻，来自 <see cref="IClock"/>。</param>
/// <param name="ActorId">谁。存 Id 不存名字，名字改了记录不断链。</param>
/// <param name="ActorName">当时的显示名，便于事后阅读而不用回查用户表。</param>
/// <param name="ActorRole">当时的角色。角色会调整，所以也要当场记下。</param>
/// <param name="Change">改了什么。</param>
/// <param name="Reason">理由。只有需要签名或越权的操作才要求填。</param>
public sealed record ChangeEntry(
    long Sequence,
    DateTimeOffset At,
    string ActorId,
    string ActorName,
    LabRole ActorRole,
    ModelChange Change,
    string? Reason);

/// <summary>变更流水。</summary>
public interface IChangeJournal
{
    IReadOnlyList<ChangeEntry> Entries { get; }

    /// <summary>记一条。谁和何时由实现补齐。</summary>
    void Record(ModelChange change, string? reason = null);

    /// <summary>
    /// 从文件恢复历史。只在读盘时调一次。
    /// </summary>
    /// <remarks>
    /// 恢复的记录**不重新署名、不重新打时间戳**——那是历史，不是现在发生的事。
    /// 流水号也沿用原值，并把后续新记录接在最大号之后，保证全程单调。
    /// </remarks>
    void Restore(IEnumerable<ChangeEntry> entries);

    event EventHandler? Appended;
}

/// <summary>
/// 会话内的变更流水。
/// </summary>
/// <remarks>
/// 目前只在内存里，随方法文件一起存盘。真正的合规审计还需要
/// <b>只追加的持久存储 + 防篡改</b>（链式哈希或外部日志服务），
/// 那是接入真实部署时的事——但记录的**结构**现在就要定对，
/// 否则将来补不出当时的旧值。
///
/// 未登录时仍然记录，署名为「未登录」。丢掉这些记录比记下一个
/// 不完整的署名更糟：审计要能回答"这段时间发生了什么"，
/// 而不只是"已知谁做了什么"。
/// </remarks>
public sealed class ChangeJournal : IChangeJournal
{
    private const string UnknownActorId = "(anonymous)";
    private const string UnknownActorName = "未登录";

    private readonly IClock _clock;
    private readonly IIdentityContext _identity;
    private readonly ObservableCollection<ChangeEntry> _entries = new();

    private long _sequence;

    public ChangeJournal(IClock clock, IIdentityContext identity)
    {
        _clock = clock;
        _identity = identity;
    }

    public IReadOnlyList<ChangeEntry> Entries => _entries;

    public void Restore(IEnumerable<ChangeEntry> entries)
    {
        _entries.Clear();

        foreach (var entry in entries.OrderBy(e => e.Sequence))
        {
            _entries.Add(entry);
            _sequence = Math.Max(_sequence, entry.Sequence);
        }

        Appended?.Invoke(this, EventArgs.Empty);
    }

    public void Record(ModelChange change, string? reason = null)
    {
        var user = _identity.Current;

        _entries.Add(new ChangeEntry(
            ++_sequence,
            _clock.Now,
            user?.Id ?? UnknownActorId,
            user?.DisplayName ?? UnknownActorName,
            user?.Role ?? LabRole.Operator,
            change,
            reason));

        Appended?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? Appended;
}
