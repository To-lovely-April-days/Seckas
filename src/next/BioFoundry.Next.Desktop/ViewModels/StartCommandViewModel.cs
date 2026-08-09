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
    private bool _isEnabledOverride = true;

    public StartCommandViewModel(string title, string iconKey, ICommand? command = null, string? shortcut = null)
    {
        Title = title;
        IconKey = iconKey;
        Command = command;
        Shortcut = shortcut;
    }

    public string Title { get; }

    /// <summary>快捷键提示，如 "Ctrl+S"。没有快捷键时为 null，那一格就空着。</summary>
    public string? Shortcut { get; }

    /// <summary>
    /// 图标资源键的中间段。模板用 ResourceLookupConverter 拼成
    /// <c>Icon.{IconKey}.Stroke</c> 和 <c>Icon.{IconKey}.Fill</c>。
    /// </summary>
    public string IconKey { get; }

    public ICommand? Command { get; }

    /// <summary>
    /// 这一项当前是否可用。
    /// </summary>
    /// <remarks>
    /// 两种不可用要区分开：命令还没接通（<see cref="Command"/> 为 null），
    /// 和接通了但当前状态下无意义（比如没打开方法时的「保存」）。
    /// 两种都禁用，但提示语不一样。
    /// </remarks>
    public bool IsImplemented => Command is not null && _isEnabledOverride;

    /// <summary>由外部按当前状态开关这一项。</summary>
    public bool IsEnabledOverride
    {
        get => _isEnabledOverride;
        set
        {
            if (Set(ref _isEnabledOverride, value))
            {
                RaisePropertyChanged(nameof(IsImplemented));
                RaisePropertyChanged(nameof(Hint));
            }
        }
    }

    public bool IsActive
    {
        get => _isActive;
        set => Set(ref _isActive, value);
    }

    /// <summary>不可用时给出的说明，避免用户以为是坏了。</summary>
    public string? Hint => (Command, _isEnabledOverride) switch
    {
        (null, _) => "尚未实现",
        (_, false) => "当前没有打开的方法",
        _ => null
    };
}

/// <summary>命令列表里的一条分隔线。</summary>
public sealed class StartCommandSeparator
{
}
