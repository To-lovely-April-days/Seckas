 
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.LiquidHandler.Deck;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace BioFoundry.LiquidHandler
{
  public partial class DeckLayoutWindow : Window, INotifyPropertyChanged, IComponentConnector
  {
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
        this.OnPropertyChanged(nameof (InstanceName));
      }
    }

    public DeckLayoutWindow()
    {
      this.InitializeComponent();
      this.DataContext = (object) this;
    }

    public void Initialize(Program program, Instrument instrument)
    {
      this.Program = program;
      this.Instrument = instrument;
      this.InstanceName = instrument.InstanceName;
      this.ViewModel = (instrument as SequenceBasedLiquidHandlerInstrument).RuntimeDeckViewModel;
      this.DeckView.DataContext = (object) this.ViewModel;
      this.Title = this.InstanceName + " Deck View";
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
      if (this.PropertyChanged == null)
        return;
      this.PropertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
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
