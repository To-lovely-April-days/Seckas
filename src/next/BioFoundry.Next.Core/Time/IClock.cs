namespace BioFoundry.Next.Core.Time;

/// <summary>
/// 时间源。
/// </summary>
/// <remarks>
/// 全系统<b>只有这里能取当前时间</b>。散落的 <c>DateTime.Now</c> 会带来三个问题：
/// 仿真跑不了（时间不能加速也不能冻结）、审计时间戳来源不唯一、
/// 测试没法构造"跨过午夜""恰好超时"这类场景。
///
/// 老代码有 <c>Clock.Get().Now</c> 和 <c>Clock.FreezeClock</c>，方向是对的，
/// 但它是静态服务定位器：谁都能改全局时间，改了之后不知道影响到谁。
/// 这里改成注入的接口。
///
/// 用 <see cref="DateTimeOffset"/> 而不是 <see cref="DateTime"/>：
/// 审计记录会跨时区被读（远程值班、异地审计），不带偏移量的时间戳解释不唯一。
/// </remarks>
public interface IClock
{
    DateTimeOffset Now { get; }
}

/// <summary>真实时间。</summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;
}

/// <summary>
/// 可控时间。仿真与测试用。
/// </summary>
/// <remarks>
/// 黑灯运行动辄十几个小时，仿真必须能把时间快进，否则验证一次方法要等一整天。
/// </remarks>
public sealed class ControlledClock : IClock
{
    private DateTimeOffset _now;

    public ControlledClock(DateTimeOffset start) => _now = start;

    public DateTimeOffset Now => _now;

    /// <summary>把时间往前推。不允许倒退——审计序列必须单调。</summary>
    public void Advance(TimeSpan span)
    {
        if (span < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(span), "时间不能倒退：审计记录依赖时间戳单调递增。");
        }

        _now += span;
    }
}
