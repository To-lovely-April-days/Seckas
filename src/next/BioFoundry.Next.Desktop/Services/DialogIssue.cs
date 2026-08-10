namespace BioFoundry.Next.Desktop.Services;

/// <summary>校核结果里一条的分量。</summary>
/// <remarks>
/// 比 <c>IssueSeverity</c> 多一个 <see cref="Ok"/>：那两级回答的是
/// "有什么不对"，而校核这个界面还要回答"查过了，没问题"。
/// 没有那一条的话，一份干干净净的批次点下「校核」得到一个空白弹窗——
/// 用户分不出"查完没事"和"根本没查"。
/// </remarks>
public enum DialogIssueLevel
{
    /// <summary>查过了，这一项没问题。</summary>
    Ok,

    /// <summary>值得看一眼，不挡人。</summary>
    Warning,

    /// <summary>确定错了，挡住发布和运行。</summary>
    Error
}

/// <summary>
/// 校核弹窗里的一条。
/// </summary>
/// <remarks>
/// <b>标题说哪儿不对，说明说该怎么办。</b>两段分开不是排版偏好：
/// 只有标题的提示会被读成"软件说不行"，而用户下一步要做什么全靠猜。
/// 半夜没人的时候，猜错的代价由设备承担。
/// </remarks>
/// <param name="Level">分量。</param>
/// <param name="Title">哪儿不对。一句话。</param>
/// <param name="Detail">该怎么办。要具体到能照着做。</param>
public sealed record DialogIssue(DialogIssueLevel Level, string Title, string Detail);
