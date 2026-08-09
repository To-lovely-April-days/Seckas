using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BioFoundry.Next.Desktop.ViewModels;

namespace BioFoundry.Next.Desktop.Views;

public partial class MainWindow : Window
{
    /// <summary>确认过可以丢弃改动之后，第二次 Closing 就直接放行。</summary>
    private bool _closeConfirmed;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    /// <summary>
    /// 有未保存修改时不要直接关掉。
    /// </summary>
    /// <remarks>
    /// Avalonia 的 Closing 是同步的，问不了异步对话框，所以先取消关闭、
    /// 弹完框拿到答案再决定要不要重新 Close()。<c>_closeConfirmed</c> 防止第二次又问一遍。
    /// </remarks>
    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (_closeConfirmed || DataContext is not MainWindowViewModel model || !model.HasUnsavedChanges)
        {
            return;
        }

        e.Cancel = true;

        if (await model.ConfirmDiscardAsync().ConfigureAwait(true))
        {
            _closeConfirmed = true;
            Close();
        }
    }
}
