using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using BioFoundry.Next.Desktop.ViewModels.Layout;

namespace BioFoundry.Next.Desktop.Views.Layout;

public partial class LayoutView : UserControl
{
    public LayoutView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private LayoutViewModel? Model => DataContext as LayoutViewModel;

    /// <summary>点中一台仪器就选中它。</summary>
    /// <remarks>
    /// 用 Click 而不是 PointerPressed，是为了让按钮自己处理键盘激活（空格/回车），
    /// 保住无障碍可达性。
    /// </remarks>
    private void OnInstrumentClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: PlacedInstrumentViewModel instrument } && Model is { } model)
        {
            model.Selected = instrument;
        }

        // 不让事件继续冒到台面空白区，否则刚选中就被清掉。
        e.Handled = true;
    }

    /// <summary>点台面空白处取消选中。</summary>
    private void OnStagePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.Handled && Model is { } model)
        {
            model.Selected = null;
        }
    }

    /// <summary>
    /// 把视口尺寸交给 ViewModel，由它算出「铺满」对应的毫米→像素比例。
    /// </summary>
    /// <remarks>
    /// 缩放基准放在 ViewModel 而不是视图里，是因为仪器的像素几何也要跟着重算；
    /// 两边各算一套迟早会对不上。
    /// </remarks>
    private void OnStageSizeChanged(object? sender, SizeChangedEventArgs e)
        => Model?.SetViewport(e.NewSize.Width, e.NewSize.Height);
}
