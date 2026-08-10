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

    /// <summary>选一个 CSV 读进来。取消时返回 null。</summary>
    Task<string?> PickCsvAsync(string title);

    /// <summary>选一个 CSV 存出去。取消时返回 null。</summary>
    Task<string?> PickSaveCsvAsync(string title, string suggestedName);

    /// <summary>给用户一条提示。用于报告打开/保存失败这类必须让人知道的事。</summary>
    Task ShowMessageAsync(string title, string message);

    /// <summary>确认对话框。返回 true 表示用户选择继续。</summary>
    Task<bool> ConfirmAsync(string title, string message);

    /// <summary>
    /// 带对象名的确认对话框。<paramref name="emphasis"/> 会在说明里加重显示。
    /// </summary>
    /// <remarks>
    /// 单独一个重载是因为"哪个方法有未保存改动"是这句话里最关键的信息，
    /// 拼进 message 里就和其余文字一样平，用户扫一眼抓不到重点。
    /// </remarks>
    Task<bool> ConfirmAsync(string title, string emphasis, string message);

    /// <summary>
    /// 列一串校核结果。
    /// </summary>
    /// <remarks>
    /// 放在这个接口上，是因为"怎么拿到顶层窗口"这件事只该有一处实现。
    /// 名字里的 File 已经名不副实（ShowMessageAsync / ConfirmAsync 也不是文件操作），
    /// 但改名要动每一个调用点，换来的只是名字好看一点。
    /// </remarks>
    Task ShowIssuesAsync(string title, IReadOnlyList<DialogIssue> issues);
}
