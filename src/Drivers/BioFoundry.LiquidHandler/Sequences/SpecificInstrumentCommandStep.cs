
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.LiquidHandler.Sequences.SequenceEditor.Step_Property_Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class SpecificInstrumentCommandStep : SequenceStep
    {
        private Visibility SimulationTimeVisibilityPrivate;
        private double SimulationTimeInSecondsPrivate;
        private string CommandNamePrivate;
        private Parameters InputParametersPrivate;
        private Parameters OutputParametersPrivate;
        private bool HasBeenInitialized;

        public override string Name => this.CommandName;

        public override string GenericDescription => this.Description ?? this.CommandName;

        public override string SpecificDescription => this.Description ?? this.CommandName;

        public string Description { get; set; }

        public Visibility SimulationTimeVisibility
        {
            get => this.SimulationTimeVisibilityPrivate;
            set
            {
                if (this.SimulationTimeVisibilityPrivate == value)
                    return;
                this.SimulationTimeVisibilityPrivate = value;
                this.OnPropertyChanged(nameof(SimulationTimeVisibility));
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
        public object CommandPropertiesView => this.GetCommandPropertiesView();

        public string CommandName
        {
            get => this.CommandNamePrivate;
            set
            {
                if (!(this.CommandNamePrivate != value))
                    return;
                string commandNamePrivate = this.CommandNamePrivate;
                this.CommandNamePrivate = value;
                this.OnPropertyChanged(nameof(CommandName));
                this.OnCommandChanged(commandNamePrivate);
                this.OnPropertyChanged("SpecificDescription");
            }
        }

        public Parameters InputParameters
        {
            get => this.InputParametersPrivate;
            set
            {
                if (this.InputParametersPrivate == value)
                    return;
                this.InputParametersPrivate = value;
                this.OnPropertyChanged(nameof(InputParameters));
            }
        }

        public Parameters OutputParameters
        {
            get => this.OutputParametersPrivate;
            set
            {
                if (this.OutputParametersPrivate == value)
                    return;
                this.OutputParametersPrivate = value;
                this.OnPropertyChanged(nameof(OutputParameters));
            }
        }

        public override SequenceStep CreateNew()
        {
            SequenceStep instance = (SequenceStep)Activator.CreateInstance(((object)this).GetType());
            instance.HelpText = this.HelpText;
            instance.InstrumentInstanceName = this.InstrumentInstanceName;
            (instance as SpecificInstrumentCommandStep).CommandName = this.CommandName;
            (instance as SpecificInstrumentCommandStep).Description = this.Description;
            (instance as SpecificInstrumentCommandStep).SimulationTimeVisibility = this.SimulationTimeVisibility;
            return instance;
        }

        public override void Initialize(SequenceManager sequenceManager)
        {
            base.Initialize(sequenceManager);
            this.HasBeenInitialized = true;
            this.OnCommandChanged(string.Empty);
        }

        public override SequenceStep Clone()
        {
            SpecificInstrumentCommandStep instrumentCommandStep = new SpecificInstrumentCommandStep();
            instrumentCommandStep.InstrumentInstanceName = this.InstrumentInstanceName;
            instrumentCommandStep.CommandName = this.CommandName;
            instrumentCommandStep.InputParameters = this.InputParameters.Clone();
            instrumentCommandStep.OutputParameters = this.OutputParameters.Clone();
            instrumentCommandStep.SimulationTimeInSeconds = this.SimulationTimeInSeconds;
            instrumentCommandStep.SequenceManager = this.SequenceManager;
            instrumentCommandStep.IsConditional = this.IsConditional;
            instrumentCommandStep.Evaluation = this.Evaluation.Clone();
            instrumentCommandStep.HelpText = this.HelpText;
            instrumentCommandStep.SimulationTimeVisibility = this.SimulationTimeVisibility;
            return (SequenceStep)instrumentCommandStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            SpecificInstrumentCommandStepPropertiesView2 propertiesView = new SpecificInstrumentCommandStepPropertiesView2();
            propertiesView.DataContext = (object)this;
            return (object)propertiesView;
        }

        private InstrumentCommand GetCommand()
        {
            Instrument instrument = ((IEnumerable<Instrument>)this.ProgramManager.CurrentProgram.Instruments).FirstOrDefault<Instrument>((Func<Instrument, bool>)(i => i.InstanceName == this.InstrumentInstanceName));
            return instrument == null ? (InstrumentCommand)null : instrument.Commands.FirstOrDefault<InstrumentCommand>((Func<InstrumentCommand, bool>)(c => ((Command)c).Name == this.CommandName));
        }

        private void OnCommandChanged(string oldValue)
        {
            if (!this.HasBeenInitialized)
                return;
            InstrumentCommand command = this.GetCommand();
            if (command == null)
            {
                this.InputParameters = (Parameters)null;
                this.OutputParameters = (Parameters)null;
            }
            else
            {
                if (this.InputParameters != null && !((IEnumerable<VariableBase>)this.InputParameters.Variables).Select<VariableBase, string>((Func<VariableBase, string>)(v => v.Name)).SequenceEqual<string>(((IEnumerable<VariableBase>)((Command)command).InputParameters.Variables).Select<VariableBase, string>((Func<VariableBase, string>)(v => v.Name))))
                {
                    this.InputParameters = ((Command)command).InputParameters.Clone();
                    this.OutputParameters = ((Command)command).OutputParameters.Clone();
                }
                if (this.InputParameters == null)
                    this.InputParameters = ((Command)command).InputParameters.Clone();
                if (this.OutputParameters == null)
                    this.OutputParameters = ((Command)command).OutputParameters.Clone();
                this.OnPropertyChanged("CommandPropertiesView");
                this.OnPropertyChanged("DeckView");
            }
        }

        private List<string> GetCommands()
        {
            Instrument instrument = ((IEnumerable<Instrument>)this.ProgramManager.CurrentProgram.Instruments).FirstOrDefault<Instrument>((Func<Instrument, bool>)(i => i.InstanceName == this.InstrumentInstanceName));
            return instrument == null ? new List<string>() : instrument.Commands.Select<InstrumentCommand, string>((Func<InstrumentCommand, string>)(c => ((Command)c).Name)).ToList<string>();
        }

        private object GetCommandPropertiesView()
        {
            InstrumentCommand command = this.GetCommand();
            if (command == null)
                return (object)null;
            InstrumentCommand newInstance = ((Command)command).CreateNewInstance() as InstrumentCommand;
            ((Command)newInstance).InputParameters = this.InputParameters;
            ((Command)newInstance).OutputParameters = this.OutputParameters;
            DefaultCommandPropertiesView commandPropertiesView = new DefaultCommandPropertiesView();
            ((FrameworkElement)commandPropertiesView).DataContext = (object)newInstance;
            return (object)commandPropertiesView;
        }

        public override void ExecuteStep(
          SequenceManager sequenceManager,
          string sequenceName,
          bool isContinueAfterError,
          bool simulate,
          Program currentProgram,
          SequenceBasedLiquidHandlerInstrument instrument)
        {
            InstrumentCommand command = this.GetCommand();
            command.IgnoreBusy = true;
            if (command == null)
                throw new InvalidOperationException("Can not find command to execute in sequence");
            if (simulate)
            {
                InstrumentCommand newInstance = ((Command)command).CreateNewInstance() as InstrumentCommand;
                ((Command)newInstance).InputParameters = this.InputParameters;
                ((Command)newInstance).OutputParameters = this.OutputParameters;
                ((Command)newInstance).EstimatedCommandDuration = TimeSpan.FromSeconds(this.SimulationTimeInSeconds);
                ((Command)newInstance).UseProcessTimeForEstimatedDuration = false;
                ((Command)newInstance).SimulateExecution();
            }
            else if (isContinueAfterError && command.ContinueAction != null)
            {
                InstrumentCommand newInstance = ((Command)command).CreateNewInstance() as InstrumentCommand;
                ((Command)newInstance).InputParameters = this.InputParameters;
                ((Command)newInstance).OutputParameters = this.OutputParameters;
                newInstance.Continue();
            }
            else
            {
                InstrumentCommand newInstance = ((Command)command).CreateNewInstance() as InstrumentCommand;
                ((Command)newInstance).InputParameters = this.InputParameters;
                ((Command)newInstance).OutputParameters = this.OutputParameters;
                ((Command)newInstance).Execute();
            }
        }
    }
}
