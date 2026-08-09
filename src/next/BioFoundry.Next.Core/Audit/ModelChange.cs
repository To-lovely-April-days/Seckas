using System.Globalization;

namespace BioFoundry.Next.Core.Audit;

/// <summary>
/// 一次模型变更的描述。
/// </summary>
/// <remarks>
/// <b>模型只描述"改了什么"，不知道"谁改的""什么时候"。</b>
/// 后两者由 <see cref="IChangeJournal"/> 在落账时补上。
///
/// 这样分工有两个好处：领域模型不用背身份和时钟两个依赖，
/// 单元测试里构造一次变更也不需要先造一个登录用户。
/// </remarks>
/// <param name="TargetKind">改的是哪一类东西，例如 <c>台面</c> / <c>仪器</c> / <c>配方</c>。</param>
/// <param name="TargetId">对象的稳定标识。台面这类单例用 <see cref="Guid.Empty"/>。</param>
/// <param name="TargetName">给人看的名字，用于审计表格。名字会变，所以要在**变更当时**记下来。</param>
/// <param name="Property">改了哪个属性。增删用 <see cref="Added"/> / <see cref="Removed"/>。</param>
/// <param name="OldValue">旧值。新增时为 null。</param>
/// <param name="NewValue">新值。删除时为 null。</param>
public readonly record struct ModelChange(
    string TargetKind,
    Guid TargetId,
    string TargetName,
    string Property,
    string? OldValue,
    string? NewValue)
{
    /// <summary>表示"这个对象被加进来了"的属性名。</summary>
    public const string Added = "+";

    /// <summary>表示"这个对象被移除了"的属性名。</summary>
    public const string Removed = "-";

    public static ModelChange Add(string kind, Guid id, string name)
        => new(kind, id, name, Added, null, name);

    public static ModelChange Remove(string kind, Guid id, string name)
        => new(kind, id, name, Removed, name, null);

    /// <summary>
    /// 把值统一格式化成字符串。
    /// </summary>
    /// <remarks>
    /// 一律用不变文化：审计记录会跨语言环境被读，
    /// 小数点在一台机器上是「.」在另一台是「,」会让数值记录变得不可比。
    /// </remarks>
    public static string? Format(object? value) => value switch
    {
        null => null,
        string s => s,
        double d => d.ToString("0.###", CultureInfo.InvariantCulture),
        TimeSpan t => t.ToString("c", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()
    };
}

/// <summary>带变更描述的事件参数。</summary>
public sealed class ModelChangedEventArgs : EventArgs
{
    public ModelChangedEventArgs(ModelChange change) => Change = change;

    public ModelChange Change { get; }
}
