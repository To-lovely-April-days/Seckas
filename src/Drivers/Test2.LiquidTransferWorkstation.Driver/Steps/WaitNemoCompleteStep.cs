using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.LiquidHandler;
using BioFoundry.LiquidHandler.Sequences;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Test2.LiquidTransferWorkstation.Driver.Steps
{
    public class WaitNemoCompleteStep : SequenceStep
    {
        private string OutputVariableNamePrivate;
        private double TimeoutPrivate = 15.0;
        private double SimulationTimeInSecondsPrivate = 10.0;
        private string StartingNestPrivate;
        private string EndingNestPrivate;

        public override string Name => "Execute Move Protocol";

        public override string GenericDescription => "Runs the move protocol";

        public override string SpecificDescription => " from " + this.StartingNest + " to " + this.EndingNest;

        public string OutputVariableName
        {
            get => this.OutputVariableNamePrivate;
            set
            {
                if (!(this.OutputVariableNamePrivate != value))
                    return;
                this.OutputVariableNamePrivate = value;
                this.OnPropertyChanged(nameof(OutputVariableName));
            }
        }

        public double TimeoutInMinutes
        {
            get => this.TimeoutPrivate;
            set
            {
                if (this.TimeoutPrivate == value)
                    return;
                this.TimeoutPrivate = value;
                this.OnPropertyChanged("Timeout");
            }
        }

        public double SimulationTimeInSeconds
        {
            get => this.SimulationTimeInSecondsPrivate;
            set
            {
                if (this.SimulationTimeInSecondsPrivate == value)
                    return;
                this.SimulationTimeInSecondsPrivate = value;
                this.OnPropertyChanged(nameof(SimulationTimeInSeconds));
            }
        }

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

        [XmlIgnore]
        public ObservableCollection<string> ProtocolNames => this.ProgramManager.CurrentProgram != null ? (ObservableCollection<string>)this.ProgramManager.CurrentProgram.VariableInsertionNames : new ObservableCollection<string>();

        [XmlIgnore]
        public ObservableCollection<string> StringVariableInsertionNames => this.ProgramManager.CurrentProgram != null ? this.ProgramManager.CurrentProgram.StringVariableInsertionNames : new ObservableCollection<string>();

        [XmlIgnore]
        public ObservableCollection<string> StringVariableNames => this.ProgramManager.CurrentProgram != null ? this.ProgramManager.CurrentProgram.StringVariableNames : new ObservableCollection<string>();

        public override SequenceStep Clone()
        {
            WaitNemoCompleteStep moveProtocolStep = new WaitNemoCompleteStep();
            moveProtocolStep.StartingNest = this.StartingNest;
            moveProtocolStep.EndingNest = this.EndingNest;
            moveProtocolStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            moveProtocolStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            moveProtocolStep.InstrumentInstanceName = this.InstrumentInstanceName;
            moveProtocolStep.TimeoutInMinutes = this.TimeoutInMinutes;
            moveProtocolStep.SimulationTimeInSeconds = this.SimulationTimeInSeconds;
            moveProtocolStep.SequenceManager = this.SequenceManager;
            moveProtocolStep.IsConditional = this.IsConditional;
            moveProtocolStep.Evaluation = EvaluationExtension.Clone(this.Evaluation);
            moveProtocolStep.HelpText = this.HelpText;
            return (SequenceStep)moveProtocolStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            WaitNemoCompleteStepPropertiesView propertiesView = new WaitNemoCompleteStepPropertiesView();
            propertiesView.DataContext = (object)this;
            return (object)propertiesView;
        }

        public virtual void ExecuteStep(
          SequenceManager sequenceManager,
          string sequenceName,
          bool isContinueAfterError,
          bool simulate,
          Program currentProgram,
          SequenceBasedLiquidHandlerInstrument instrument)
        {
            string str1 = Variable.ReplaceVariablesInText(this.StartingNest, (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
            string str2 = Variable.ReplaceVariablesInText(this.EndingNest, (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
            if (simulate)
            {
                double simulationTimeInSeconds = this.SimulationTimeInSeconds;
                Clock clock = Clock.Get();
                DateTime dateTime = clock.Now + TimeSpan.FromSeconds(simulationTimeInSeconds);
                while (clock.Now < dateTime && !((Instrument)instrument).StopIsRequested)
                    clock.Delay(200.0);
                this.MoveBarcode(currentProgram);
            }
            else
            {
                InstrumentCommand moveProtocolCommand = (instrument as Test2LiquidInstrument).GetWaitNemoCompleteCommand();
                moveProtocolCommand.IgnoreBusy = true;
                ((Command)moveProtocolCommand).InputParameters.Get("Starting Nest").BaseValue = str1;
                ((Command)moveProtocolCommand).InputParameters.Get("Ending Nest").BaseValue = str2;
                ((Command)moveProtocolCommand).InputParameters.Get("Timeout (min)").BaseValue = this.TimeoutInMinutes.ToString();
                if (isContinueAfterError)
                    moveProtocolCommand.Continue();
                else
                    ((Command)moveProtocolCommand).Execute();
                this.MoveBarcode(currentProgram);
            }
        }

        public override void OnSkip()
        {
            this.MoveBarcode(this.ProgramManager.CurrentProgram);
            base.OnSkip();
        }

        private void MoveBarcode(Program currentProgram)
        {
            string str1 = Variable.ReplaceVariablesInText(this.StartingNest, (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
            string str2 = Variable.ReplaceVariablesInText(this.EndingNest, (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
            string startVariableName = "Plate On " + this.InstrumentInstanceName + " " + str1;
            string endVariableName = "Plate On " + this.InstrumentInstanceName + " " + str2;
            VariableBase variableBase1 = ((IEnumerable<VariableBase>)currentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == startVariableName));
            if (variableBase1 == null)
                throw new InvalidOperationException("Shuffle failed. Could not find the starting nest variable '" + startVariableName + "'");
            VariableBase variableBase2 = ((IEnumerable<VariableBase>)currentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == endVariableName));
            string str3 = variableBase1 != null ? variableBase1.BaseValue : throw new InvalidOperationException("Shuffle failed. Could not find the ending nest variable '" + endVariableName + "'");
            variableBase2.BaseValue = str3;
            variableBase1.BaseValue = string.Empty;
        }

        public override void UpdateDeckState(DeckState state)
        {
            string startingNest = this.StartingNest;
            string str = state.GetValue(startingNest);
            string endingNest = this.EndingNest;
            state.UpdateValue(startingNest, string.Empty);
            state.UpdateValue(endingNest, str);
        }
    }
}
