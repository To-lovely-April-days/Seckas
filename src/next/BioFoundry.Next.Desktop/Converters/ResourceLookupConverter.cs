using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace BioFoundry.Next.Desktop.Converters;

/// <summary>
/// 把值按格式拼成资源键，再从应用资源里取出来。
/// </summary>
/// <remarks>
/// 用法：<c>{Binding State, Converter={StaticResource ResourceLookup}, ConverterParameter='Led.{0}'}</c>
/// 枚举 <c>InstrumentState.Ready</c> → 资源键 <c>Led.Ready</c>。
///
/// 这样做的目的是让"状态 → 颜色"的映射<b>只存在于 Tokens.axaml 一处</b>，
/// 而不是散在 ViewModel 里返回 Brush（那会把 UI 类型漏进 VM，
/// 正是老代码 <c>Instrument.ColorBrush</c> 那个问题的开端）。
/// </remarks>
public sealed class ResourceLookupConverter : IValueConverter
{
    /// <summary>
    /// 查不到资源时是否记一条警告。
    /// 图标的 <c>.Fill</c> 部分是可选的（大多数图标只有描边），那种查询用不告警的实例。
    /// </summary>
    public bool WarnIfMissing { get; set; } = true;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null || parameter is not string format)
        {
            return null;
        }

        var key = string.Format(CultureInfo.InvariantCulture, format, value);

        if (Application.Current is { } app && app.TryGetResource(key, app.ActualThemeVariant, out var resource))
        {
            return resource;
        }

        // 找不到就返回 null 让绑定回退到默认值。除非明确声明是可选查询，
        // 否则留一条日志——静默失败正是老代码里最难查的一类问题。
        if (WarnIfMissing)
        {
            Mvvm.AppLog.Warn($"资源键未找到: {key}");
        }

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
