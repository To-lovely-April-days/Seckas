namespace BioFoundry.Next.Desktop.Services;

/// <summary>
/// 文件对话框。抽成接口是为了让 ViewModel 不直接摸 TopLevel / StorageProvider。
/// </summary>
public interface IFileDialogService
{
    /// <summary>选一个方法文件。取消时返回 null。</summary>
    Task<string?> PickProgramAsync();
}
