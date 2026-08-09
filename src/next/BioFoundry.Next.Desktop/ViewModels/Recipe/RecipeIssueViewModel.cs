using BioFoundry.Next.Core.Diagnostics;
using BioFoundry.Next.Core.Recipes;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.ViewModels.Recipe;

/// <summary>校验面板里的一条。</summary>
/// <remarks>
/// 和台面页的问题条一样是两段：第一行说哪儿不对，第二行说怎么办。
/// 只说前者，用户知道错了却不知道下一步做什么——而我们的目标用户
/// 恰恰是不天天用这个软件的人。想不出处置办法的检查，本身就该重新考虑要不要做。
/// </remarks>
public sealed class RecipeIssueViewModel
{
    public RecipeIssueViewModel(RecipeIssue issue, RelayCommand? revealCommand)
    {
        Issue = issue;
        RevealCommand = revealCommand;
    }

    public RecipeIssue Issue { get; }

    public string Message => Issue.Message;

    public string Remedy => Issue.Remedy;

    public bool IsError => Issue.Severity == IssueSeverity.Error;

    /// <summary>图标资源键中间段，界面拼成 <c>Icon.Issue{0}.Stroke</c>。</summary>
    public string SeverityIconKey => IsError ? "Error" : "Warn";

    /// <summary>颜色令牌键中间段，界面拼成 <c>Issue.{0}</c>。</summary>
    public string SeverityKey => Issue.Severity.ToString();

    /// <summary>点一下跳到出问题的步骤或变量。跳不过去时为 null。</summary>
    public RelayCommand? RevealCommand { get; }

    public bool CanReveal => RevealCommand is not null;
}
