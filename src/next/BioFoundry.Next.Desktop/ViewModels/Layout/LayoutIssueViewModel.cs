using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>问题列表里的一条。</summary>
/// <remarks>
/// 两行：第一行说哪儿不对，第二行说怎么办。
/// 只给第一行的话，用户知道错了但不知道下一步做什么——
/// 我们的目标用户是客户的工程师，不是天天用这个软件的人。
/// </remarks>
public sealed class LayoutIssueViewModel
{
    public LayoutIssueViewModel(LayoutIssue issue, RelayCommand? revealCommand)
    {
        Issue = issue;
        RevealCommand = revealCommand;
    }

    public LayoutIssue Issue { get; }

    /// <summary>哪儿不对。</summary>
    public string Message => Issue.Message;

    /// <summary>怎么办。</summary>
    public string Remedy => Issue.Remedy;

    /// <summary>点一下选中出问题的那台仪器。台面级问题没有可选中的对象，为 null。</summary>
    public RelayCommand? RevealCommand { get; }

    public bool CanReveal => RevealCommand is not null;

    public bool IsError => Issue.Severity == IssueSeverity.Error;

    /// <summary>严重程度对应的图标资源键中间段，界面拼成 <c>Icon.Issue{0}.Stroke</c>。</summary>
    public string SeverityIconKey => IsError ? "Error" : "Warn";

    /// <summary>严重程度对应的颜色令牌键中间段，界面拼成 <c>Issue.{0}</c>。</summary>
    public string SeverityKey => Issue.Severity.ToString();
}
