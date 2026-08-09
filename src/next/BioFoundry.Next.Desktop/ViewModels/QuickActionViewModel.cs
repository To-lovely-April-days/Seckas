using System.Windows.Input;
using BioFoundry.Next.Desktop.Navigation;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>Start 页"从哪开始"里的一张引导卡片。</summary>
/// <remarks>
/// 这四张卡片是读法 A（降低方法编辑门槛）在 Start 页的落点：
/// 它们把"我该从哪儿下手"这个问题在第一屏就回答掉，
/// 而不是让人对着六个顶层菜单猜。
/// </remarks>
public sealed class QuickActionViewModel
{
    public QuickActionViewModel(string title, string description, string iconKey, AppView target, ICommand command)
    {
        Title = title;
        Description = description;
        IconKey = iconKey;
        Target = target;
        Command = command;
    }

    public string Title { get; }

    public string Description { get; }

    /// <summary>图标资源键的中间段，模板拼成 <c>Icon.Quick.{IconKey}.Stroke</c>。</summary>
    public string IconKey { get; }

    public AppView Target { get; }

    public ICommand Command { get; }
}
