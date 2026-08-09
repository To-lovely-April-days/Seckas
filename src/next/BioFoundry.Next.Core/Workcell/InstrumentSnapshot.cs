namespace BioFoundry.Next.Core.Workcell;

/// <summary>一台仪器在某一时刻的对外快照。</summary>
/// <param name="Id">稳定标识。<b>不要用实例名当 key</b>——老代码把示教点存成
/// <c>&lt;实例名&gt; Locations.xml</c>、库存表叫 <c>&lt;实例名&gt;_&lt;配置名&gt;_Stacks</c>，
/// 而布局里重命名设备没有配套改名逻辑，丢示教点等于机械臂撞机。</param>
/// <param name="DisplayName">界面上显示的名字，可随时改。</param>
/// <param name="State">粗粒度状态。</param>
/// <param name="StatusText">给人看的一句话状态，例如 "Ready"、"预热中 42°C"。</param>
/// <param name="Category">仪器类别，界面据此取色条颜色。</param>
public sealed record InstrumentSnapshot(
    Guid Id,
    string DisplayName,
    InstrumentState State,
    string StatusText,
    InstrumentCategory Category);
