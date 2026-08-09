
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.LiquidHandler.Sequences.SequenceEditor.Step_Property_Views;
using System;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class RunProtocolStep : SequenceStep
    {
        private double TimeoutPrivate = 15.0;
        private double SimulationTimeInSecondsPrivate = 10.0;

        public override string Name => "Run Protocol";

        public override string GenericDescription => "Runs the loaded protocol";

        public override string SpecificDescription => this.Name;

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

        public override SequenceStep Clone()
        {
            RunProtocolStep runProtocolStep = new RunProtocolStep();
            runProtocolStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            runProtocolStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            runProtocolStep.InstrumentInstanceName = this.InstrumentInstanceName;
            runProtocolStep.SimulationTimeInSeconds = this.SimulationTimeInSeconds;
            runProtocolStep.TimeoutInMinutes = this.TimeoutInMinutes;
            runProtocolStep.SequenceManager = this.SequenceManager;
            runProtocolStep.IsConditional = this.IsConditional;
            runProtocolStep.Evaluation = this.Evaluation.Clone();
            runProtocolStep.HelpText = this.HelpText;
            return (SequenceStep)runProtocolStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            RunProtocolStepPropertiesView2 propertiesView = new RunProtocolStepPropertiesView2();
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
            if (simulate)
            {
                double simulationTimeInSeconds = this.SimulationTimeInSeconds;
                Clock clock = Clock.Get();
                DateTime dateTime = clock.Now + TimeSpan.FromSeconds(simulationTimeInSeconds);
                while (clock.Now < dateTime && !((Instrument)instrument).StopIsRequested)
                    clock.Delay(200.0);
            }
            else
            {
                InstrumentCommand runProtocolCommand = instrument.GetRunProtocolCommand();
                runProtocolCommand.IgnoreBusy = true;
                ((Command)runProtocolCommand).InputParameters.Get("Timeout (min)").BaseValue = this.TimeoutInMinutes.ToString();
                if (isContinueAfterError)
                    runProtocolCommand.Continue();
                else
                    ((Command)runProtocolCommand).Execute();
            }
        }
    }
}
