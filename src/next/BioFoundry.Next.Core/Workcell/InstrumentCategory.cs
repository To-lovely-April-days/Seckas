namespace BioFoundry.Next.Core.Workcell;

/// <summary>
/// 仪器类别。界面用它决定色条颜色，取值与设计稿 (gbgscheduler.html 的 .c-* 类) 一一对应。
/// </summary>
public enum InstrumentCategory
{
    /// <summary>其他/未分类。设计稿 #9aa4ab</summary>
    Misc,

    /// <summary>板存储。设计稿 #8a5a3b</summary>
    Storage,

    /// <summary>孵箱。设计稿 #dba32c</summary>
    Incubator,

    /// <summary>移液工作站。设计稿 #c53a9d</summary>
    LiquidHandler,

    /// <summary>洗板机。设计稿 #5b46bd</summary>
    Washer,

    /// <summary>揭膜。设计稿 #39b54a</summary>
    Peeler,

    /// <summary>封膜。设计稿 #f7941e</summary>
    Sealer,

    /// <summary>分液。设计稿 #f4b6c4</summary>
    Dispenser,

    /// <summary>酶标仪/读板机。设计稿 #ec5a24</summary>
    Reader,

    /// <summary>机械臂/搬运。</summary>
    Robot
}
