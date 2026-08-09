using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class ShufflePlateStep : SequenceStep
    {
        private string StartingNestPrivate;
        private string EndingNestPrivate;

        public override string Name => "Register Plate Move";

        public override string GenericDescription => "Registers that a plate has been moved from one liquid handler nest to another";

        public override string SpecificDescription => "from " + this.StartingNest + " to " + this.EndingNest;

        public string StartingNest
        {
            get => this.StartingNestPrivate;
            set
            {
                if (!(this.StartingNestPrivate != value))
                    return;
                this.StartingNestPrivate = value;
                this.OnPropertyChanged(nameof(StartingNest));
                this.OnPropertyChanged("SpecificDescription");
                this.OnPropertyChanged("DeckView");
            }
        }

        public string EndingNest
        {
            get => this.EndingNestPrivate;
            set
            {
                if (!(this.EndingNestPrivate != value))
                    return;
                this.EndingNestPrivate = value;
                this.OnPropertyChanged(nameof(EndingNest));
                this.OnPropertyChanged("SpecificDescription");
                this.OnPropertyChanged("DeckView");
            }
        }

        public override SequenceStep Clone()
        {
            ShufflePlateStep shufflePlateStep = new ShufflePlateStep();
            shufflePlateStep.StartingNest = this.StartingNest;
            shufflePlateStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            shufflePlateStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            shufflePlateStep.InstrumentInstanceName = this.InstrumentInstanceName;
            shufflePlateStep.EndingNest = this.EndingNest;
            shufflePlateStep.SequenceManager = this.SequenceManager;
            shufflePlateStep.IsConditional = this.IsConditional;
            shufflePlateStep.Evaluation = this.Evaluation.Clone();
            shufflePlateStep.HelpText = this.HelpText;
            return (SequenceStep)shufflePlateStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            ShuffleStepPropertiesView2 propertiesView = new ShuffleStepPropertiesView2();
            propertiesView.DataContext = (object)this;
            return (object)propertiesView;
        }

        public override void UpdateDeckState(DeckState state)
        {
            string startingNest = this.StartingNest;
            string str = state.GetValue(startingNest);
            string endingNest = this.EndingNest;
            state.UpdateValue(startingNest, string.Empty);
            state.UpdateValue(endingNest, str);
        }

        public override void ExecuteStep(
          SequenceManager sequenceManager,
          string sequenceName,
          bool isContinueAfterError,
          bool simulate,
          Program currentProgram,
          SequenceBasedLiquidHandlerInstrument instrument)
        {
            if (isContinueAfterError)
                return;
            Thread.Sleep(1000);
            string startVariableName = "Plate On " + this.InstrumentInstanceName + " " + this.StartingNest;
            string endVariableName = "Plate On " + this.InstrumentInstanceName + " " + this.EndingNest;
            VariableBase variableBase1 = ((IEnumerable<VariableBase>)currentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == startVariableName));
            if (variableBase1 == null)
                throw new InvalidOperationException("Shuffle failed. Could not find the starting nest variable '" + startVariableName + "'");
            VariableBase variableBase2 = ((IEnumerable<VariableBase>)currentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == endVariableName));
            string str = variableBase1 != null ? variableBase1.BaseValue : throw new InvalidOperationException("Shuffle failed. Could not find the ending nest variable '" + endVariableName + "'");
            variableBase2.BaseValue = str;
            variableBase1.BaseValue = string.Empty;
        }
    }
}
