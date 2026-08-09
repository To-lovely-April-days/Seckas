  
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Managers;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences.SequenceEditor.Sequence_Correlations
{
  public class CorrelationRule : Command//ViewModel
  {
    private ProgramManager ProgramManagerPrivate;
    private bool IsStrictPrivate;
    private string RunSequencePrivate;
    private string ComparisonSequencePrivate;
    private string ComparisonVariablePrivate;
    private ObservableCollection<string> SequenceNamesPrivate;
    private ObservableCollection<string> VariableNamesPrivate;

    public ProgramManager ProgramManager
    {
      get
      {
        if (this.ProgramManagerPrivate == null)
          this.ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
        return this.ProgramManagerPrivate;
      }
    }

    public bool IsStrict
    {
      get => this.IsStrictPrivate;
      set
      {
        if (this.IsStrictPrivate == value)
          return;
        this.IsStrictPrivate = value;
        this.OnPropertyChanged(nameof (IsStrict));
      }
    }

    public string RunSequence
    {
      get => this.RunSequencePrivate;
      set
      {
        if (!(this.RunSequencePrivate != value))
          return;
        this.RunSequencePrivate = value;
        this.OnPropertyChanged(nameof (RunSequence));
      }
    }

    public string ComparisonSequence
    {
      get => this.ComparisonSequencePrivate;
      set
      {
        if (!(this.ComparisonSequencePrivate != value))
          return;
        this.ComparisonSequencePrivate = value;
        this.OnPropertyChanged(nameof (ComparisonSequence));
      }
    }

    public string ComparisonVariable
    {
      get => this.ComparisonVariablePrivate;
      set
      {
        if (!(this.ComparisonVariablePrivate != value))
          return;
        this.ComparisonVariablePrivate = value;
        this.OnPropertyChanged(nameof (ComparisonVariable));
      }
    }

    [XmlIgnore]
    public ObservableCollection<string> SequenceNames
    {
      get => this.SequenceNamesPrivate;
      set
      {
        if (this.SequenceNamesPrivate == value)
          return;
        this.SequenceNamesPrivate = value;
        this.OnPropertyChanged(nameof (SequenceNames));
      }
    }

    [XmlIgnore]
    public ObservableCollection<string> VariableNames
    {
      get => this.VariableNamesPrivate;
      set
      {
        if (this.VariableNamesPrivate == value)
          return;
        this.VariableNamesPrivate = value;
        this.OnPropertyChanged(nameof (VariableNames));
      }
    }

    [XmlIgnore]
    public object PropertiesView => this.GetPropertiesView();

    public virtual object GetPropertiesView() => (object) ((object) this).ToString();
  }
}
