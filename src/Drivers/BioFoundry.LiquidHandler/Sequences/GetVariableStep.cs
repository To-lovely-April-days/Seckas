
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.LiquidHandler.Sequences.SequenceEditor.Step_Property_Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class GetVariableStep : SequenceStep
    {
        private string VariableToGetPrivate;
        private string GBGVariableToApplyValueToPrivate;

        public override string Name => "Get Variable";

        public override string GenericDescription => "Gets a variable value from the liquid handler";

        public override string SpecificDescription => string.Empty;

        public string VariableToGet
        {
            get => this.VariableToGetPrivate;
            set
            {
                if (!(this.VariableToGetPrivate != value))
                    return;
                this.VariableToGetPrivate = value;
                this.OnPropertyChanged(nameof(VariableToGet));
            }
        }

        public string GBGVariableToApplyValueTo
        {
            get => this.GBGVariableToApplyValueToPrivate;
            set
            {
                if (!(this.GBGVariableToApplyValueToPrivate != value))
                    return;
                this.GBGVariableToApplyValueToPrivate = value;
                this.OnPropertyChanged(nameof(GBGVariableToApplyValueTo));
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> Variables => this.ProgramManager == null || this.ProgramManager.CurrentProgram == null ? new ObservableCollection<string>() : this.ProgramManager.CurrentProgram.StringVariableInsertionNames;

        public override SequenceStep Clone()
        {
            GetVariableStep getVariableStep = new GetVariableStep();
            getVariableStep.VariableToGet = this.VariableToGet;
            getVariableStep.GBGVariableToApplyValueTo = this.GBGVariableToApplyValueTo;
            getVariableStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            getVariableStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            getVariableStep.InstrumentInstanceName = this.InstrumentInstanceName;
            getVariableStep.SequenceManager = this.SequenceManager;
            getVariableStep.IsConditional = this.IsConditional;
            getVariableStep.Evaluation = this.Evaluation.Clone();
            getVariableStep.HelpText = this.HelpText;
            return (SequenceStep)getVariableStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            GetVariableParametersView2 propertiesView = new GetVariableParametersView2();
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
            if (isContinueAfterError || simulate)
                return;
            string variable = instrument.Driver.GetVariables(new List<string>()
      {
        this.VariableToGet
      })[this.VariableToGet];
            VariableBase variableBase = ((IEnumerable<VariableBase>)BootStrapCache.ProgramManager.CurrentProgram.Variables).FirstOrDefault<VariableBase>((Func<VariableBase, bool>)(v => v.Name == this.GBGVariableToApplyValueTo || v.InsertionName == this.GBGVariableToApplyValueTo));
            if (variableBase == null)
                throw new InvalidOperationException("Get Variable Step was unable to find a GBG variable named '" + this.GBGVariableToApplyValueTo + "'");
            variableBase.BaseValue = variable;
        }
    }
}
