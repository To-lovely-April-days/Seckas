using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Simulations;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Commands
{  
    [Serializable]
    [XmlInclude(typeof(InstrumentCommand))]
    [XmlInclude(typeof(ExternalInstrumentCommand))]
    public class Command : INotifyPropertyChanged, IValidatable
    {
        private bool SkipLoggingPrivate;

        private Clock ClockPrivate;

        private string InfoPrivate;

        private bool IsDisabledPrivate;

        private bool IsAsyncronousPrivate;

        private bool HaltOnErrorPrivate;

        private bool MapErrorToVariablePrivate;

        private string MapErrorToVariableNamePrivate;

        private bool RunScriptOnErrorPrivate;

        private string ScriptToRunOnErrorPrivate;

        private string ScriptToRunOnCompletePrivate;

        private bool RunScriptOnCompletePrivate;

        private string BackgroundImageLocationPrivate = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/Transparent12x12.png";

        private bool UseProcessTimeForEstimatedDurationPrivate;

        private TimeSpan EstimatedCommandDurationPrivate;

        private bool AllowErrorSimulationPrivate;

        private bool SimulateErrorPrivate;

        private string SimulatedErrorTextPrivate;

        private ObservableCollection<string> SimulatableErrorTextsPrivate;

        private Parameters InputParametersPrivate;

        private Parameters OutputParametersPrivate;

        private bool HasBreakPointSetPrivate;

        [XmlIgnore]
        public bool SkipLogging
        {
            get
            {
                return SkipLoggingPrivate;
            }
            set
            {
                if (SkipLoggingPrivate != value)
                {
                    SkipLoggingPrivate = value;
                }
            }
        }

        [XmlIgnore]
        protected Clock Clock
        {
            get
            {
                if (ClockPrivate == null)
                {
                    ClockPrivate = BootStrapper.GetInstance<Clock>();
                }
                return ClockPrivate;
            }
        }

        [XmlAttribute]
        public string Guid { get; set; }

        [XmlIgnore]
        public string Description => ToString();

        [XmlIgnore]
        public string Info
        {
            get
            {
                return InfoPrivate;
            }
            set
            {
                if (InfoPrivate != value)
                {
                    InfoPrivate = value;
                    OnPropertyChanged("Info");
                }
            }
        }

        [XmlAttribute]
        public bool IsDisabled
        {
            get
            {
                return IsDisabledPrivate;
            }
            set
            {
                if (IsDisabledPrivate != value)
                {
                    IsDisabledPrivate = value;
                    OnPropertyChanged("IsDisabled");
                }
            }
        }

        [XmlAttribute]
        public bool IsAsyncronous
        {
            get
            {
                return IsAsyncronousPrivate;
            }
            set
            {
                if (IsAsyncronousPrivate != value)
                {
                    LogChange("Is Async", IsAsyncronousPrivate, value);
                    IsAsyncronousPrivate = value;
                    OnPropertyChanged("IsAsyncronous");
                }
            }
        }

        [XmlAttribute]
        public bool HaltOnError
        {
            get
            {
                return HaltOnErrorPrivate;
            }
            set
            {
                if (HaltOnErrorPrivate != value)
                {
                    LogChange("Halt on Error", HaltOnErrorPrivate, value);
                    HaltOnErrorPrivate = value;
                    OnPropertyChanged("HaltOnError");
                }
            }
        }

        [XmlAttribute]
        public bool MapErrorToVariable
        {
            get
            {
                return MapErrorToVariablePrivate;
            }
            set
            {
                if (MapErrorToVariablePrivate != value)
                {
                    LogChange("Map Error To Variable", MapErrorToVariableNamePrivate, value);
                    MapErrorToVariablePrivate = value;
                    OnPropertyChanged("MapErrorToVariable");
                }
            }
        }

        [XmlAttribute]
        public string MapErrorToVariableName
        {
            get
            {
                return MapErrorToVariableNamePrivate;
            }
            set
            {
                if (MapErrorToVariableNamePrivate != value)
                {
                    LogChange("Map Error To Variable Name", MapErrorToVariableNamePrivate, value);
                    MapErrorToVariableNamePrivate = value;
                    OnPropertyChanged("MapErrorToVariableName");
                }
            }
        }

        [XmlAttribute]
        public bool RunScriptOnError
        {
            get
            {
                return RunScriptOnErrorPrivate;
            }
            set
            {
                if (RunScriptOnErrorPrivate != value)
                {
                    LogChange("Run Script On Error", RunScriptOnErrorPrivate, value);
                    RunScriptOnErrorPrivate = value;
                    OnPropertyChanged("RunScriptOnError");
                }
            }
        }

        [XmlAttribute]
        public string ScriptToRunOnError
        {
            get
            {
                return ScriptToRunOnErrorPrivate;
            }
            set
            {
                if (ScriptToRunOnErrorPrivate != value)
                {
                    LogChange("Script To Run On Error", ScriptToRunOnErrorPrivate, value);
                    ScriptToRunOnErrorPrivate = value;
                    OnPropertyChanged("ScriptToRunOnError");
                }
            }
        }

        [XmlAttribute]
        public string ScriptToRunOnComplete
        {
            get
            {
                return ScriptToRunOnCompletePrivate;
            }
            set
            {
                if (ScriptToRunOnCompletePrivate != value)
                {
                    LogChange("Script To Run On Complete", ScriptToRunOnCompletePrivate, value);
                    ScriptToRunOnCompletePrivate = value;
                    OnPropertyChanged("ScriptToRunOnComplete");
                }
            }
        }

        [XmlAttribute]
        public bool RunScriptOnComplete
        {
            get
            {
                return RunScriptOnCompletePrivate;
            }
            set
            {
                if (RunScriptOnCompletePrivate != value)
                {
                    LogChange("Run Script On Complete", RunScriptOnCompletePrivate, value);
                    RunScriptOnCompletePrivate = value;
                    OnPropertyChanged("RunScriptOnComplete");
                }
            }
        }

        [XmlIgnore]
        public bool AllowAsync { get; set; }

        [XmlAttribute]
        public bool IsSimulatable { get; set; }

        [XmlAttribute]
        public string ViewKey { get; set; }

        [XmlIgnore]
        public bool ShowInPalette { get; set; }

        [XmlIgnore]
        public virtual double PaletteIndex { get; set; }

        [XmlAttribute]
        public string Name { get; set; }

        [XmlAttribute]
        public string ImageLocation { get; set; }

        [XmlIgnore]
        public XRelayCommand CancelCommand => new XRelayCommand(delegate
        {
            BootStrapper.GetInstance<ProgramManager>().Engine.CancelCommand(this);
        });

        [XmlIgnore]
        public bool Loaded { get; set; }

        [XmlAttribute]
        public virtual string BackgroundImageLocation
        {
            get
            {
                return BackgroundImageLocationPrivate;
            }
            set
            {
                if (BackgroundImageLocationPrivate != value)
                {
                    BackgroundImageLocationPrivate = value;
                    OnPropertyChanged("BackgroundImageLocation");
                }
                OnPropertyChanged("BackgroundImageLocation");
            }
        }

        public double SecondsToSimulate
        {
            get
            {
                return EstimatedCommandDuration.TotalSeconds;
            }
            set
            {
                EstimatedCommandDuration = TimeSpan.FromSeconds(value);
            }
        }

        public bool UseProcessTimeForEstimatedDuration
        {
            get
            {
                return UseProcessTimeForEstimatedDurationPrivate;
            }
            set
            {
                if (UseProcessTimeForEstimatedDurationPrivate != value)
                {
                    UseProcessTimeForEstimatedDurationPrivate = value;
                    OnPropertyChanged("UseProcessTimeForEstimatedDuration");
                }
            }
        }

        [XmlIgnore]
        public TimeSpan EstimatedCommandDuration
        {
            get
            {
                return EstimatedCommandDurationPrivate;
            }
            set
            {
                if (EstimatedCommandDurationPrivate != value)
                {
                    LogChange("Estimated Command Duration", EstimatedCommandDurationPrivate, value);
                    EstimatedCommandDurationPrivate = value;
                    OnPropertyChanged("EstimatedCommandDuration");
                }
            }
        }

        [XmlAttribute("EstimatedCommandDuration")]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string EstimatedCommandDurationXml
        {
            get
            {
                return EstimatedCommandDurationPrivate.ToString();
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    EstimatedCommandDurationPrivate = TimeSpan.Zero;
                }
                else
                {
                    EstimatedCommandDurationPrivate = TimeSpan.Parse(value);
                }
            }
        }

        [XmlArray]
        public ObservableCollection<SimulationOutput> SimulationOutput { get; set; }

        [XmlAttribute]
        public bool AllowErrorSimulation
        {
            get
            {
                return AllowErrorSimulationPrivate;
            }
            set
            {
                if (AllowErrorSimulationPrivate != value)
                {
                    AllowErrorSimulationPrivate = value;
                    OnPropertyChanged("AllowErrorSimulation");
                }
            }
        }

        [XmlAttribute]
        public bool SimulateError
        {
            get
            {
                return SimulateErrorPrivate;
            }
            set
            {
                if (SimulateErrorPrivate != value)
                {
                    LogChange("Simulate Error", SimulateErrorPrivate, value);
                    SimulateErrorPrivate = value;
                    OnPropertyChanged("SimulateError");
                }
            }
        }

        [XmlElement]
        public string SimulatedErrorText
        {
            get
            {
                return SimulatedErrorTextPrivate;
            }
            set
            {
                if (SimulatedErrorTextPrivate != value)
                {
                    SimulatedErrorTextPrivate = value;
                    OnPropertyChanged("SimulatedErrorText");
                }
            }
        }

        [XmlArray]
        public ObservableCollection<string> SimulatableErrorTexts
        {
            get
            {
                return SimulatableErrorTextsPrivate;
            }
            set
            {
                if (SimulatableErrorTextsPrivate != value)
                {
                    SimulatableErrorTextsPrivate = value;
                    OnPropertyChanged("SimulatableErrorTexts");
                }
            }
        }

        [XmlElement]
        public Parameters InputParameters
        {
            get
            {
                return InputParametersPrivate;
            }
            set
            {
                if (InputParametersPrivate != value)
                {
                    if (InputParametersPrivate != null)
                    {
                        InputParameters.PropertyChanged -= InputParameters_PropertyChanged;
                    }
                    InputParametersPrivate = value;
                    if (InputParameters != null)
                    {
                        InputParameters.PropertyChanged += InputParameters_PropertyChanged;
                    }
                }
            }
        }

        [XmlElement]
        public Parameters OutputParameters
        {
            get
            {
                return OutputParametersPrivate;
            }
            set
            {
                if (OutputParametersPrivate != value)
                {
                    if (OutputParameters != null)
                    {
                        OutputParameters.PropertyChanged -= OutputParameters_PropertyChanged;
                    }
                    OutputParametersPrivate = value;
                    if (OutputParameters != null)
                    {
                        OutputParameters.PropertyChanged += OutputParameters_PropertyChanged;
                    }
                }
            }
        }

        [XmlAttribute]
        public virtual bool HasBreakPointSet
        {
            get
            {
                return HasBreakPointSetPrivate;
            }
            set
            {
                if (HasBreakPointSetPrivate != value)
                {
                    HasBreakPointSetPrivate = value;
                    OnPropertyChanged("HasBreakPointSet");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public Command()
        {
            ShowInPalette = true;
            PaletteIndex = double.MaxValue;
            InputParameters = new Parameters();
            OutputParameters = new Parameters();
            HaltOnError = true;
            AllowAsync = false;
            IsSimulatable = false;
        }

        private void InputParameters_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged("Description");
        }

        private void OutputParameters_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged("Description");
        }

        public void MapGlobalParametersToInputParameters(Parameters globalParameters)
        {
            foreach (VariableBase variable in InputParameters.Variables)
            {
                variable.BaseValue = Variable.ReplaceVariablesInText(variable.BaseValue, globalParameters.Variables);
            }
        }

        public void MapGlobalParametersToLocalInputParameters(Parameters localInputParameters, Parameters globalParameters)
        {
            foreach (VariableBase variable in localInputParameters.Variables)
            {
                variable.BaseValue = Variable.ReplaceVariablesInText(variable.BaseValue, globalParameters.Variables);
            }
        }

        public void MapOutputParametersToGlobalParameters(Parameters globalParameters)
        {
            MapOutputParametersToGlobalParameters(globalParameters, OutputParameters);
        }

        public void MapOutputParametersToGlobalParameters(Parameters globalParameters, Parameters outputParameters)
        {
            string error = string.Empty;
            Application.Current.Dispatcher.Invoke(delegate
            {
                string text = string.Empty;
                try
                {
                    if (outputParameters != null && outputParameters.Variables != null)
                    {
                        foreach (VariableBase variable in outputParameters.Variables)
                        {
                            if (!string.IsNullOrEmpty(variable.OutputMappedToGlobalVariable))
                            {
                                string text2 = variable.OutputMappedToGlobalVariable;
                                if (!string.IsNullOrEmpty(text2))
                                {
                                    if (text2.StartsWith("{") && text2.EndsWith("}"))
                                    {
                                        text2 = text2.Substring(1, text2.Length - 2);
                                    }
                                    if (text.Length > 0)
                                    {
                                        text += ";";
                                    }
                                    text = text + text2 + "=\"" + (string.IsNullOrEmpty(variable.BaseValue) ? string.Empty : variable.BaseValue) + "\"";
                                    globalParameters.Get(text2).BaseValue = variable.BaseValue;
                                }
                            }
                        }
                        outputParameters.DisposeOfEventSubscriptions();
                    }
                    if (string.IsNullOrEmpty(text))
                    {
                        text = "None";
                    }
                    if (this is InstrumentCommand)
                    {
                        Log.LogWorkflow((this as InstrumentCommand).InstrumentInstanceName + " - " + Name, Guid, "Output Mapping: " + text);
                    }
                    else
                    {
                        Log.LogWorkflow(Name, Guid, "Output Mapping: " + text);
                    }
                    outputParameters.DisposeOfEventSubscriptions();
                }
                catch (Exception ex)
                {
                    error = LanguageManager.Instance.GetLangValue("Error mapping output variable:") + ex.Message;
                    Log.LogError(Name, Guid, error);
                    Log.LogException(ex, Name + " - " + Guid + LanguageManager.Instance.GetLangValue("Error mapping output variable:"));
                }
            });
            if (!string.IsNullOrEmpty(error))
            {
                throw new InvalidOperationException(error);
            }
        }

        public void MapSimulationOutput(Parameters globalParameters)
        {
            if (SimulationOutput == null)
            {
                return;
            }
            Application.Current.Dispatcher.Invoke(delegate
            {
                foreach (VariableBase output in OutputParameters.Variables)
                {
                    string text = (from v in SimulationOutput
                                   where v.VariableName == output.Name
                                   select v into o
                                   select o.OutputValue).FirstOrDefault();
                    if (text != null && !string.IsNullOrEmpty(output.OutputMappedToGlobalVariable))
                    {
                        globalParameters.Get(output.OutputMappedToGlobalVariable).BaseValue = text;
                    }
                }
            });
        }

        public virtual void OnAddedToWorkflow(SequentialWorkflow sequence)
        {
        }

        public virtual void RequestStop()
        {
        }

        [Obsolete]
        public virtual void Execute()
        {
            throw new NotImplementedException();
        }

        public virtual Parameters Execute(Parameters inputParameters, Parameters globalParameters)
        {
            try
            {
                InputParameters.BackupValues();
                MapGlobalParametersToInputParameters(globalParameters);
                Execute();
                return OutputParameters;
            }
            finally
            {
                InputParameters.RestoreValues();
            }
        }

        public virtual void SimulateExecution()
        {
            Log.LogWorkflow(Name, Guid, "Simulating execution of " + Name);
            if (UseProcessTimeForEstimatedDuration)
            {
                VariableBase variableBase = BootStrapCache.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Estimated Process Duration (sec)");
                if (variableBase != null)
                {
                    double result = 0.0;
                    if (double.TryParse(variableBase.BaseValue, out result))
                    {
                        Clock.Delay(result);
                    }
                    else
                    {
                        Clock.Delay(EstimatedCommandDuration);
                    }
                }
                else
                {
                    Clock.Delay(EstimatedCommandDuration);
                }
            }
            else
            {
                Clock.Delay(EstimatedCommandDuration);
            }
        }

        public virtual Command CreateNewInstance()
        {
            throw new NotImplementedException();
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
            if (propertyName != "Description")
            {
                OnPropertyChanged("Description");
            }
        }

        public override string ToString()
        {
            return Name;
        }

        public virtual void RenameVariableReferences(string oldName, string newName)
        {
            foreach (VariableBase variable in InputParameters.Variables)
            {
                variable.BaseValue = variable.BaseValue.Replace("{" + oldName + "}", "{" + newName + "}");
            }
            foreach (VariableBase variable2 in OutputParameters.Variables)
            {
                if (!string.IsNullOrEmpty(variable2.OutputMappedToGlobalVariable))
                {
                    variable2.OutputMappedToGlobalVariable = variable2.OutputMappedToGlobalVariable.Replace(oldName, newName);
                }
            }
        }

        public virtual void LogChange(string property, object oldValue, object newValue)
        {
            if (Loaded)
            {
                if (oldValue == null)
                {
                    oldValue = "NULL";
                }
                if (newValue == null)
                {
                    newValue = "NULL";
                }
                Log.LogProgramChangeContext(property, oldValue.ToString(), newValue.ToString());
            }
        }

        public virtual void OnLoaded()
        {
            Loaded = true;
            foreach (VariableBase item in InputParameters?.Variables)
            {
                item.Context = VariableContext.CommandInputParamter;
            }
            foreach (VariableBase item2 in OutputParameters?.Variables)
            {
                item2.Context = VariableContext.CommandOutputParameter;
            }
        }

        public virtual bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (IsDisabled)
            {
                return true;
            }
            if (InputParameters.Variables.Any((VariableBase v) => !v.IsValid(program, errors, this)) || OutputParameters.Variables.Any((VariableBase v) => !program.Variables.Any((VariableBase pv) => pv.Name == v.OutputMappedToGlobalVariable || "{" + pv.Name + "}" == v.OutputMappedToGlobalVariable)))
            {
                return false;
            }
            return true;
        }
    }
}
