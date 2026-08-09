using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Managers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace BioFoundry.AdvanceModule.Views
{
    public partial class DocumentView : UserControl 
    {

        public DocumentView()
        {
            InitializeComponent();
            if (!BootStrapper.HasBeenInitialized)
            {
               // base.DataContext = new TestDocument();
            }
        }

        private void ShiftLeftButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if ((button != null) & (button.Tag is IDocument))
            {
                IDocument document = button.Tag as IDocument;
                BootStrapper.GetInstance<DocumentManager>().ShiftLeft(document);
            }
        }

        private void ShiftRightButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if ((button != null) & (button.Tag is IDocument))
            {
                IDocument document = button.Tag as IDocument;
                BootStrapper.GetInstance<DocumentManager>().ShiftRight(document);
            }
        }

        private void Grid_MouseEnter(object sender, MouseEventArgs e)
        {
            ToolBarStackPanel.Opacity = 1.0;
        }

        private void Grid_MouseLeave(object sender, MouseEventArgs e)
        {
            ToolBarStackPanel.Opacity = 0.1;
        }

        private void Grid_TouchEnter(object sender, TouchEventArgs e)
        {
            ToolBarStackPanel.Opacity = 1.0;
        }

        private void Grid_TouchLeave(object sender, TouchEventArgs e)
        {
            ToolBarStackPanel.Opacity = 0.1;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if ((button != null) & (button.Tag is IDocument))
            {
                IDocument document = button.Tag as IDocument;
                BootStrapper.GetInstance<DocumentManager>().CloseDocument(document);
            }
        }

        private void ZoomButton_Click(object sender, RoutedEventArgs e)
        {
            (sender as Button).ContextMenu.IsEnabled = true;
            (sender as Button).ContextMenu.PlacementTarget = sender as Button;
            (sender as Button).ContextMenu.Placement = PlacementMode.Bottom;
            (sender as Button).ContextMenu.IsOpen = true;
        }

    }
}
