using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BioFoundry.Next.Desktop.Views.Shell;

public partial class MenuBarView : UserControl
{
    public MenuBarView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
