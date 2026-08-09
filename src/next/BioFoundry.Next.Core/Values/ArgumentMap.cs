namespace BioFoundry.Next.Core.Values;

/// <summary>
/// 步骤参数表的公共处理。配方步骤存的是模板，流程步骤存的是代入后的值，
/// 但两边都是"参数名 → 字符串"，比较和格式化的规矩必须一致。
/// </summary>
/// <remarks>
/// 参数表<b>整表替换</b>，不做逐项可变集合。原因是审计：
/// 「改了什么」必须带旧值，而逐项事件只能告诉你"某一项变了"，
/// 拿不到整表的前后对照。整表替换写起来啰嗦，
/// 所以 <c>SetArgument</c> 这类便利方法在调用方那边提供，底下仍然是整表替换。
/// </remarks>
public static class ArgumentMap
{
    public static readonly IReadOnlyDictionary<string, string> Empty
        = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>内容相同。顺序不算差异——参数表是集合，不是列表。</summary>
    public static bool SameContent(
        IReadOnlyDictionary<string, string> a, IReadOnlyDictionary<string, string> b)
    {
        if (ReferenceEquals(a, b))
        {
            return true;
        }

        if (a.Count != b.Count)
        {
            return false;
        }

        foreach (var pair in a)
        {
            if (!b.TryGetValue(pair.Key, out var other) || !string.Equals(pair.Value, other, StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 写进审计流水的一行。
    /// </summary>
    /// <remarks>
    /// 按参数名排序，保证同一份参数表每次格式化出来的字符串一样——
    /// 否则审计里会出现一堆"改了参数"但前后值只是顺序不同的假记录。
    /// </remarks>
    public static string Format(IReadOnlyDictionary<string, string> map)
        => map.Count == 0
            ? "（无）"
            : string.Join("; ", map.OrderBy(p => p.Key, StringComparer.Ordinal)
                .Select(p => $"{p.Key}={p.Value}"));

    /// <summary>复制成一份不会再变的表。</summary>
    public static IReadOnlyDictionary<string, string> Copy(IReadOnlyDictionary<string, string>? map)
        => map is null || map.Count == 0
            ? Empty
            : map.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);

    /// <summary>在一份表的基础上改一项。值为 null 或空表示删掉这一项。</summary>
    public static IReadOnlyDictionary<string, string> With(
        IReadOnlyDictionary<string, string> map, string key, string? value)
    {
        var next = map.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);

        if (string.IsNullOrEmpty(value))
        {
            next.Remove(key);
        }
        else
        {
            next[key] = value;
        }

        return next;
    }
}
