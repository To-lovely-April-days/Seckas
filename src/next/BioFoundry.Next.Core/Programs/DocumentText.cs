using BioFoundry.Next.Core.Batches;
using BioFoundry.Next.Core.Identity;
using BioFoundry.Next.Core.Processes;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Core.Values;

namespace BioFoundry.Next.Core.Programs;

/// <summary>
/// 枚举与磁盘上的字符串之间的映射。
/// </summary>
/// <remarks>
/// <b>逐个列出来，不用 <c>Enum.TryParse</c>。</b>
///
/// TryParse 看着省事，代价是把文件格式绑到了 CLR 标识符上：
/// 谁把 <c>Draft</c> 改名成 <c>Editing</c>，编译照过，从此写出去的是新字符串，
/// 而所有老文件读回来会静默落到兜底值——用户看到的是"打开老方法之后
/// 已批准的配方全变成草稿了"，而且没有任何报错。
///
/// 逐个列出来之后，改枚举名会在这个文件里编译不过，逼人当场决定：
/// 是保持磁盘字符串不变，还是写一段迁移。两条路都行，安静地变不行。
///
/// 读不认识的字符串一律回落到<b>最保守</b>的那个值，并且这个选择要写清楚
/// 理由——不认识的状态多半来自更新版本的软件，往宽松了猜是危险的。
/// </remarks>
internal static class DocumentText
{
    // ---------------- 加工对象 ----------------

    public static string From(ProcessSubjectKind value) => value switch
    {
        ProcessSubjectKind.Vessel => "Vessel",
        ProcessSubjectKind.FlowPath => "FlowPath",
        _ => "Vessel"
    };

    public static ProcessSubjectKind ToSubject(string? text) => text switch
    {
        "FlowPath" => ProcessSubjectKind.FlowPath,
        _ => ProcessSubjectKind.Vessel
    };

    // ---------------- 时序容差 ----------------

    public static string From(TimingTolerance value) => value switch
    {
        TimingTolerance.Flexible => "Flexible",
        TimingTolerance.Bounded => "Bounded",
        TimingTolerance.Critical => "Critical",
        _ => "Bounded"
    };

    /// <summary>不认识的一律当 <see cref="TimingTolerance.Bounded"/>。</summary>
    /// <remarks>
    /// 回落到 Flexible 会让一个本来不许挪的步骤变成调度器眼里可以随便挪的步骤；
    /// 回落到 Critical 则会让一份本来能跑的方法排不进去。前者是事故，后者是麻烦，
    /// 所以取中间那个。
    /// </remarks>
    public static TimingTolerance ToTolerance(string? text) => text switch
    {
        "Flexible" => TimingTolerance.Flexible,
        "Critical" => TimingTolerance.Critical,
        _ => TimingTolerance.Bounded
    };

    // ---------------- 值类型 ----------------

    public static string From(ValueKind value) => value switch
    {
        ValueKind.Number => "Number",
        ValueKind.Duration => "Duration",
        ValueKind.Text => "Text",
        ValueKind.Choice => "Choice",
        ValueKind.Boolean => "Boolean",
        ValueKind.Material => "Material",
        ValueKind.Zone => "Zone",
        ValueKind.Condition => "Condition",
        _ => "Text"
    };

    public static ValueKind ToValueKind(string? text) => text switch
    {
        "Number" => ValueKind.Number,
        "Duration" => ValueKind.Duration,
        "Choice" => ValueKind.Choice,
        "Boolean" => ValueKind.Boolean,
        "Material" => ValueKind.Material,
        "Zone" => ValueKind.Zone,
        "Condition" => ValueKind.Condition,
        _ => ValueKind.Text
    };

    // ---------------- 配方状态 ----------------

    public static string From(RecipeStatus value) => value switch
    {
        RecipeStatus.Draft => "Draft",
        RecipeStatus.InReview => "InReview",
        RecipeStatus.Approved => "Approved",
        RecipeStatus.Retired => "Retired",
        _ => "Draft"
    };

    /// <summary>不认识的一律当草稿——绝不能把一个读不懂的状态当成"已批准"。</summary>
    public static RecipeStatus ToRecipeStatus(string? text) => text switch
    {
        "InReview" => RecipeStatus.InReview,
        "Approved" => RecipeStatus.Approved,
        "Retired" => RecipeStatus.Retired,
        _ => RecipeStatus.Draft
    };

    // ---------------- 签名含义 ----------------

    public static string From(SignatureMeaning value) => value switch
    {
        SignatureMeaning.Authored => "Authored",
        SignatureMeaning.Reviewed => "Reviewed",
        SignatureMeaning.Approved => "Approved",
        _ => "Authored"
    };

    /// <summary>不认识的一律当"编写"——最弱的那一种。</summary>
    public static SignatureMeaning ToMeaning(string? text) => text switch
    {
        "Reviewed" => SignatureMeaning.Reviewed,
        "Approved" => SignatureMeaning.Approved,
        _ => SignatureMeaning.Authored
    };

    // ---------------- 角色 ----------------

    public static string From(LabRole value) => value switch
    {
        LabRole.Operator => "Operator",
        LabRole.MethodEngineer => "MethodEngineer",
        LabRole.SystemEngineer => "SystemEngineer",
        LabRole.Supervisor => "Supervisor",
        _ => "Operator"
    };

    /// <summary>不认识的一律当操作员——权限最小的那个。</summary>
    public static LabRole ToRole(string? text) => text switch
    {
        "MethodEngineer" => LabRole.MethodEngineer,
        "SystemEngineer" => LabRole.SystemEngineer,
        "Supervisor" => LabRole.Supervisor,
        _ => LabRole.Operator
    };

    // ---------------- 批次 ----------------

    public static string From(BatchExecution value)
        => value == BatchExecution.Serial ? "Serial" : "Parallel";

    public static BatchExecution ToExecution(string? text)
        => text == "Serial" ? BatchExecution.Serial : BatchExecution.Parallel;

    public static string From(BatchExpansion value) => value switch
    {
        BatchExpansion.Positional => "Positional",
        BatchExpansion.FullFactorial => "FullFactorial",
        BatchExpansion.Worklist => "Worklist",
        _ => "Positional"
    };

    public static BatchExpansion ToExpansion(string? text) => text switch
    {
        "FullFactorial" => BatchExpansion.FullFactorial,
        "Worklist" => BatchExpansion.Worklist,
        _ => BatchExpansion.Positional
    };

    public static string From(BatchStatus value) => value switch
    {
        BatchStatus.Draft => "Draft",
        BatchStatus.Released => "Released",
        _ => "Draft"
    };

    /// <summary>不认识的一律当在编——读不懂的东西不能自动获得"可以开跑"的资格。</summary>
    public static BatchStatus ToBatchStatus(string? text) => text switch
    {
        "Released" => BatchStatus.Released,
        _ => BatchStatus.Draft
    };
}
