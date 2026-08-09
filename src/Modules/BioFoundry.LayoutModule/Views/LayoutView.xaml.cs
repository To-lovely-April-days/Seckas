using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Unity;

namespace BioFoundry.LayoutModule.Views
{
   // [Export]
    public partial class LayoutView : UserControl
    {
        //private IMessagingService MessagingService;

        public LayoutView()
        {
            InitializeComponent();

            if (BootStrapper.HasBeenInitialized)
            {
                BootStrapper.AddInstance(DragDropContainer, "DragDropContainer");
                //MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }
            base.Loaded += LayoutDesigner_Loaded;
        }

        private void LayoutDesigner_Loaded(object sender, RoutedEventArgs e)
        {
            //base.QueryContinueDrag-= LayoutDesigner_QueryContinueDrag;
            //base.Drop-= LayoutDesigner_Drop;
           
            base.QueryContinueDrag += LayoutDesigner_QueryContinueDrag;
            base.Drop += LayoutDesigner_Drop; 
        }

        private void LayoutDesigner_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
        {
            if (e.KeyStates != DragDropKeyStates.LeftMouseButton)
            {
                DragDropContainer.Visibility = Visibility.Collapsed;
                DragDropContainer.Content = null;
            }
            else
            {
                DragDropContainer.Visibility = Visibility.Visible;
                Point mousePosition = MouseUtilities.GetMousePosition(this); 
                DragDropContainer.Margin = new Thickness(mousePosition.X, mousePosition.Y, 0.0, 0.0);
            }
        }

        private void LayoutDesigner_Drop(object sender, DragEventArgs e)
        {
            DragDropContainer.Visibility = Visibility.Collapsed;
        }

    }
}
