
using BioFoundry.ApplicationManager.Programes;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class MoveProtocolStep : SequenceStep
    {
        private string ProtocolNamePrivate;
        private string OutputVariableNamePrivate;
        private double TimeoutPrivate = 15.0;
        private double SimulationTimeInSecondsPrivate = 10.0;

        public override string Name => "Move Protocol";

        public override string GenericDescription => "Runs the move protocol";

        public override string SpecificDescription => this.ProtocolName;

        public string ProtocolName
        {
            get => this.ProtocolNamePrivate;
            set
            {
                if (!(this.ProtocolNamePrivate != value))
                    return;
                this.ProtocolNamePrivate = value;
                this.OnPropertyChanged(nameof(ProtocolName));
                this.OnPropertyChanged("SpecificDescription");
            }
        }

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

        [XmlIgnore]
        public ObservableCollection<string> ProtocolNames => this.ProgramManager.CurrentProgram != null ? (ObservableCollection<string>)this.ProgramManager.CurrentProgram.VariableInsertionNames : new ObservableCollection<string>();

        [XmlIgnore]
        public ObservableCollection<string> StringVariableInsertionNames => this.ProgramManager.CurrentProgram != null ? this.ProgramManager.CurrentProgram.StringVariableInsertionNames : new ObservableCollection<string>();

        [XmlIgnore]
        public ObservableCollection<string> StringVariableNames => this.ProgramManager.CurrentProgram != null ? this.ProgramManager.CurrentProgram.StringVariableNames : new ObservableCollection<string>();

        public override SequenceStep Clone()
        {
            MoveProtocolStep moveProtocolStep = new MoveProtocolStep();
            moveProtocolStep.ProtocolName = this.ProtocolName;
            moveProtocolStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            moveProtocolStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            moveProtocolStep.InstrumentInstanceName = this.InstrumentInstanceName;
            moveProtocolStep.TimeoutInMinutes = this.TimeoutInMinutes;
            moveProtocolStep.SimulationTimeInSeconds = this.SimulationTimeInSeconds;
            moveProtocolStep.SequenceManager = this.SequenceManager;
            moveProtocolStep.IsConditional = this.IsConditional;
            moveProtocolStep.Evaluation = this.Evaluation.Clone();
            moveProtocolStep.HelpText = this.HelpText;
            return (SequenceStep)moveProtocolStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            MoveProtocolStepPropertiesView propertiesView = new MoveProtocolStepPropertiesView();
            propertiesView.DataContext = (object)this;
            return (object)propertiesView;
        }

        public override void ExecuteStep(
          SequenceManager sequenceManager,
          string sequenceName,
          bool isContinueAfterError,
          bool simulate,
          Program currentProgram,
          SequenceBasedLiquidHandlerInstrument instrument)
        {
        }
    }
}
