namespace BioFoundry.Next.Core.Programs;

/// <summary>
/// 方法文件的摘要信息——只读磁盘元数据，不解析文件内容。
/// </summary>
/// <remarks>
/// Start 页要在几十毫秒内列出最近方法，不能为此把每个 .pro 都反序列化一遍。
/// 需要展示方法内部信息（几条流程、几台仪器）时，由 <see cref="IProgramLibrary"/>
/// 的实现按需补齐并缓存。
/// </remarks>
public sealed record ProgramSummary
{
    public required string Name { get; init; }

    /// <summary>完整路径。界面上以次要文字显示，过长时中间省略。</summary>
    public required string Path { get; init; }

    public DateTimeOffset ModifiedAt { get; init; }

    public long SizeInBytes { get; init; }

    /// <summary>用户置顶。存在 pinned.json 里，不写进方法文件本身。</summary>
    public bool IsPinned { get; init; }

    /// <summary>当前是否就是打开着的那个方法。</summary>
    public bool IsCurrent { get; init; }

    /// <summary>一句话备注。方法文件里读得到就用，读不到留空——不要编。</summary>
    public string? Note { get; init; }

    /// <summary>人类可读的大小，例如 "2.4 MB"。</summary>
    public string DisplaySize => SizeInBytes switch
    {
        <= 0 => "—",
        < 1024 => $"{SizeInBytes} B",
        < 1024 * 1024 => $"{SizeInBytes / 1024.0:0.#} KB",
        _ => $"{SizeInBytes / (1024.0 * 1024.0):0.#} MB"
    };
}
