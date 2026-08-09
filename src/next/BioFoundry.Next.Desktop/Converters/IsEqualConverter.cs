using System.Globalization;
using Avalonia.Data.Converters;

namespace BioFoundry.Next.Desktop.Converters;

/// <summary>
/// 值和参数相等吗。
/// </summary>
/// <remarks>
/// 用来把一个字符串状态摊成几个互斥的样式类：
/// <c>Classes.reference="{Binding Kind, Converter={StaticResource IsEqual}, ConverterParameter=Reference}"</c>。
///
/// 另一条路是在 ViewModel 上摆一排 <c>IsReference</c> / <c>IsResolved</c> / <c>IsMissing</c> 布尔属性。
/// 那样每加一种状态就要加一个属性、加一次 RaisePropertyChanged，
/// <b>而且漏掉一个不会报错，只会让某种状态永远显示不出来</b>。
/// 交给转换器，状态种类就只在一个地方定义。
/// </remarks>
public sealed class IsEqualConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.Ordinal);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
