using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager;
using System;
using System.Collections.Generic;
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
using BioFoundry.RunModule.ViewModels;
using BioFoundry.Base.Common;

namespace BioFoundry.RunModule.Views
{ 
    public partial class IntegrationCtr : UserControl
    {
        private int scrollDelta;

        private static double scrollTimes = 5.0;

        private IMessagingService MessagingService => BootStrapCache.MessagingService;

        private ProgramManager ProgramManager => BootStrapCache.ProgramManager;
        public IntegrationCtr()
        {
            InitializeComponent();
             
        }

        private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            SelectionManager instance = BootStrapper.GetInstance<SelectionManager>();
            instance?.ClearSelecedItems();
           // instance.Select(this, new object() ); 
               instance.Select(this, null );
        }

        private void MouseWheelToSelectionChanged(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)
            {
                scrollDelta += 120;
                if ((double)scrollDelta >= 120.0 * scrollTimes)
                {
                   // BootStrapper.GetInstance<RunViewModel>().PreviousInstrument.Execute();
                    scrollDelta = 0;
                }
            }
            else
            {
                scrollDelta -= 120;
                if ((double)scrollDelta <= -120.0 * scrollTimes)
                {
                   // BootStrapper.GetInstance<RunViewModel>().NextInstrument.Execute();
                    scrollDelta = 0;
                }
            }
        }
    }
}
