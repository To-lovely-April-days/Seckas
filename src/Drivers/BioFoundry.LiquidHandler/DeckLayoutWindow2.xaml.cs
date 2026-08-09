using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.LiquidHandler.Deck;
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
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BioFoundry.LiquidHandler
{
    /// <summary>
    /// DeckLayoutWindow2.xaml 的交互逻辑
    /// </summary>
    public partial class DeckLayoutWindow2 : Window, INotifyPropertyChanged, IComponentConnector
    {
        public DeckLayoutWindow2()
        {
            InitializeComponent();
            this.DataContext = (object)this;
        }

        private string InstanceNamePrivate;
        private RuntimeDeckView2Model ViewModel;
        private Program Program;
        private Instrument Instrument;
        //internal RuntimeDeckView DeckView;
        //private bool _contentLoaded;

        public string InstanceName
        {
            get => this.InstanceNamePrivate;
            set
            {
                if (!(this.InstanceNamePrivate != value))
                    return;
                this.InstanceNamePrivate = value;
                this.OnPropertyChanged(nameof(InstanceName));
            }
        }
 
        public void Initialize(Program program, Instrument instrument)
        {
            this.Program = program;
            this.Instrument = instrument;
            this.InstanceName = instrument.InstanceName;
            this.ViewModel = (instrument as SequenceBasedLiquidHandlerInstrument).RuntimeDeckViewModel;
            this.DeckView.DataContext = (object)this.ViewModel;
            this.Title = this.InstanceName + " Deck View";
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged == null)
                return;
            this.PropertyChanged((object)this, new PropertyChangedEventArgs(propertyName));
        }

        //[DebuggerNonUserCode]
        //[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        //public void InitializeComponent()
        //{
        //  if (this._contentLoaded)
        //    return;
        //  this._contentLoaded = true;
        //  Application.LoadComponent((object) this, new Uri("/BioFoundry.LiquidHandler;component/decklayoutwindow.xaml", UriKind.Relative));
        //}

        //[DebuggerNonUserCode]
        //[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        //internal Delegate _CreateDelegate(Type delegateType, string handler) => Delegate.CreateDelegate(delegateType, (object) this, handler);

        //[DebuggerNonUserCode]
        //[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        //[EditorBrowsable(EditorBrowsableState.Never)]
        //void IComponentConnector.Connect(int connectionId, object target)
        //{
        //  if (connectionId == 1)
        //    this.DeckView = (RuntimeDeckView) target;
        //  else
        //    this._contentLoaded = true;
        //}
    }
}

