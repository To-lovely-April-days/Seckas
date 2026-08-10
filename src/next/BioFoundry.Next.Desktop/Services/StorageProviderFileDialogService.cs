using Avalonia.Controls;
using Avalonia.Platform.Storage;
using BioFoundry.Next.Core;
using BioFoundry.Next.Desktop.Mvvm;
using BioFoundry.Next.Desktop.Views.Dialogs;

namespace BioFoundry.Next.Desktop.Services;

/// <summary>基于 Avalonia StorageProvider 的实现，各平台通用。</summary>
public sealed class StorageProviderFileDialogService : IFileDialogService
{
    private readonly Func<Window?> _windowAccessor;

    public StorageProviderFileDialogService(Func<Window?> windowAccessor)
        => _windowAccessor = windowAccessor;

    private static FilePickerFileType ProgramFileType => new("BioFoundry 方法")
    {
        Patterns = ["*" + AppPaths.ProgramExtension]
    };

    public async Task<string?> PickProgramAsync()
    {
        if (_windowAccessor() is not { } window)
        {
            AppLog.Warn("没有可用的顶层窗口，无法打开文件对话框");
            return null;
        }

        var files = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "打开方法",
            AllowMultiple = false,
            SuggestedStartLocation = await TryGetProgramsFolderAsync(window).ConfigureAwait(true),
            FileTypeFilter = [ProgramFileType, FilePickerFileTypes.All]
        }).ConfigureAwait(true);

        return files.Count > 0 ? files[0].Path.LocalPath : null;
    }

    private static FilePickerFileType CsvFileType => new("CSV 表格")
    {
        Patterns = ["*.csv"]
    };

    public async Task<string?> PickCsvAsync(string title)
    {
        if (_windowAccessor() is not { } window)
        {
            AppLog.Warn("没有可用的顶层窗口，无法打开文件对话框");
            return null;
        }

        var files = await window.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = [CsvFileType, FilePickerFileTypes.All]
        }).ConfigureAwait(true);

        return files.Count > 0 ? files[0].Path.LocalPath : null;
    }

    public async Task<string?> PickSaveCsvAsync(string title, string suggestedName)
    {
        if (_windowAccessor() is not { } window)
        {
            AppLog.Warn("没有可用的顶层窗口，无法打开保存对话框");
            return null;
        }

        var file = await window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = title,
            SuggestedFileName = suggestedName,
            DefaultExtension = "csv",
            FileTypeChoices = [CsvFileType]
        }).ConfigureAwait(true);

        return file?.Path.LocalPath;
    }

    public async Task<string?> PickSaveProgramAsync(string suggestedName)
    {
        if (_windowAccessor() is not { } window)
        {
            AppLog.Warn("没有可用的顶层窗口，无法打开保存对话框");
            return null;
        }

        var file = await window.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "保存方法",
            SuggestedFileName = suggestedName,
            DefaultExtension = AppPaths.ProgramExtension.TrimStart('.'),
            SuggestedStartLocation = await TryGetProgramsFolderAsync(window).ConfigureAwait(true),
            FileTypeChoices = [ProgramFileType]
        }).ConfigureAwait(true);

        return file?.Path.LocalPath;
    }

    public Task ShowMessageAsync(string title, string message)
        => ShowAsync(new MessageDialogOptions
        {
            Title = title,
            Heading = title,
            Body = message,
            ConfirmText = "知道了"
        });

    public Task<bool> ConfirmAsync(string title, string message)
        => ShowAsync(new MessageDialogOptions
        {
            Title = title,
            Heading = title,
            Body = message,
            // 「继续」→「不保存并继续」。确认框里用户该读到的是这一下会发生什么，
            // 不是"下一步"。设计稿 uicomponents.html 的文案注记就是这一条。
            ConfirmText = "不保存并继续",
            CancelText = "取消",
            IsDestructive = true
        });

    /// <summary>带对象名加重的确认框。</summary>
    public Task<bool> ConfirmAsync(string title, string emphasis, string message)
        => ShowAsync(new MessageDialogOptions
        {
            Title = title,
            Heading = title,
            Emphasis = emphasis,
            Body = message,
            ConfirmText = "不保存并继续",
            CancelText = "取消",
            IsDestructive = true
        });

    public async Task ShowIssuesAsync(string title, IReadOnlyList<DialogIssue> issues)
    {
        if (_windowAccessor() is not { } owner)
        {
            // 没有窗口时不能把内容丢掉——校核结果正是"必须让人知道"的那一类。
            AppLog.Warn($"没有可用的顶层窗口，校核结果改为记录日志：{title}");

            foreach (var issue in issues)
            {
                AppLog.Warn($"  [{issue.Level}] {issue.Title} — {issue.Detail}");
            }

            return;
        }

        await CheckDialog.ShowAsync(owner, title, issues).ConfigureAwait(true);
    }

    private async Task<bool> ShowAsync(MessageDialogOptions options)
    {
        if (_windowAccessor() is not { } owner)
        {
            // 没有窗口时不能把内容丢掉——这些消息全都是"必须让人知道"的那一类。
            AppLog.Warn($"没有可用的顶层窗口，对话框内容改为记录日志：{options.Title} — {options.Body}");
            return false;
        }

        return await MessageDialog.ShowAsync(owner, options).ConfigureAwait(true);
    }

    private static async Task<IStorageFolder?> TryGetProgramsFolderAsync(Window window)
    {
        try
        {
            return await window.StorageProvider
                .TryGetFolderFromPathAsync(AppPaths.Programs)
                .ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            // 定位失败只影响起始目录，不影响功能。
            AppLog.Warn("无法定位方法目录，使用系统默认起始位置", ex);
            return null;
        }
    }
}
