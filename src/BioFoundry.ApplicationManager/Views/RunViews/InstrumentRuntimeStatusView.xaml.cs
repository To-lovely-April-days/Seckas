using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Run;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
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
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.ViewModels;

namespace BioFoundry.ApplicationManager.Views
{
    public partial class InstrumentRuntimeStatusView : UserControl, INotifyPropertyChanged, IPartImportsSatisfiedNotification//, IComponentConnector
    {
        public ProgramManager ProgramManager = BootStrapCache.ProgramManager;

        private ObservableCollection<string> PlatesOnNestsPrivate;
        private bool MouseIsOver;
        private IMessagingService MessagingService => BootStrapCache.MessagingService;

        private SelectionManager SelectionManager => BootStrapper.GetInstance<SelectionManager>();
         
        public XRelayCommand<object> Advanced { get; private set; }

        public Instrument Instrument { get; set; }

        public ObservableCollection<string> PlatesOnNests
        {
            get
            {
                return PlatesOnNestsPrivate;
            }
            set
            {
                if (PlatesOnNestsPrivate != value)
                {
                    PlatesOnNestsPrivate = value;
                    OnPropertyChanged("PlatesOnNests");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public InstrumentRuntimeStatusView()
        {
            InitializeComponent();
            BootStrapper.SatisfyImports(this);
            base.DataContext = this;
            OnImportsSatisfied();
        }

        public InstrumentRuntimeStatusView(Instrument instrument)
            : this()
        {
            Instrument = instrument;
            instrument.UpdatePlatesOnNest();

            Advanced = new XRelayCommand<object>(delegate (object o)
            {
                Instrument instrument = o as Instrument;
                if (instrument != null)
                {
                    AdvancedInstrumentOptionsViewModel dataContext = new AdvancedInstrumentOptionsViewModel(instrument);
                    AdvancedInstrumentOptionsWindow window = new AdvancedInstrumentOptionsWindow
                    {
                        DataContext = dataContext
                    };
                    window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    window.Owner = Application.Current.MainWindow;
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        window.Show();
                    });
                }
            });
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe(delegate (SelectedItemChangedMessage m)
            {
                if (m.Item is Instrument)
                {
                    if (Instrument.IsSelected)
                    {
                        Border.BorderBrush = new SolidColorBrush(Colors.Black);
                        //SelectionScale.ScaleX = 1.05;
                        //SelectionScale.ScaleY = 1.05;
                    }
                    else
                    {
                        Border.BorderBrush = new SolidColorBrush(Colors.Transparent);
                        //SelectionScale.ScaleX = 1.0;
                        //SelectionScale.ScaleY = 1.0;
                    }
                }
            });
        }

        private void Grid_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            MouseIsOver = true;
        }

        private void Grid_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (MouseIsOver)
            {
                SelectionManager.Select(this, Instrument);
            }
        }

        private void Grid_MouseLeave(object sender, MouseEventArgs e)
        {
            MouseIsOver = false;
        }


    }
}
