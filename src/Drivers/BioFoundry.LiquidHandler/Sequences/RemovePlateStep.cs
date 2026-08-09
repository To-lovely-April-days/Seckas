
using BioFoundry.ApplicationManager.Validates;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class RemovePlateStep : MoveStep
    {
        private bool RemoveIfPresentPrivate;

        public override string Name => "Unload Plate";

        public override string GenericDescription => "Unloads a plate from the specified nest";

        public override string SpecificDescription => this.TriggeringPlateProcess + " process from " + this.Position;

        public override string GetArmSequenceFromSetPosition() => "Get Plate From " + this.InstrumentInstanceName + " " + this.Position;

        public bool RemoveIfPresent
        {
            get => this.RemoveIfPresentPrivate;
            set
            {
                if (this.RemoveIfPresentPrivate == value)
                    return;
                this.RemoveIfPresentPrivate = value;
                this.OnPropertyChanged(nameof(RemoveIfPresent));
            }
        }

        public override SequenceStep Clone()
        {
            RemovePlateStep removePlateStep = new RemovePlateStep();
            removePlateStep.Position = this.Position;
            removePlateStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            removePlateStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            removePlateStep.InstrumentInstanceName = this.InstrumentInstanceName;
            removePlateStep.SequenceManager = this.SequenceManager;
            removePlateStep.IsConditional = this.IsConditional;
            removePlateStep.Evaluation = this.Evaluation.Clone();
            removePlateStep.HelpText = this.HelpText;
            return (SequenceStep)removePlateStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            RemovePlateStepPropertiesView2 propertiesView = new RemovePlateStepPropertiesView2();
            propertiesView.DataContext = (object)this;
            return (object)propertiesView;
        }

        public override bool ShouldExecute()
        {
            if (!this.IsConditional)
                return true;
            if (!this.RemoveIfPresent)
                return ((Evaluation)this.Evaluation).Evaluate(this.ProgramManager.CurrentProgram.Parameters);
            return !string.IsNullOrWhiteSpace(this.GetNestVariableValue());
        }

        public override void UpdateDeckState(DeckState state)
        {
            string position = this.Position;
            string empty = string.Empty;
            state.UpdateValue(position, empty);
        }
    }
}
