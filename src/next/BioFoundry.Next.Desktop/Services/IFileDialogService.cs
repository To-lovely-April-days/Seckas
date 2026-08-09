namespace BioFoundry.Next.Desktop.Services;

/// <summary>
/// 文件对话框。抽成接口是为了让 ViewModel 不直接摸 TopLevel / StorageProvider。
/// </summary>
public interface IFileDialogService
{
    /// <summary>选一个方法文件。取消时返回 null。</summary>
    Task<string?> PickProgramAsync();

    /// <summary>选一个保存位置。取消时返回 null。</summary>
    Task<string?> PickSaveProgramAsync(string suggestedName);

    /// <summary>给用户一条提示。用于报告打开/保存失败这类必须让人知道的事。</summary>
    Task ShowMessageAsync(string title, string message);

    /// <summary>确认对话框。返回 true 表示用户选择继续。</summary>
    Task<bool> ConfirmAsync(string title, string message);
}
