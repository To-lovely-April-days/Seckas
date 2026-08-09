using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class SetGBGVariableStep : SequenceStep
    {
        private string _variableName;
        private string _newValue;

        public override string Name => "Set GBG Variable";

        public override string GenericDescription => "Set the value of a GBG variable";

        public override string SpecificDescription => "set '" + this.VariableName + "' to '" + this.NewValue + "'";

        public string VariableName
        {
            get => this._variableName;
            set
            {
                if (!(this._variableName != value))
                    return;
                this._variableName = value;
                this.OnPropertyChanged(nameof(VariableName));
                this.OnPropertyChanged("SpecificDescription");
            }
        }

        public string NewValue
        {
            get => this._newValue;
            set
            {
                if (!(this._newValue != value))
                    return;
                this._newValue = value;
                this.OnPropertyChanged(nameof(NewValue));
                this.OnPropertyChanged("SpecificDescription");
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> Variables => new ObservableCollection<string>(((IEnumerable<VariableBase>)BootStrapCache.ProgramManager.CurrentProgram.Variables).Select<VariableBase, string>((Func<VariableBase, string>)(v => v.Name)));

        public override SequenceStep Clone()
        {
            SetGBGVariableStep setGbgVariableStep = new SetGBGVariableStep();
            setGbgVariableStep.VariableName = this.VariableName;
            setGbgVariableStep.NewValue = this.NewValue;
            setGbgVariableStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            setGbgVariableStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            setGbgVariableStep.InstrumentInstanceName = this.InstrumentInstanceName;
            setGbgVariableStep.SequenceManager = this.SequenceManager;
            setGbgVariableStep.IsConditional = this.IsConditional;
            setGbgVariableStep.Evaluation = this.Evaluation.Clone();
            setGbgVariableStep.HelpText = this.HelpText;
            return (SequenceStep)setGbgVariableStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            SetGBGVariableStepPropertiesView2 propertiesView = new SetGBGVariableStepPropertiesView2();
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
            VariableBase variableBase = ((IEnumerable<VariableBase>)currentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == this._variableName));
            if (variableBase == null)
                throw new InvalidOperationException("Set GBG variable failed. Could not find the variable '" + this._variableName + "'");
            variableBase.BaseValue = Variable.ReplaceVariablesInText(this._newValue, (IEnumerable<VariableBase>)currentProgram.Variables);
        }
    }
}
