using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BioFoundry.Next.Desktop.Views.Process;

public partial class ProcessView : UserControl
{
    public ProcessView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
