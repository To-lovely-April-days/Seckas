using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BioFoundry.Next.Desktop.Mvvm;

/// <summary>
/// 最小的 INotifyPropertyChanged 基类。
/// </summary>
/// <remarks>
/// 刻意不引 MVVM 框架。理由：这一层没有任何复杂度，而每引一个依赖就多一份升级负担；
/// 真正需要时再引也不迟。属性写法保持 <c>Set(ref _field, value)</c> 一种，
/// 不要出现老代码里 <c>XxxPrivate</c> 那种反编译遗留的字段命名。
/// </remarks>
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    /// <summary>赋值并在真正变化时通知。返回是否发生了变化。</summary>
    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        RaisePropertyChanged(propertyName);
        return true;
    }
}
