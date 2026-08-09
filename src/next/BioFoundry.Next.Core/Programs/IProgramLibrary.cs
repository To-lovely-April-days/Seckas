namespace BioFoundry.Next.Core.Programs;

/// <summary>方法库。Start 页的"最近方法"从这里来。</summary>
public interface IProgramLibrary
{
    /// <summary>列出最近使用的方法，置顶的排在前面，其余按修改时间倒序。</summary>
    /// <param name="limit">最多返回多少条。</param>
    Task<IReadOnlyList<ProgramSummary>> GetRecentAsync(int limit = 12, CancellationToken ct = default);

    /// <summary>切换置顶状态并持久化。</summary>
    Task SetPinnedAsync(string programPath, bool pinned, CancellationToken ct = default);
}
