
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.LiquidHandler.Sequences.SequenceEditor.Step_Property_Views;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class LoadProtocolStep : SequenceStep
    {
        private string ProtocolNamePrivate;

        public override string Name => "Load Protocol";

        public override string GenericDescription => "Loads the specified protocol";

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

        [XmlIgnore]
        public ObservableCollection<string> ProtocolNames => this.ProgramManager.CurrentProgram != null ? (ObservableCollection<string>)this.ProgramManager.CurrentProgram.VariableInsertionNames : new ObservableCollection<string>();

        [XmlIgnore]
        public ObservableCollection<string> StringVariableInsertionNames => this.ProgramManager.CurrentProgram != null ? this.ProgramManager.CurrentProgram.StringVariableInsertionNames : new ObservableCollection<string>();

        [XmlIgnore]
        public ObservableCollection<string> StringVariableNames => this.ProgramManager.CurrentProgram != null ? this.ProgramManager.CurrentProgram.StringVariableNames : new ObservableCollection<string>();

        public override SequenceStep Clone()
        {
            LoadProtocolStep loadProtocolStep = new LoadProtocolStep();
            loadProtocolStep.ProtocolName = this.ProtocolName;
            loadProtocolStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            loadProtocolStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            loadProtocolStep.InstrumentInstanceName = this.InstrumentInstanceName;
            loadProtocolStep.SequenceManager = this.SequenceManager;
            loadProtocolStep.IsConditional = this.IsConditional;
            loadProtocolStep.Evaluation = this.Evaluation.Clone();
            loadProtocolStep.HelpText = this.HelpText;
            return (SequenceStep)loadProtocolStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            LoadProtocolStepPropertiesView2 propertiesView = new LoadProtocolStepPropertiesView2();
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
            if (isContinueAfterError)
                return;
            string str = Variable.ReplaceVariablesInText(this.ProtocolName, (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
            if (simulate)
                return;
            InstrumentCommand loadProtocolCommand = instrument.GetLoadProtocolCommand();
            loadProtocolCommand.IgnoreBusy = true;
            ((Command)loadProtocolCommand).InputParameters.Get("Protocol Name").BaseValue = str;
            ((Command)loadProtocolCommand).Execute();
        }
    }
}
