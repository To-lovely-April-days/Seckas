using BioFoundry.ApplicationManager;
using System.Windows.Controls;

namespace BioFoundry.ProcessModule.Views
{
    public partial class ProcessView : UserControl
    {
        public ProcessView()
        {
            InitializeComponent();
            if (BootStrapper.HasBeenInitialized)
            {
                BootStrapper.AddInstance(DragDropContainer, "ProcessDragDropContainer");
            }
        }
    }
}
