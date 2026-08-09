using System.Globalization;

namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 设备上的一个可寻址位。
/// </summary>
/// <remarks>
/// 反应块上的 1~8 号位、料架上的 A1~D6 瓶位、料仓里的一层。
///
/// <b>位号是设备内部的坐标，不是全局标识。</b>全局标识是「设备 GUID + 组 Id + 位号」
/// 三者合起来——两台反应块上都有 1 号位，只说 1 号位是不够的。
/// </remarks>
/// <param name="Address">
/// 位号。<b>在同一个 <see cref="ZoneGroup"/> 内唯一，写进方法文件，不要改。</b>
/// 改了之后所有指向它的批次目标位和示教点都会断链。
/// </param>
/// <param name="Row">行号，从 1 开始。界面按它排版。</param>
/// <param name="Column">列号，从 1 开始。</param>
/// <param name="DisplayName">给人看的名字。留空时就用位号。</param>
/// <param name="Note">这个位子的特殊之处，例如"只有这两个位带温度探头"。</param>
public sealed record Zone(
    string Address,
    int Row = 1,
    int Column = 1,
    string? DisplayName = null,
    string? Note = null)
{
    public string Label => string.IsNullOrWhiteSpace(DisplayName) ? Address : DisplayName;
}

/// <summary>
/// 一组同类的可寻址位。
/// </summary>
/// <remarks>
/// 一台设备可以有<b>不止一组</b>：过滤单元有"上样位"也有"收集位"，
/// 两组的数量、编号方式、用途都不一样。做成列表而不是单组，
/// 是因为第一次遇到双组设备时，单组的设计要连着持久化格式一起改。
/// </remarks>
/// <param name="Id">组标识，形如 <c>positions</c> <c>vials</c>。写进方法文件，不要改。</param>
/// <param name="DisplayName">界面上的说法，例如「反应位」「瓶位」。</param>
/// <param name="Zones">这一组里的全部位子，按界面排版顺序。</param>
/// <param name="Rows">排版行数。</param>
/// <param name="Columns">排版列数。</param>
public sealed record ZoneGroup(
    string Id,
    string DisplayName,
    IReadOnlyList<Zone> Zones,
    int Rows = 1,
    int Columns = 0,
    string? Note = null)
{
    public int Count => Zones.Count;

    public Zone? Find(string address)
        => Zones.FirstOrDefault(z => string.Equals(z.Address, address, StringComparison.Ordinal));

    public bool Contains(string address) => Find(address) is not null;

    /// <summary>
    /// 一排位子，编号 <c>01</c> <c>02</c>…
    /// </summary>
    /// <remarks>
    /// 八位平行反应块、料仓的层，都是这种。补零到两位，
    /// 这样 <c>02</c> 和 <c>10</c> 按字符串排序也是对的——
    /// 界面上"10 排在 2 前面"这种事看着不起眼，找位子的时候很烦人。
    /// </remarks>
    public static ZoneGroup Linear(
        string id, string displayName, int count, string? prefix = null, string? note = null)
    {
        Require(count is > 0 and <= 999, $"位数要在 1~999 之间，给的是 {count}");

        var zones = new List<Zone>(count);
        for (var i = 1; i <= count; i++)
        {
            zones.Add(new Zone(
                (prefix ?? string.Empty) + i.ToString("00", CultureInfo.InvariantCulture),
                Row: 1,
                Column: i));
        }

        return new ZoneGroup(id, displayName, zones, Rows: 1, Columns: count, Note: note);
    }

    /// <summary>
    /// 网格状的位子，编号 <c>A01</c> <c>A02</c>… <c>D06</c>。
    /// </summary>
    /// <remarks>
    /// 试剂架、样品盘是这种。行用字母、列用两位数字，是实验室通行的写法，
    /// 换成自创的编号只会让人对着软件和对着实物两套说法。
    /// </remarks>
    public static ZoneGroup Grid(
        string id, string displayName, int rows, int columns, string? note = null)
    {
        Require(rows is > 0 and <= 26, $"行数要在 1~26 之间（用 A~Z 编号），给的是 {rows}");
        Require(columns is > 0 and <= 99, $"列数要在 1~99 之间，给的是 {columns}");

        var zones = new List<Zone>(rows * columns);
        for (var r = 1; r <= rows; r++)
        {
            for (var c = 1; c <= columns; c++)
            {
                zones.Add(new Zone(
                    $"{(char)('A' + r - 1)}{c.ToString("00", CultureInfo.InvariantCulture)}",
                    Row: r,
                    Column: c));
            }
        }

        return new ZoneGroup(id, displayName, zones, rows, columns, note);
    }

    /// <summary>
    /// 目录写错了就当场炸。
    /// </summary>
    /// <remarks>
    /// 这两个工厂只在编写设备目录时调用，参数是写死在代码里的常量。
    /// 越界只可能是我们自己写错，而且必须立刻发现——
    /// 悄悄截断成 26 行，会让一份 30 行的料架少掉 4 行位子，
    /// 而那 4 行的样品会在运行时"找不到位置"。
    /// 用户数据走的是 JSON 反序列化，不经过这里，所以炸不到用户。
    /// </remarks>
    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new ArgumentOutOfRangeException(nameof(condition), message);
        }
    }
}
