using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Xml.Serialization;

namespace BioFoundry.LiquidHandler.Sequences
{
    public class LoadAndRunProtocolStep : SequenceStep
    {
        private string ProtocolNamePrivate;
        private string OutputVariableNamePrivate;
        private double TimeoutPrivate = 15.0;
        private double SimulationTimeInSecondsPrivate = 10.0;

        public override string Name => "Load and Run Protocol";

        public override string GenericDescription => "Loads and runs the specified protocol";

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
            LoadAndRunProtocolStep andRunProtocolStep = new LoadAndRunProtocolStep();
            andRunProtocolStep.ProtocolName = this.ProtocolName;
            andRunProtocolStep.TriggeringInstrumentProcess = this.TriggeringInstrumentProcess;
            andRunProtocolStep.TriggeringPlateProcess = this.TriggeringPlateProcess;
            andRunProtocolStep.InstrumentInstanceName = this.InstrumentInstanceName;
            andRunProtocolStep.TimeoutInMinutes = this.TimeoutInMinutes;
            andRunProtocolStep.SimulationTimeInSeconds = this.SimulationTimeInSeconds;
            andRunProtocolStep.SequenceManager = this.SequenceManager;
            andRunProtocolStep.IsConditional = this.IsConditional;
            andRunProtocolStep.Evaluation = this.Evaluation.Clone();
            andRunProtocolStep.HelpText = this.HelpText;
            return (SequenceStep)andRunProtocolStep;
        }

        public override object GetPropertiesView(SequenceManager sequenceManager)
        {
            this.SequenceManager = sequenceManager;
            LoadAndRunProtocolStepPropertiesView2 propertiesView = new LoadAndRunProtocolStepPropertiesView2();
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
            string str = Variable.ReplaceVariablesInText(this.ProtocolName, (IEnumerable<VariableBase>)this.ProgramManager.CurrentProgram.Variables);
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
                InstrumentCommand runProtocolCommand = instrument.GetLoadAndRunProtocolCommand();
                runProtocolCommand.IgnoreBusy = true;
                SetUseEstimatedProcessTime(runProtocolCommand);
                runProtocolCommand.UseProcessTimeForEstimatedDuration = true;

                ((Command)runProtocolCommand).InputParameters.Get("Protocol Name").BaseValue = str;
                ((Command)runProtocolCommand).InputParameters.Get("Timeout (min)").BaseValue = this.TimeoutInMinutes.ToString();
                if (isContinueAfterError)
                    runProtocolCommand.Continue();
                else
                    ((Command)runProtocolCommand).Execute();
            }
        }
        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = command.GetType().GetProperties().FirstOrDefault((PropertyInfo p) => p.Name == "UseProcessTimeForEstimatedDuration");
            if (propertyInfo != null)
            {
                propertyInfo.SetValue(command, true, null);
            }
        }

        [XmlIgnore]
        public XRelayCommand SelectCtsCommand { get; private set; }

        public LoadAndRunProtocolStep() : base()
        {
            SelectCtsCommand = new XRelayCommand(() =>
            {
                OpenFileDialog openFileDialog2 = new OpenFileDialog
                {
                    Filter = "Cts files (*.cts)|*.cts",
                    CheckFileExists = false,
                    CheckPathExists = false
                };
                bool? flag2 = openFileDialog2.ShowDialog();// (Application.Current.MainWindow); 
                if (flag2.HasValue && flag2.Value)
                {
                    ProtocolName = openFileDialog2.FileName;
                }
            });
        }
    }
}
