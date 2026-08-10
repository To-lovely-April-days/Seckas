using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BioFoundry.Next.Desktop.Views.Batch;

public partial class BatchView : UserControl
{
    public BatchView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
