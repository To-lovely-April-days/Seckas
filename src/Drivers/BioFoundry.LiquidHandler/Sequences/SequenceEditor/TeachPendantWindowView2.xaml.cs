using BioFoundry.Controls.Ctrs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using System.Windows.Shapes;

namespace BioFoundry.LiquidHandler.Sequences.SequenceEditor
{
    /// <summary>
    /// TeachPendantWindowView2.xaml 的交互逻辑
    /// </summary>
    public partial class TeachPendantWindowView2 : Window
    {
        private bool ButtonClose = false;
        private static TeachPendantWindowView2 CurrentWindow { get; set; }

        public SequenceManager SequenceManager { get; set; }
        public TeachPendantWindowView2(SequenceManager sequenceManager)
        {
            this.InitializeComponent();
            TeachPendantWindowView2.CurrentWindow = this;
            this.SequenceManager = sequenceManager;
            ((Window)this).Closing += new CancelEventHandler(this.TeachPendantWindowView_Closing);
        }
        private void TeachPendantWindowView_Closing(object sender, CancelEventArgs e)
        {
            if (this.ButtonClose || MessageBox.Show("Discard possible changes?", "Discard Changes?", MessageBoxButton.OKCancel) != MessageBoxResult.Cancel)
                return;
            e.Cancel = true;
        }

        public static void BringBackIntoView()
        {
            if (TeachPendantWindowView2.CurrentWindow == null)
                return;
            try
            {
                ((FrameworkElement)TeachPendantWindowView2.CurrentWindow).BringIntoView();
            }
            catch
            {
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.ButtonClose = true;
            ((Window)this).Close();
        }

        private void Save_Clicked(object sender, RoutedEventArgs e)
        {
            this.ButtonClose = true;
            ((Window)this).Close();
        }

    }
}
