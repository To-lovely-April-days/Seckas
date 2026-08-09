using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace BioFoundry.Next.Desktop.Views.Recipe;

public partial class RecipeView : UserControl
{
    public RecipeView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
