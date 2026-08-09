using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class SetVariablesStep : SequenceStep
    {
        private string VariablesToSetPrivate;
        private VariableBase SelectedVariablePrivate;

        public override string Name => "Set Variables";

        public override string GenericDescription => "Sets a group of variables using a comma separated list of 'key=value' pairs";

        public override string SpecificDescription => string.Empty;

        public string VariablesToSet
        {
            get => this.VariablesToSetPrivate;
            set
            {
                if (!(this.VariablesToSetPrivate != value))
                    return;
                this.VariablesToSetPrivate = value;
                this.OnPropertyChanged(nameof(VariablesToSet));
            }
        }

        [XmlIgnore]
        public ObservableCollection<VariableBase> Variables => BootStrapCache.ProgramManager.CurrentProgram.Variables;

        [XmlIgnore]
        public VariableBase SelectedVariable
        {
            get
            {
                if (this.SelectedVariablePrivate == null && this.Variables != null)
                    this.SelectedVariablePrivate = ((IEnumerable<VariableBase>)this.Variables).FirstOrDefault<VariableBase>();
                return this.SelectedVariablePrivate;
            }
            set
            {
                if (this.SelectedVariablePrivate == value)
                    return;
                this.SelectedVariablePrivate = value;
                this.OnPropertyChanged(nameof(SelectedVariable));
            }
        }

        [XmlIgnore]
        public DelegateCommand<object> AddVariable { get; set; }

        public SetVariablesStep() => this.AddVariable = new DelegateCommand<object>((Action<object>)(o =>
        {
            if (this.SelectedVariable == null)
                return;
            this.VariablesToSet = this.VariablesToSet + "{" + this.SelectedVariable.Name + "}";
        }));

        public override SequenceStep Clone()
        {
            SetVariablesStep setVariablesStep = new SetVariablesStep();
            setVariablesStep.VariablesToSet = this.VariablesToSet;
            setVariablesStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            setVariablesStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            setVariablesStep.InstrumentInstanceName = this.InstrumentInstanceName;
            setVariablesStep.SequenceManager = this.SequenceManager;
            setVariablesStep.IsConditional = this.IsConditional;
            setVariablesStep.Evaluation = this.Evaluation.Clone();
            setVariablesStep.HelpText = this.HelpText;
            return (SequenceStep)setVariablesStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            SetVariablesParametersView2 propertiesView = new SetVariablesParametersView2();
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
            string str = Variable.ReplaceVariablesInText(this.VariablesToSet, (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
            if (simulate)
                return;
            InstrumentCommand variablesCommand = instrument.GetSetVariablesCommand();
            variablesCommand.IgnoreBusy = true;
            ((Command)variablesCommand).InputParameters.Get("Variables and Values").BaseValue = str;
            ((Command)variablesCommand).Execute();
        }
    }
}
