
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Scripts;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class RunGBGScriptStep : SequenceStep
    {
        private string ScriptNamePrivate;

        public override string Name => "Run GBG Script";

        public override string GenericDescription => "Runs the specified GBG script before continuing";

        public override string SpecificDescription => this.ScriptName;

        public string ScriptName
        {
            get => this.ScriptNamePrivate;
            set
            {
                if (!(this.ScriptNamePrivate != value))
                    return;
                this.ScriptNamePrivate = value;
                this.OnPropertyChanged(nameof(ScriptName));
                this.OnPropertyChanged("SpecificDescription");
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> Scripts => new ObservableCollection<string>(((IEnumerable<Script>)BootStrapCache.ProgramManager.CurrentProgram.Scripts).Select<Script, string>((Func<Script, string>)(s => s.Name)));

        public override SequenceStep Clone()
        {
            RunGBGScriptStep runGbgScriptStep = new RunGBGScriptStep();
            runGbgScriptStep.ScriptName = this.ScriptName;
            runGbgScriptStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            runGbgScriptStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            runGbgScriptStep.InstrumentInstanceName = this.InstrumentInstanceName;
            runGbgScriptStep.SequenceManager = this.SequenceManager;
            runGbgScriptStep.IsConditional = this.IsConditional;
            runGbgScriptStep.Evaluation = this.Evaluation.Clone();
            runGbgScriptStep.HelpText = this.HelpText;
            return (SequenceStep)runGbgScriptStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            RunGBGScriptStepPropertiesView2 propertiesView = new RunGBGScriptStepPropertiesView2();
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
            (((IEnumerable<Script>)this.ProgramManager.CurrentProgram.Scripts).FirstOrDefault<Script>((Func<Script, bool>)(s => s.Name == this.ScriptName)) ?? throw new InvalidOperationException("Could not find a script called " + this.ScriptName + " to run in sequence " + sequenceName)).Run(currentProgram.Parameters, currentProgram.RuntimeInfo, (object[])null);
            ((IEnumerable<MethodInfo>)typeof(Script).GetMethods()).ToList<MethodInfo>();
        }
    }
}
