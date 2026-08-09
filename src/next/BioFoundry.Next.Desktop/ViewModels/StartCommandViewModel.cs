using System.Windows.Input;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>Start 页左侧命令导航里的一项。</summary>
/// <remarks>
/// 做成数据驱动是为了让图标只写一遍模板。设计稿里这九项的结构完全一致
/// （图标 + 14px 间距 + 文字 + 3px 左侧强调边），没必要在 XAML 里重复九次。
/// </remarks>
public sealed class StartCommandViewModel : ObservableObject
{
    private bool _isActive;

    public StartCommandViewModel(string title, string iconKey, ICommand? command = null)
    {
        Title = title;
        IconKey = iconKey;
        Command = command;
    }

    public string Title { get; }

    /// <summary>
    /// 图标资源键的中间段。模板用 ResourceLookupConverter 拼成
    /// <c>Icon.{IconKey}.Stroke</c> 和 <c>Icon.{IconKey}.Fill</c>。
    /// </summary>
    public string IconKey { get; }

    public ICommand? Command { get; }

    /// <summary>命令是否已经接通。未接通的项在界面上禁用，而不是做成点了没反应的空壳。</summary>
    public bool IsImplemented => Command is not null;

    public bool IsActive
    {
        get => _isActive;
        set => Set(ref _isActive, value);
    }

    /// <summary>未接通时给出的说明，避免用户以为是坏了。</summary>
    public string? Hint => IsImplemented ? null : "尚未实现";
}

/// <summary>命令列表里的一条分隔线。</summary>
public sealed class StartCommandSeparator
{
}
