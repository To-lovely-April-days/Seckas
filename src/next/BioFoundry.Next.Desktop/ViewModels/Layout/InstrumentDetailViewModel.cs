using BioFoundry.Next.Core.Capabilities;
using BioFoundry.Next.Core.Drivers;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>属性面板上只读的一行「名字 + 值」。规格和遥测共用。</summary>
/// <remarks>
/// 规格和遥测都是驱动报上来的开放键值对，没有固定字段，
/// 所以界面这边也只能是一串行——为它们各造一个带具名属性的类型，
/// 等于把驱动能报什么这件事写死在界面里。
/// </remarks>
/// <param name="Label">名字。</param>
/// <param name="Value">值。</param>
public sealed record DetailRowViewModel(string Label, string Value);

/// <summary>
/// 连接参数里的一格。
/// </summary>
/// <remarks>
/// <b>两层：型号给模板，实例填地址。</b>和配方 / 批次那两层是同一个道理——
/// 同一款泵摆两台，型号一样而串口不同。
///
/// 模板里<b>值为空</b>的键（IP、串口号、端点）是"必须按这一台填"的；
/// <b>有值</b>的键（波特率 9600、TLS 已启用）是型号级的常规写法，
/// 留空就按模板走。所以留空的框显示模板值做水印，而不是把模板值
/// 直接写进实例——写进去的话，驱动升级换了默认值，老方法会把旧默认值
/// 当成"用户特意选的"带回来。
/// </remarks>
public sealed class ConnectionFieldViewModel : ObservableObject
{
    private readonly PlacedInstrument _instrument;

    public ConnectionFieldViewModel(PlacedInstrument instrument, string key, string template)
    {
        _instrument = instrument;
        Key = key;
        Template = template;
    }

    public string Key { get; }

    /// <summary>模板给的值。空表示这一项没有通用答案，必须按这一台填。</summary>
    public string Template { get; }

    /// <summary>这一项必须按台填。台面检查查的就是它。</summary>
    public bool IsRequired => string.IsNullOrWhiteSpace(Template);

    /// <summary>空框里的提示字。必填项写「按这一台填」，否则显示模板值。</summary>
    public string Watermark => IsRequired ? "按这一台填" : Template;

    public string Value
    {
        get => _instrument.Connection.TryGetValue(Key, out var value) ? value : string.Empty;
        set
        {
            // 空串会被 ArgumentMap.With 当成"删掉这一项"，正好是我们要的语义：
            // 清空输入框 = 退回按模板走，而不是把一个空字符串存进方法文件。
            _instrument.SetConnection(Key, value);
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(IsFilled));
        }
    }

    /// <summary>这一格填了东西。必填而没填的要在界面上标出来。</summary>
    public bool IsFilled => !string.IsNullOrWhiteSpace(Value);

    /// <summary>必填却还空着。</summary>
    public bool IsMissing => IsRequired && !IsFilled;
}

/// <summary>属性面板上的一项能力。</summary>
/// <remarks>
/// <b>限值和规格分两栏显示，因为它们是两种东西。</b>
/// 限值（−40 ~ 200 °C）机器能拿来比大小，规格（检测器 DAD）只有人读得懂。
/// 排在一起显示不会出错，但把它们混成一句话就会——那句话下一步就会有人去解析。
/// </remarks>
public sealed class CapabilityRowViewModel
{
    public CapabilityRowViewModel(InstrumentDefinition definition, CapabilityGrant grant)
    {
        Id = grant.CapabilityId;
        DisplayName = CapabilityIds.DisplayName(grant.CapabilityId);

        Limits = grant.Bounds
            .Select(bound => $"{bound.ParameterKey} {bound.DescribeRange()}"
                             + (bound.Resolution is { } step ? $"（分度 {step:0.###}）" : string.Empty))
            .ToList();

        Specifications = grant.Specification
            .Select(pair => $"{pair.Key} {pair.Value}")
            .ToList();

        var concurrency = definition.ConcurrencyOf(grant);
        ConcurrencyText = concurrency > 1 ? $"并发 {concurrency}" : string.Empty;

        Note = grant.Note ?? string.Empty;
    }

    /// <summary>能力标识。接驱动的人要拿它去和 SiLA 的 Feature、flowchem 的端点对照。</summary>
    public string Id { get; }

