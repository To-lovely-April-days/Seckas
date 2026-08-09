namespace BioFoundry.Next.Core.Processes;

/// <summary>
/// 「重复」块的四种走法，以及它的参数名。
/// </summary>
/// <remarks>
/// <b>写成常量而不是枚举</b>：参数值在方法文件里就是这几个中文串，
/// 目录、校验器、界面三处都要认它们。枚举的话每一处都得转换一次，
/// 而转换失败时最容易的写法是"落到第一个值"——那会把一个按条件走的循环
/// 悄悄变成按固定次数走。字符串对不上就是对不上，不会退化成别的语义。
///
/// 这几个词是给人读的，不要改。改了等于让所有存量方法文件里的循环失去走法。
/// </remarks>
public static class RepeatModes
{
    /// <summary>做固定的轮数。洗三次、萃取三次。</summary>
    public const string FixedCount = "固定次数";

    /// <summary>
    /// 每轮开始前判断，条件成立才做——相当于 while。
    /// </summary>
    /// <remarks>条件一开始就不成立时，一轮都不做。「还没到温度就再等一轮」是这种。</remarks>
    public const string CheckFirst = "先判断后做";

    /// <summary>
    /// 先做一轮再判断要不要继续——相当于 do-while。
    /// </summary>
    /// <remarks>
    /// 至少做一次。「先洗一遍，再看滤液 pH 够不够中性」是这种；
    /// 写成先判断的话，第一次还没洗就去测 pH，测的是上一步的残液。
    /// </remarks>
    public const string CheckAfter = "先做后判断";

    /// <summary>对一组位号逐个做一遍——相当于 for-each。</summary>
    public const string EachZone = "逐个位号";

    /// <summary>按条件走的两种。它们必须给出轮数上限。</summary>
    public static bool IsConditional(string? mode)
        => string.Equals(mode, CheckFirst, StringComparison.Ordinal)
        || string.Equals(mode, CheckAfter, StringComparison.Ordinal);

    /// <summary>参数名。校验器和界面都按这些名字取值，不要在别处再写一遍字面量。</summary>
    public static class Keys
    {
        public const string Mode = "方式";
        public const string Count = "次数";
        public const string Condition = "条件";
        public const string ZoneGroup = "位号组";
        public const string MaximumRounds = "最多几轮";
    }
}
