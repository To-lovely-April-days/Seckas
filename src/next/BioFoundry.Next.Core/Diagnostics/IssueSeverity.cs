namespace BioFoundry.Next.Core.Diagnostics;

/// <summary>问题的严重程度。台面校验、配方校验、批次展开共用这一套。</summary>
/// <remarks>
/// <b>只有两级，而且刻意不加"信息"这一级。</b>
///
/// 三级以上的严重度体系在实践中一律退化成两级：用户只分"挡不挡我干活"。
/// 多出来的那些级别唯一的作用是让人学会无视整个提示区——
/// 一旦无视养成习惯，真正的 Error 也会被一起无视。
///
/// 判据本身依赖估算值的检查，一律只能到 <see cref="Warning"/>。
/// 拿一个估出来的数去否决用户，是在用软件的自信换用户的信任。
/// </remarks>
public enum IssueSeverity
{
    /// <summary>值得看一眼，但不一定是错的。不阻止任何操作。</summary>
    Warning,

    /// <summary>确定错了。发布批次、开始运行这类动作要被它挡住。</summary>
    Error
}