    public string DisplayName { get; }

    /// <summary>中文名和标识不一样时才把标识也显示出来，免得写成「thermal.hold · thermal.hold」。</summary>
    public bool ShowId => !string.Equals(DisplayName, Id, StringComparison.Ordinal);

    public IReadOnlyList<string> Limits { get; }

    public bool HasLimits => Limits.Count > 0;

    /// <summary>
    /// 一项限值都没声明。
    /// </summary>
    /// <remarks>
    /// 「不设限」是个很强的声明，多数时候的真相是"还没写"。两者对用户是两回事：
    /// 前者意味着随便填什么温度都能派给它，后者意味着这台设备的匹配根本没在检查。
    /// 界面把这一格标出来，就是让人有机会发现第二种。
    /// </remarks>
    public bool NoLimits => Limits.Count == 0;

    public IReadOnlyList<string> Specifications { get; }

    public bool HasSpecifications => Specifications.Count > 0;

    public string ConcurrencyText { get; }

    public bool HasConcurrency => ConcurrencyText.Length > 0;

    public string Note { get; }

    public bool HasNote => Note.Length > 0;
}

/// <summary>把一台设备的型号定义摊成属性面板上的几串行。</summary>
/// <remarks>
/// 放在一处而不是散在 <c>PlacedInstrumentViewModel</c> 的各个属性里：
/// 这些都是"读型号定义、拼成给人看的行"，一个地方看得全。
/// </remarks>
public static class InstrumentDetails
{
    /// <summary>驱动那一行。器皿说清楚它本来就没有驱动。</summary>
    /// <remarks>
    /// 「没有驱动」和「驱动没接上」必须分得开：前者是事实，后者是故障。
    /// 一件反应块显示"驱动未知"会让人去查一个根本不存在的问题。
    /// </remarks>
    public static string DescribeDriver(InstrumentDefinition definition)
    {
        if (definition.IsWare)
        {
            return "器皿，不带驱动";
        }

        var source = DriverSources.DisplayName(definition.DriverSource);

        return string.IsNullOrWhiteSpace(definition.DriverVersion)
            ? source
            : $"{source} · {definition.DriverVersion}";
    }

    /// <summary>连接参数的那几格：模板里的键在前，实例上多出来的键补在后面。</summary>
    /// <remarks>
    /// 实例上多出来的键不能丢。驱动升级之后模板里可能少了某一项，
    /// 而老方法里还存着它——直接不显示的话，那个值仍然在文件里生效，
    /// 界面上却看不到，这是最难查的一类问题。
    /// </remarks>
    public static IReadOnlyList<ConnectionFieldViewModel> Connections(
        PlacedInstrument instrument, InstrumentDefinition definition)
    {
        var fields = definition.ConnectionTemplate
            .Select(pair => new ConnectionFieldViewModel(instrument, pair.Key, pair.Value))
            .ToList();

        var known = definition.ConnectionTemplate.Keys.ToHashSet(StringComparer.Ordinal);

        fields.AddRange(instrument.Connection.Keys
            .Where(key => !known.Contains(key))
            .OrderBy(key => key, StringComparer.Ordinal)
            .Select(key => new ConnectionFieldViewModel(instrument, key, string.Empty)));

        return fields;
    }

    public static IReadOnlyList<CapabilityRowViewModel> Capabilities(InstrumentDefinition definition)
        => definition.Capabilities
            .Select(grant => new CapabilityRowViewModel(definition, grant))
            .ToList();

    public static IReadOnlyList<DetailRowViewModel> Specifications(InstrumentDefinition definition)
        => definition.Specification
            .Select(pair => new DetailRowViewModel(pair.Key, pair.Value))
            .ToList();

    /// <summary>遥测通道。单位拼在值里——没有单位的（状态、布尔）就只显示通道名。</summary>
    public static IReadOnlyList<DetailRowViewModel> Telemetry(InstrumentDefinition definition)
        => definition.Telemetry
            .Select(channel => new DetailRowViewModel(
                channel.DisplayName,
                string.IsNullOrWhiteSpace(channel.Unit) ? channel.Id : $"{channel.Id}，{channel.Unit}"))
            .ToList();
}
