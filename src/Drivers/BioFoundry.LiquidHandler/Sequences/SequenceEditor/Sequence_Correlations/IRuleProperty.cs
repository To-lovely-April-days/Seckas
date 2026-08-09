 
namespace BioFoundry.LiquidHandler.Sequences.SequenceEditor.Sequence_Correlations
{
  internal interface IRuleProperty
  {
    SequenceManager SequenceManager { get; set; }

    bool IsRuleMet(CorrelationRule rule);

    void Initialize(SequenceManager sequenceManager);
  }
}
