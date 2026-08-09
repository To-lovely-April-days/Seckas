 
using System;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences.SequenceEditor.Sequence_Correlations
{
  public class IfSequenceRule : CorrelationRule
  {
    private int StepForComparisonPrivate;
    private int IterationForComparisonPrivate;
    private string SequenceForIterationComparisonPrivate;
    private SequenceIsCriteria IsCriteriaPrivate;

    public int StepForComparison
    {
      get => this.StepForComparisonPrivate;
      set
      {
        if (this.StepForComparisonPrivate == value)
          return;
        this.StepForComparisonPrivate = value;
        this.OnPropertyChanged(nameof (StepForComparison));
      }
    }

    public int IterationForComparison
    {
      get => this.IterationForComparisonPrivate;
      set
      {
        if (this.IterationForComparisonPrivate == value)
          return;
        this.IterationForComparisonPrivate = value;
        this.OnPropertyChanged(nameof (IterationForComparison));
      }
    }

    public string SequenceForIterationComparison
    {
      get => this.SequenceForIterationComparisonPrivate;
      set
      {
        if (!(this.SequenceForIterationComparisonPrivate != value))
          return;
        this.SequenceForIterationComparisonPrivate = value;
        this.OnPropertyChanged(nameof (SequenceForIterationComparison));
      }
    }

    public SequenceIsCriteria IsCriteria
    {
      get => this.IsCriteriaPrivate;
      set
      {
        if (this.IsCriteriaPrivate == value)
          return;
        this.IsCriteriaPrivate = value;
        this.OnPropertyChanged(nameof (IsCriteria));
      }
    }

    [XmlIgnore]
    public SequenceManager SequenceManager { get; set; }

    public virtual void Initialize(SequenceManager sequenceManager) => this.SequenceManager = sequenceManager;

    public bool IsRuleMet()
    {
      switch (this.IsCriteria)
      {
        case SequenceIsCriteria.Running:
          return this.SequenceManager.GetSequence(this.ComparisonSequence).CurrentStep > 1;
        case SequenceIsCriteria.NotRunning:
          return this.SequenceManager.GetSequence(this.ComparisonSequence).CurrentStep <= 1;
        case SequenceIsCriteria.StepOrHigher:
        case SequenceIsCriteria.StepOrLower:
        case SequenceIsCriteria.ComparitiveIterations:
          throw new NotImplementedException();
        default:
          throw new InvalidOperationException("Sequence rule could not evaluate since the criteria were not specified");
      }
    }
  }
}
