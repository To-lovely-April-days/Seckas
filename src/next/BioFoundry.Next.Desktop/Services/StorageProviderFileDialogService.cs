using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Platform.Storage;
using BioFoundry.Next.Core;
using BioFoundry.Next.Desktop.Mvvm;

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
        => ShowDialogAsync(title, message, confirmText: "知道了", cancelText: null);

    public async Task<bool> ConfirmAsync(string title, string message)
        => await ShowDialogAsync(title, message, confirmText: "继续", cancelText: "取消").ConfigureAwait(true);

    /// <summary>
    /// 极简对话框。
    /// </summary>
    /// <remarks>
    /// Avalonia 没有内置的消息框，这里自己搭一个最小实现，
    /// 目的是<b>不要把失败静默吞掉</b>。样式统一等做设置页时再一并处理。
    /// </remarks>
    private async Task<bool> ShowDialogAsync(string title, string message, string confirmText, string? cancelText)
    {
        if (_windowAccessor() is not { } owner)
        {
            AppLog.Warn($"没有可用的顶层窗口，对话框内容改为记录日志：{title} — {message}");
            return false;
        }

        var result = false;

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8
        };

        var dialog = new Window
        {
            Title = title,
            Width = 420,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false
        };

        if (cancelText is not null)
        {
            var cancel = new Button { Content = cancelText, MinWidth = 76 };
            cancel.Click += (_, _) => dialog.Close();
            buttons.Children.Add(cancel);
        }

        var confirm = new Button { Content = confirmText, MinWidth = 76, IsDefault = true };
        confirm.Click += (_, _) =>
        {
            result = true;
            dialog.Close();
        };
        buttons.Children.Add(confirm);

        dialog.Content = new StackPanel
        {
            Margin = new Avalonia.Thickness(20),
            Spacing = 18,
            Children =
            {
                new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                buttons
            }
        };

        await dialog.ShowDialog(owner).ConfigureAwait(true);
        return result;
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
