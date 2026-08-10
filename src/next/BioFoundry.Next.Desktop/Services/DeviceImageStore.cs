using Avalonia.Media.Imaging;
using BioFoundry.Next.Core;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.Services;

/// <summary>一台设备的两份图在不在、多大。</summary>
/// <param name="Id">驱动 id，也是文件名。</param>
/// <param name="Thumbnail">缩略图的尺寸。缺失为 null。</param>
/// <param name="Large">大图的尺寸。缺失为 null。</param>
public sealed record DeviceImageAudit(string Id, string? Thumbnail, string? Large);

/// <summary>
/// 设备照片。
/// </summary>
/// <remarks>
/// <b>文件名就是驱动 id</b>，放在 <see cref="Folder"/> 下：
/// <c>pump-1.png</c> 是列表和台面上的缩略图，<c>pump-1@2x.png</c> 是属性面板那张大图。
/// 照原型的约定，不另发明一套——你的图直接拷进来就能用。
///
/// <b>缺图不能让界面裂。</b>找不到就回落到内置的矢量图标（<c>Shape.{ShapeKey}</c>），
/// 那是十九台设备共用的十三个形状，认得出大类但认不出具体型号。
/// 所以缺图是"没那么好看"，不是"坏了"——一台刚接进来的新设备，
/// 在美工出图之前也得能摆上台面。
///
/// 读出来的位图缓存住：台面上十九台设备、库里十五条，
/// 每次重绘都去读盘的话，拖动会卡。位图是不可变的，共享没有风险。
/// </remarks>
public sealed class DeviceImageStore
{
    private readonly Dictionary<string, Bitmap?> _cache = new(StringComparer.Ordinal);

    /// <summary>
    /// 图片目录。<b>第一次用就建出来</b>，用户才知道该往哪儿放。
    /// </summary>
    /// <remarks>
    /// 建一个空目录看着没用，但"目录不存在"和"目录空着"对用户是两件事：
    /// 前者他会怀疑自己找错地方，后者他知道是自己还没放。
    /// </remarks>
    public string Folder { get; } =
        AppPaths.EnsureDirectory(Path.Combine(AppPaths.AppData, "assets", "devices"));

    /// <summary>列表和台面上用的小图。</summary>
    public Bitmap? Thumbnail(string? id) => Load(id, string.Empty);

    /// <summary>属性面板上那张大图。</summary>
    public Bitmap? Large(string? id) => Load(id, "@2x");

    /// <summary>
    /// 每台设备的两份图到底在不在。
    /// </summary>
    /// <remarks>
    /// 对着一堆回落成矢量图标的设备，用户没法知道是"我的文件名写错了"
    /// 还是"这台本来就没图"。逐台报出来，连尺寸一起——
    /// 尺寸不对（比如把 @2x 放成了 64×64）光看界面也看不出来。
    /// </remarks>
    public IReadOnlyList<DeviceImageAudit> Audit(IEnumerable<string> ids)
        => ids.Select(id => new DeviceImageAudit(id, Measure(id, string.Empty), Measure(id, "@2x")))
            .ToList();

    private string? Measure(string id, string suffix)
        => Load(id, suffix) is { } bitmap
            ? $"{bitmap.PixelSize.Width}×{bitmap.PixelSize.Height}"
            : null;

    private Bitmap? Load(string? id, string suffix)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        var key = id + suffix;

        // 缓存里存 null 也算数：找不到的那些不该每次重绘都再去试一次盘。
        if (_cache.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var path = Path.Combine(Folder, key + ".png");
        Bitmap? bitmap = null;

        try
        {
            if (File.Exists(path))
            {
                bitmap = new Bitmap(path);
            }
        }
        catch (Exception ex)
        {
            // 图坏了不是致命的——回落到矢量图标照样能用。
            // 但要记一条：否则用户会以为文件名写错了，反复改名试。
            AppLog.Warn($"设备图片读不出来，已回落到矢量图标：{path}", ex);
        }

        _cache[key] = bitmap;
        return bitmap;
    }
}
