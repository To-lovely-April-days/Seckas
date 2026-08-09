using Avalonia.Controls;
using Avalonia.Platform.Storage;
using BioFoundry.Next.Core;
using BioFoundry.Next.Desktop.Mvvm;

namespace BioFoundry.Next.Desktop.Services;

/// <summary>基于 Avalonia StorageProvider 的实现，各平台通用。</summary>
public sealed class StorageProviderFileDialogService : IFileDialogService
{
    private readonly Func<TopLevel?> _topLevelAccessor;

    public StorageProviderFileDialogService(Func<TopLevel?> topLevelAccessor)
        => _topLevelAccessor = topLevelAccessor;

    public async Task<string?> PickProgramAsync()
    {
        var topLevel = _topLevelAccessor();
        if (topLevel is null)
        {
            AppLog.Warn("没有可用的顶层窗口，无法打开文件对话框");
            return null;
        }

        var storage = topLevel.StorageProvider;

        // 默认定位到方法目录。失败不影响打开对话框，只是起始位置不同。
        IStorageFolder? startIn = null;
        try
        {
            startIn = await storage.TryGetFolderFromPathAsync(AppPaths.Programs).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            AppLog.Warn("无法定位方法目录，使用系统默认起始位置", ex);
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "打开方法",
            AllowMultiple = false,
            SuggestedStartLocation = startIn,
            FileTypeFilter =
            [
                new FilePickerFileType("BioFoundry 方法")
                {
                    Patterns = ["*" + AppPaths.ProgramExtension]
                },
                FilePickerFileTypes.All
            ]
        }).ConfigureAwait(true);

        return files.Count > 0 ? files[0].Path.LocalPath : null;
    }
}
