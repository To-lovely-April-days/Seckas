namespace BioFoundry.Next.Core.Drivers;

/// <summary>
/// 一台设备是靠哪一路驱动接进来的。
/// </summary>
/// <remarks>
/// <b>开放字符串，不是枚举。</b>理由同 <c>CapabilityIds</c>：
/// 明天客户拿来一台只有 OPC UA 的反应釜，或者厂商自己给了一个 REST 网关，
/// 我们不该为此发一个新版本去往枚举里加一个值。
///
/// 这三个常量只是内置目录用到的那几种，写下来是为了不打错字。
/// </remarks>
public static class DriverSources
{
    /// <summary>SiLA 2。实验室设备的标准接口，走 gRPC，自带发现和 TLS。</summary>
    public const string Sila = "sila";

    /// <summary>flowchem。流动化学社区那套 HTTP 驱动，走 mDNS 发现。</summary>
    public const string Flowchem = "flowchem";

    /// <summary>自研驱动。多半是 Modbus 直连那些没有标准接口的设备。</summary>
    public const string Native = "native";

    /// <summary>给人看的说法。不认识的来源就原样显示——那正是插件该有的样子。</summary>
    public static string DisplayName(string? source) => source switch
    {
        Sila => "SiLA 2",
        Flowchem => "flowchem",
        Native => "自研驱动",
        null or "" => "未知",
        _ => source
    };
}

/// <summary>
/// 设备持续报上来的一路数。
/// </summary>
/// <remarks>
/// <b>遥测和能力是两件事。</b>能力回答"能不能让它做这件事"，
/// 遥测回答"它现在什么样"。运行页画的曲线、判据里读的内温，
/// 都从这里来。
///
/// 中文名写在目录里，不做 id → 中文的对照表：驱动可以报我们没听说过的通道，
/// 而一张写死的表会让那些通道显示成一串英文，或者干脆不显示。
/// </remarks>
/// <param name="Id">驱动那边的通道名，形如 <c>internalTemp</c>。</param>
/// <param name="DisplayName">给人看的说法。</param>
/// <param name="Unit">单位。没有单位的（状态、布尔）留空。</param>
public sealed record TelemetryChannel(string Id, string DisplayName, string? Unit = null);
