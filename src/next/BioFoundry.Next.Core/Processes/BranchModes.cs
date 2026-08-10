namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 「条件分支」的两种收尾，以及块类动词共用的一点判定。
/// </summary>
/// <remarks>
/// 写成常量而不是枚举，理由同 <see cref="RepeatModes"/>：
/// 这些中文串本身就是存进方法文件的值，转换失败时最容易的写法是
/// "落到第一个值"，而那会把一条走另一支的分支悄悄变成跳过。
/// </remarks>
public static class BranchModes
{
    /// <summary>条件不成立就跳过整块，往下走。</summary>
    public const string Skip = "跳过";

    /// <summary>条件不成立走另一支——块里要有一条「否则」把两支分开。</summary>
    public const string OtherArm = "走另一支";

    public static class Keys
    {
        public const string Condition = "条件";
        public const string Otherwise = "否则";
    }
}

/// <summary>块类动词的 Id，以及"这个块能不能静态展开"。</summary>
/// <remarks>
/// <b>集中在一处，是因为这份名单有四个下游</b>：校验器、物化器、
/// 界面的块头摘要、以及将来的运行层。散在各处的话，加一个块类动词
/// 就要记得改四个地方，而漏掉哪一个都不会报错——只会安静地少做一件事。
/// </remarks>
public static class BlockOperations
{
    public const string Repeat = "logic.repeat";
    public const string Branch = "logic.branch";
    public const string Otherwise = "logic.otherwise";
    public const string Guard = "logic.guard";

    /// <summary>
    /// 这一步能不能在展开批次时静态摊平。
    /// </summary>
    /// <remarks>
    /// 只有按固定次数走的「重复」可以——轮数在编辑期就知道。
    /// 条件分支、失败保护、按条件循环都要到运行时才知道走哪条路，
    /// 而运行层还没接进来。
    ///
    /// <b>这里返回 false 的，物化器必须报错而不是"当普通一步处理"。</b>
    /// 当普通一步处理会把块里的内容原样摊平——一个本该按条件跳过的分支
    /// 变成了无条件执行，而流程看起来完全正常。
    /// </remarks>
    public static bool CanExpandStatically(string operationId, string? mode)
        => string.Equals(operationId, Repeat, StringComparison.Ordinal)
        && string.Equals(mode, RepeatModes.FixedCount, StringComparison.Ordinal);
}
