using System.Windows.Input;
using BioFoundry.Next.Desktop.Navigation;

namespace BioFoundry.Next.Desktop.ViewModels;

/// <summary>Start 页"Start something"里的一张引导卡片。</summary>
/// <remarks>
/// 这四张卡片是读法 A（降低方法编辑门槛）在 Start 页的落点：
/// 它们把"我该从哪儿下手"这个问题在第一屏就回答掉，
/// 而不是让人对着六个顶层菜单猜。
/// </remarks>
public sealed class QuickActionViewModel
{
    public QuickActionViewModel(string title, string description, AppView target, ICommand command)
    {
        Title = title;
        Description = description;
        Target = target;
        Command = command;
    }

    public string Title { get; }

    public string Description { get; }

    public AppView Target { get; }

    public ICommand Command { get; }
}
