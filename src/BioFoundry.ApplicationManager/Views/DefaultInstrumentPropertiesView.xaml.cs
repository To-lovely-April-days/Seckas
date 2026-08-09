using BioFoundry.ApplicationManager.Instruments;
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

namespace BioFoundry.ApplicationManager.Views
{
    /// <summary>
    /// DefaultInstrumentPropertiesView.xaml 的交互逻辑
    /// </summary>
    public partial class DefaultInstrumentPropertiesView : UserControl
    {
        public DefaultInstrumentPropertiesView()
        {
            InitializeComponent();
        }
        private void StackPanel_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            Instrument instrument = base.DataContext as Instrument;
            if (instrument != null)
            {
                this.ExecuteCommandsButton.Visibility = (instrument.IsInstrumentPropertiesViewForCommandsBeingShown ? Visibility.Hidden : Visibility.Visible);
            }
        }
    }
    
}
