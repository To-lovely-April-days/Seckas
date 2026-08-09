 
namespace BioFoundry.LiquidHandler.Sequences
{
  public class AddPlateStep : MoveStep
  {
    public override string Name => "Load Plate";

    public override string GenericDescription => "Loads a plate on the specified nest";

    public override string SpecificDescription => this.TriggeringPlateProcess + " process to " + this.Position;

    public override string GetArmSequenceFromSetPosition() => "Put Plate On " + this.InstrumentInstanceName + " " + this.Position;

    public override SequenceStep Clone()
    {
      AddPlateStep addPlateStep = new AddPlateStep();
      addPlateStep.Position = this.Position;
      addPlateStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
      addPlateStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
      addPlateStep.InstrumentInstanceName = this.InstrumentInstanceName;
      addPlateStep.SequenceManager = this.SequenceManager;
      addPlateStep.IsConditional = this.IsConditional;
      addPlateStep.Evaluation = this.Evaluation.Clone();
      addPlateStep.HelpText = this.HelpText;
      return (SequenceStep) addPlateStep;
    }

    public override object GetPropertiesView(SequenceManager sequenceManager)
    {
      this.SequenceManager = sequenceManager;
      MovePlateStepPropertiesView2 propertiesView = new MovePlateStepPropertiesView2();
      propertiesView.DataContext = (object) this;
      return (object) propertiesView;
    }

    public override void UpdateDeckState(DeckState state)
    {
      string position = this.Position;
      string triggeringPlateProcess = this.TriggeringPlateProcess;
      state.UpdateValue(position, triggeringPlateProcess ?? "?");
    }
  }
}
