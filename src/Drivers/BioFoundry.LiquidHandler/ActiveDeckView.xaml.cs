using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.LiquidHandler.Sequences; 
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BioFoundry.LiquidHandler
{
  public partial class ActiveDeckView : UserControl, INotifyPropertyChanged, IComponentConnector
  {
    private string InstanceNamePrivate;
    private string Nest1BarcodePrivate;
    private string Nest2BarcodePrivate;
    private string Nest3BarcodePrivate;
    private string Nest4BarcodePrivate;
    private string Nest5BarcodePrivate;
    private string Nest6BarcodePrivate;
    private string Nest7BarcodePrivate;
    private string Nest8BarcodePrivate;
    private string Nest9BarcodePrivate;
    private Action OnCloseAction;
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

    public string Nest1Barcode
    {
      get => this.Nest1BarcodePrivate;
      set
      {
        if (!(this.Nest1BarcodePrivate != value))
          return;
        this.Nest1BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest1Barcode));
      }
    }

    public string Nest2Barcode
    {
      get => this.Nest2BarcodePrivate;
      set
      {
        if (!(this.Nest2BarcodePrivate != value))
          return;
        this.Nest2BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest2Barcode));
      }
    }

    public string Nest3Barcode
    {
      get => this.Nest3BarcodePrivate;
      set
      {
        if (!(this.Nest3BarcodePrivate != value))
          return;
        this.Nest3BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest3Barcode));
      }
    }

    public string Nest4Barcode
    {
      get => this.Nest4BarcodePrivate;
      set
      {
        if (!(this.Nest4BarcodePrivate != value))
          return;
        this.Nest4BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest4Barcode));
      }
    }

    public string Nest5Barcode
    {
      get => this.Nest5BarcodePrivate;
      set
      {
        if (!(this.Nest5BarcodePrivate != value))
          return;
        this.Nest5BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest5Barcode));
      }
    }

    public string Nest6Barcode
    {
      get => this.Nest6BarcodePrivate;
      set
      {
        if (!(this.Nest6BarcodePrivate != value))
          return;
        this.Nest6BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest6Barcode));
      }
    }

    public string Nest7Barcode
    {
      get => this.Nest7BarcodePrivate;
      set
      {
        if (!(this.Nest7BarcodePrivate != value))
          return;
        this.Nest7BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest7Barcode));
      }
    }

    public string Nest8Barcode
    {
      get => this.Nest8BarcodePrivate;
      set
      {
        if (!(this.Nest8BarcodePrivate != value))
          return;
        this.Nest8BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest8Barcode));
      }
    }

    public string Nest9Barcode
    {
      get => this.Nest9BarcodePrivate;
      set
      {
        if (!(this.Nest9BarcodePrivate != value))
          return;
        this.Nest9BarcodePrivate = value;
        this.OnPropertyChanged(nameof (Nest9Barcode));
      }
    }

    public ActiveDeckView()
    {
      this.InitializeComponent();
      this.DataContext = (object) this;
    }

    public void Initialize(Program program, Instrument instrument)
    {
      this.InstanceName = instrument.InstanceName;
      IEnumerable<VariableBase> variables = ((IEnumerable<VariableBase>) program.Variables).Where<VariableBase>((Func<VariableBase, bool>) (v => v.Name.StartsWith("Plate On " + instrument.InstanceName + " Position ")));
      foreach (VariableBase variable in variables)
      {
        variable.PropertyChanged += new PropertyChangedEventHandler(this.Variable_PropertyChanged);
        this.UpdateValue(variable);
      }
      this.OnCloseAction = (Action) (() =>
      {
        foreach (VariableBase variableBase in variables)
          variableBase.PropertyChanged -= new PropertyChangedEventHandler(this.Variable_PropertyChanged);
      });
    }

    public void InitializeForManualUpdate(string instanceName) => this.InstanceName = instanceName;

    private void Variable_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
      if (!(sender is VariableBase variable) || !(e.PropertyName == "BaseValue"))
        return;
      this.UpdateValue(variable);
    }

    private void UpdateValue(VariableBase variable)
    {
      if (variable.Name.EndsWith("Position 1"))
        this.Nest1Barcode = variable.BaseValue;
      if (variable.Name.EndsWith("Position 2"))
        this.Nest2Barcode = variable.BaseValue;
      if (variable.Name.EndsWith("Position 3"))
        this.Nest3Barcode = variable.BaseValue;
      if (variable.Name.EndsWith("Position 4"))
        this.Nest4Barcode = variable.BaseValue;
      if (variable.Name.EndsWith("Position 5"))
        this.Nest5Barcode = variable.BaseValue;
      if (variable.Name.EndsWith("Position 6"))
        this.Nest6Barcode = variable.BaseValue;
      if (variable.Name.EndsWith("Position 7"))
        this.Nest7Barcode = variable.BaseValue;
      if (variable.Name.EndsWith("Position 8"))
        this.Nest8Barcode = variable.BaseValue;
      if (!variable.Name.EndsWith("Position 9"))
        return;
      this.Nest9Barcode = variable.BaseValue;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
      if (this.PropertyChanged == null)
        return;
      this.PropertyChanged((object) this, new PropertyChangedEventArgs(propertyName));
    }

    public void Dispose()
    {
      try
      {
      }
      catch (Exception ex)
      {
        //Log.LogException(ex, "ActiveDeckView.Dispose");
      }
    }

    public void UpdateManually(
      string nest1,
      string nest2,
      string nest3,
      string nest4,
      string nest5,
      string nest6,
      string nest7,
      string nest8,
      string nest9)
    {
      this.Nest1Barcode = nest1;
      this.Nest2Barcode = nest2;
      this.Nest3Barcode = nest3;
      this.Nest4Barcode = nest4;
      this.Nest5Barcode = nest5;
      this.Nest6Barcode = nest6;
      this.Nest7Barcode = nest7;
      this.Nest8Barcode = nest8;
      this.Nest9Barcode = nest9;
    }

    public void UpdateManually(DeckState state)
    {
    }

    //[DebuggerNonUserCode]
    //[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    //public void InitializeComponent()
    //{
    //  if (this._contentLoaded)
    //    return;
    //  this._contentLoaded = true;
    //  Application.LoadComponent((object) this, new Uri("/BioFoundry.LiquidHandler;component/activedeckview.xaml", UriKind.Relative));
    //}

    //[DebuggerNonUserCode]
    //[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    //[EditorBrowsable(EditorBrowsableState.Never)]
    //void IComponentConnector.Connect(int connectionId, object target) => this._contentLoaded = true;
  }
}
