using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Base.Common;
using Prism.Commands;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace BioFoundry.ApplicationManager.Views
{
    public partial class InstrumentLockWindow : Window, INotifyPropertyChanged//, IComponentConnector
    {
        private DispatcherTimer Timer = new DispatcherTimer();

        private Instrument InstrumentPrivate;
        public Instrument Instrument
        {
            get
            {
                return InstrumentPrivate;
            }
            set
            {
                if (InstrumentPrivate != value)
                {
                    InstrumentPrivate = value;
                    OnPropertyChanged("Instrument");
                }
            }
        }

        public bool ManuallyClosed { get; set; }

        public XRelayCommand Unlock { get; set; }

        public string WindowTitle
        {
            get
            {
                if (Instrument != null)
                {
                    return Instrument.Name + " Locked";
                }
                return "Instrument Locked";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public InstrumentLockWindow(Instrument instrument)
        {
            InitializeComponent();
            base.DataContext = this;
            Instrument = instrument;
            Unlock = new XRelayCommand(delegate
            {
                Instrument.IsLocked = false;
            });
            Timer.Tick += Timer_Tick;
            base.Closing += InstrumentLockWindow_Closing;
            ManuallyClosed = true;
        }

        private void InstrumentLockWindow_Closing(object sender, CancelEventArgs e)
        {
            if (ManuallyClosed)
            {
                BootStrapper.GetInstance<IMessagingService>().SafePublish(new RequestProgramStopMessage(this));
                e.Cancel = true;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (Instrument != null && !Instrument.IsLocked)
            {
                ManuallyClosed = false;
                Close();
            }
        }

        public void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }


    }
}
