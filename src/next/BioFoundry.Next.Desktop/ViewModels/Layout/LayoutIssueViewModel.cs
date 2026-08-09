using BioFoundry.Next.Core.Workcell;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Layout;

/// <summary>问题列表里的一条。</summary>
public sealed class LayoutIssueViewModel
{
    public LayoutIssueViewModel(LayoutIssue issue, RelayCommand? revealCommand)
    {
        Issue = issue;
        RevealCommand = revealCommand;
    }

    public LayoutIssue Issue { get; }

    public string Message => Issue.Message;

    /// <summary>点一下选中出问题的那台仪器。台面级问题没有可选中的对象，为 null。</summary>
    public RelayCommand? RevealCommand { get; }

    public bool CanReveal => RevealCommand is not null;

    public bool IsError => Issue.Severity == LayoutIssueSeverity.Error;

    /// <summary>严重程度对应的令牌键中间段，界面拼成 <c>Issue.{0}</c> 取色。</summary>
    public string SeverityKey => Issue.Severity.ToString();
}
