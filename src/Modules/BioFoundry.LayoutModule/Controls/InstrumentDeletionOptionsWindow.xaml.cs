using BioFoundry.Controls.Ctrs;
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
using System.Windows.Shapes;

namespace BioFoundry.LayoutModule.Controls
{   
    public partial class InstrumentDeletionOptionsWindow : XWindow  
    {
        public bool DeleteVariables { get; set; }

        public bool DeleteProcedures { get; set; }

        public bool DeleteProcesses { get; set; }

        public bool DeleteDataTables { get; set; }

        public bool DeleteTeachPoints { get; set; }

        public bool DeleteSequences { get; set; }

        public bool DeleteCommands { get; set; }

        public bool DeleteInstrumentConfirmed { get; set; }

        public InstrumentDeletionOptionsWindow()
        {
            DeleteVariables = true;
            DeleteProcedures = true;
            DeleteProcesses = true;
            DeleteCommands = true;
            DeleteDataTables = true;
            InitializeComponent();
            base.DataContext = this;
        }

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            DeleteInstrumentConfirmed = true;
            Close();
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            DeleteInstrumentConfirmed = false;
            Close();
        }

    }

}
