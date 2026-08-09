using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.RemoteExecution;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Commands
{
    [Serializable]
    public class InstrumentCommand : Command
    {
        #region 属性字段
        private const double LogFrequencyInSeconds = 5.0;
        private DateTime _timeOfLastLog = DateTime.Now;
        private ViewProvider ViewProvider;


        [XmlIgnore]
        public Parameters LastExecutionOutputParameters;

        private ProgramManager _ProgramManager;
        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (_ProgramManager == null)
                {
                    _ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }

                return _ProgramManager;
            }
        }

        [XmlAttribute]
        public bool AlwaysRunLocal { get; set; }

        [XmlIgnore]
        public Func<Parameters, Parameters, string> DescriptionBuilder { get; set; }

        private volatile bool _StopIsRequested;
        [XmlIgnore]
        public bool StopIsRequested
        {
            get
            {
                return _StopIsRequested;
            }
            set
            {
                if (_StopIsRequested != value)
                {
                    _StopIsRequested=value;OnPropertyChanged();
                } 
            }
        }


        private bool _PauseHasBeenRequested;
        [XmlIgnore]
        public bool PauseHasBeenRequested
        {
            get
            {
                return _PauseHasBeenRequested;
            }
            set
            {
                if (_PauseHasBeenRequested != value)
                {
                    _PauseHasBeenRequested = value; OnPropertyChanged();
                } 
            }
        }

        private string _InstrumentInstanceName;
        [XmlAttribute]
        public string InstrumentInstanceName
        {
            get
            {
                return _InstrumentInstanceName;
            }
            set
            {
                if (_InstrumentInstanceName != value)
                {
                    _InstrumentInstanceName = value; OnPropertyChanged();
                }
               
            }
        }

        [XmlElement]
        public string HelpText { get; set; }


        private Instrument _Instrument;
        [XmlIgnore]
        public Instrument Instrument
        {
            get
            {
                if (_Instrument == null && !string.IsNullOrWhiteSpace(InstrumentInstanceName) && ProgramManager.CurrentProgram != null)
                {
                    _Instrument = ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i.InstanceName == InstrumentInstanceName).FirstOrDefault();
                }

                return _Instrument;
            }
            set
            {
                _Instrument = value;
                if (value != null)
                {
                    InstrumentInstanceName = value.InstanceName;
                }
            }
        }

        private bool _WaitForInstrumentToBeReadyBeforeExecution = true;
        [XmlAttribute]
        public bool WaitForInstrumentToBeReadyBeforeExecution
        {
            get
            {
                return _WaitForInstrumentToBeReadyBeforeExecution;
            }
            set
            {
                if (_WaitForInstrumentToBeReadyBeforeExecution != value)
                {
                    _WaitForInstrumentToBeReadyBeforeExecution = value; OnPropertyChanged();
                } 
            }
        }

        private bool _IgnoreBusy; 
        [XmlAttribute]
        public bool IgnoreBusy
        {
            get
            {
                return _IgnoreBusy;
            }
            set
            {
                if (_IgnoreBusy != value)
                {
                    _IgnoreBusy = value; OnPropertyChanged();
                }
            }
        }

        [XmlAttribute]
        public override string BackgroundImageLocation
        {
            get
            {
                if (Instrument != null)
                {
                    return Instrument.BackgroundImageLocation;
                }

                return base.BackgroundImageLocation;
            }
            set
            {
                base.BackgroundImageLocation = value;
            }
        }

        [XmlIgnore]
        public Func<Parameters, Parameters> Action { get; set; }

        [XmlIgnore]
        public Func<Parameters, Parameters> ContinueAction { get; set; }

        [XmlIgnore]
        public Func<Parameters, Parameters> SimulatedAction { get; set; }

        private IMessagingService _MessagingService;
        [XmlIgnore]
        public IMessagingService MessagingService
        {
            get
            {
                if (_MessagingService == null)
                {
                    _MessagingService = BootStrapper.GetInstance<IMessagingService>();
                }

                return _MessagingService;
            }
        }

        [XmlAttribute]
        public bool DoNotLogUtilization { get; set; }

        [XmlIgnore]
        public bool HasCheckedInWithClockInSimulationModeSinceLastSpinWait { get; set; } 
        #endregion

        public InstrumentCommand()
        {
            base.IsSimulatable = true;
            base.AllowErrorSimulation = true;
            base.AllowAsync = true;
            MessagingService.Subscribe<ProgramPauseMessage>(delegate
            {
                PauseHasBeenRequested = true;
            });
            MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                PauseHasBeenRequested = false;
            });
            MessagingService.Subscribe<ProgramStepMessage>(delegate
            {
                PauseHasBeenRequested = false;
            });
        }

        public virtual void Continue()
        {
            StopIsRequested = false;
            if (Instrument == null)
            {
                Instrument = ProgramManager.CurrentProgram.Instruments.First((Instrument i) => i.InstanceName == InstrumentInstanceName);
            }
            RemoteExecutionManager remoteExecutionManager = null;
            if (Instrument.IsRemote && !AlwaysRunLocal)
            {
                remoteExecutionManager = BootStrapper.GetInstance<RemoteExecutionManager>();
            }
            if (Instrument.Status == InstrumentStatus.Error)
            {
                Instrument.Status = InstrumentStatus.Ready;
            }
            if (Instrument.NonAsyncCompensatedStatus == InstrumentStatus.Busy && !IgnoreBusy)
            {
                if (!WaitForInstrumentToBeReadyBeforeExecution)
                {
                    throw new InvalidOperationException("Can not execute command while instrument " + Instrument.InstanceName + " is busy.");
                }
                string text = InstrumentInstanceName + " - " + base.Name + " - Waiting for status to change to 'Ready'";
                Log.WriteLine(EventType.Trace, this, text);
                _timeOfLastLog = DateTime.Now;
                while (Instrument.Status != 0)
                {
                    if (StopIsRequested)
                    {
                        return;
                    }
                    if (Instrument.IsRemote && !AlwaysRunLocal)
                    {
                        Thread.Sleep(1000);
                    }
                    else
                    {
                        Thread.Sleep(200);
                    }
                    if (_timeOfLastLog.AddSeconds(5.0) < DateTime.Now)
                    {
                        _timeOfLastLog = DateTime.Now;
                        Log.Debug("Waiting for Continue while instrument status is Busy - " + Instrument.InstanceName + " - " + base.Name);
                    }
                }
                string text2 = InstrumentInstanceName + " - " + base.Name + " - Status is '" + Instrument.Status.ToString() + "'";
                Log.WriteLine(EventType.Trace, this, text2);
            }
            if (!IgnoreBusy)
            {
                Instrument.Status = InstrumentStatus.Busy;
            }

            if (ContinueAction == null)
            {
                ContinueAction = Instrument.Commands.Where((InstrumentCommand c) => c.Name == base.Name).First().ContinueAction;
            }
            try
            {
                Parameters parameters = null;
                if (Instrument.IsRemote && !AlwaysRunLocal)
                {
                    Log.Trace("Executing Remote continue " + Instrument.InstanceName + " - " + base.Name);
                    remoteExecutionManager.ContinueCommand(Instrument, this);
                    Thread.Sleep(1000);
                    InstrumentStatus status;
                    do
                    {
                        status = remoteExecutionManager.GetStatus(Instrument);
                        if (status == InstrumentStatus.Busy)
                        {
                            Thread.Sleep(1000);
                        }
                        if (status == InstrumentStatus.Error)
                        {
                            throw new InvalidOperationException(remoteExecutionManager.GetLastError(Instrument));
                        }
                    }
                    while (status != 0);
                    parameters = remoteExecutionManager.GetOutputParameters(Instrument);
                }
                else
                {
                    parameters = ContinueAction(base.InputParameters);
                }
                foreach (VariableBase outVariable in parameters.Variables)
                {
                    (base.OutputParameters.Variables.Where((VariableBase v) => v.Name == outVariable.Name && v.Type == outVariable.Type).FirstOrDefault() ?? throw new InvalidOperationException("Could not map output parameter named " + outVariable.Name + ".")).BaseValue = outVariable.BaseValue;
                }

                Instrument.RetryFlag = false;
                if (!IgnoreBusy && Instrument.Status != InstrumentStatus.Locked)
                {
                    Instrument.Status = InstrumentStatus.Ready;
                }
            }
            catch (Exception ex)
            {
                Instrument.Status = InstrumentStatus.Error;
                Instrument.ErrorText = ex.Message;
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
        }
        public override Parameters Execute(Parameters inputParameters, Parameters globalParameters)
        {
            Execute();
            return base.OutputParameters;
        }

        public override void Execute()
        {
            StopIsRequested = false;
            if (Instrument == null)
            {
                Instrument = ProgramManager.CurrentProgram.Instruments.First((Instrument i) => i.InstanceName == InstrumentInstanceName);
            }
            if (Instrument.StopIsRequested)
            {
                Instrument.StopIsRequested = false;
            }
            RemoteExecutionManager remoteExecutionManager = null;
            if (Instrument.IsRemote && !AlwaysRunLocal)
            {
                remoteExecutionManager = BootStrapper.GetInstance<RemoteExecutionManager>();
            }
            if (Instrument.Status == InstrumentStatus.Error)
            {
                Instrument.Status = InstrumentStatus.Ready;
            }
            if ((Instrument.NonAsyncCompensatedStatus == InstrumentStatus.Busy && !IgnoreBusy) || ShouldWaitForAsyncBasedOnQueue() || StopIsRequested || Instrument.StopIsRequested)
            {
                if (!WaitForInstrumentToBeReadyBeforeExecution)
                {
                    throw new InvalidOperationException("Can not execute command while instrument " + Instrument.InstanceName + " is busy.");
                }
                string text = InstrumentInstanceName + " - " + base.Name + " - Waiting for status to change to 'Ready'";
                Log.WriteLine(EventType.Trace, this, text);
                while (Instrument.NonAsyncCompensatedStatus != 0 || ProgramManager.Engine.OtherCommandsHigherInQueue(this) || ShouldWaitForAsyncBasedOnQueue() || StopIsRequested || Instrument.StopIsRequested)
                {
                    if (StopIsRequested || Instrument.StopIsRequested)
                    {
                        return;
                    }
                    if (Instrument.IsRemote && !AlwaysRunLocal)
                    {
                        base.Clock.Delay(1000.0);
                    }
                    else
                    {
                        base.Clock.Delay(200.0);
                    }
                    if (_timeOfLastLog.AddSeconds(5.0) < DateTime.Now)
                    {
                        _timeOfLastLog = DateTime.Now;
                        Log.Debug($"Waiting for Execute while instrument status is Busy (Act: {Instrument.Status}. NonComp: - {Instrument.InstanceName} - {base.Name}");
                    }
                }
                string text2 = InstrumentInstanceName + " - " + base.Name + " - Status is '" + Instrument.Status.ToString() + "'";
                Log.WriteLine(EventType.Trace, this, text2);
            }
            if (StopIsRequested)
            {
                return;
            }
            if (!IgnoreBusy)
            {
                Instrument.Status = InstrumentStatus.Busy;
            }

            if (Action == null)
            {
                Action = Instrument.Commands.Where((InstrumentCommand c) => c.Name == base.Name).First().Action;
            }
            if (ContinueAction == null)
            {
                ContinueAction = Instrument.Commands.Where((InstrumentCommand c) => c.Name == base.Name).First().ContinueAction;
            }
            DateTime now = base.Clock.Now;
            string instrumentProcessName = string.Empty;
            string plateProcessName = string.Empty;
            string workcellProcessName = string.Empty;
            if (ProgramManager.CurrentProgram != null)
            {
                instrumentProcessName = TryGetVariableValue(VariableNameHelper.CurrentInstrumentProcessVariableName);
                plateProcessName = TryGetVariableValue(VariableNameHelper.CurrentPlateProcessVariableName);
                workcellProcessName = TryGetVariableValue(VariableNameHelper.CurrentWorkcellProcessVariableName);
            }
            try
            {
                if (ProgramManager.CurrentProgram != null)
                {
                    SendInstrumentStartMessage(instrumentProcessName, plateProcessName, workcellProcessName);
                }
                Parameters parameters = null;
                if (Instrument.IsRemote && !AlwaysRunLocal)
                {
                    remoteExecutionManager.ExecueCommand(Instrument, this);
                    Thread.Sleep(1000);
                    InstrumentStatus status;
                    do
                    {
                        status = remoteExecutionManager.GetStatus(Instrument);
                        if (status == InstrumentStatus.Busy)
                        {
                            Thread.Sleep(1000);
                        }
                        if (status == InstrumentStatus.Error)
                        {
                            string lastError = remoteExecutionManager.GetLastError(Instrument);
                            throw new InvalidOperationException("Error from remotely executed instrument command: " + lastError);
                        }
                    }
                    while (status != 0);
                    parameters = remoteExecutionManager.GetOutputParameters(Instrument);
                }
                else
                {
                    Parameters parameters2 = base.InputParameters.Clone();
                    if (ProgramManager.CurrentProgram != null)
                    {
                        foreach (VariableBase variable in parameters2.Variables)
                        {
                            variable.BaseValue = Variable.ReplaceVariablesInText(variable.BaseValue, ProgramManager.CurrentProgram.Variables);
                        }
                    }
                    else
                    {
                        foreach (VariableBase variable2 in parameters2.Variables)
                        {
                            if (!Variable.IsJSON(variable2.BaseValue))
                            {
                                string text3 = variable2.BaseValue.Trim();
                                if (text3.First() == '{' && text3.Last() == '}' && text3.Length > 2)
                                {
                                    Log.Trace("Caution, an input variable may not have been substituted correctly: '" + variable2.Name + "' is '" + variable2.BaseValue + "'");
                                }
                            }
                        }
                    }
                    parameters = Action(parameters2);
                    parameters2.DisposeOfEventSubscriptions();
                    parameters.DisposeOfEventSubscriptions();
                }
                LastExecutionOutputParameters = parameters;
                foreach (VariableBase outVariable in parameters.Variables)
                {
                    (base.OutputParameters.Variables.Where((VariableBase v) => v.Name == outVariable.Name && v.Type == outVariable.Type).FirstOrDefault() ?? throw new InvalidOperationException("Could not map output parameter named " + outVariable.Name + ".")).BaseValue = outVariable.BaseValue;
                }

                Instrument.RetryFlag = false;
                if (!IgnoreBusy && Instrument.Status != InstrumentStatus.Locked)
                {
                    Instrument.Status = InstrumentStatus.Ready;
                }
                if (ProgramManager.CurrentProgram != null)
                {
                    LogInstrumentUtilization(now, base.Clock.Now, base.Name, GetInputParametersAsString());
                    SendInstrumentEndMessage(instrumentProcessName, plateProcessName, workcellProcessName);
                }
            }
            catch (Exception ex)
            {
                if (ProgramManager.CurrentProgram != null)
                {
                    LogInstrumentUtilization(now, base.Clock.Now, base.Name, GetInputParametersAsString(), ex.Message);
                    SendInstrumentEndMessage(instrumentProcessName, plateProcessName, workcellProcessName);
                }
                Instrument.Status = InstrumentStatus.Error;
                Instrument.ErrorText = ex.Message;
                ExceptionDispatchInfo.Capture(ex).Throw();
            }
        }
        private bool ShouldWaitForAsyncBasedOnQueue()
        {
            if (!base.IsAsyncronous)
            {
                return false;
            }

            if (IgnoreBusy)
            {
                return false;
            }

            InstrumentCommand instrumentCommand;
            lock (Instrument.AsyncCommandListLock)
            {
                instrumentCommand = Instrument.AsyncCommandsInOrder.FirstOrDefault((InstrumentCommand c) => !c.IgnoreBusy);
            }

            if (instrumentCommand != null && instrumentCommand == this)
            {
                return false;
            }

            if (_timeOfLastLog.AddSeconds(5.0) < DateTime.Now)
            {
                _timeOfLastLog = DateTime.Now;
                Log.Debug("Waiting for Execute while instrument status is Busy reason: Waiting for Async Commands in Instrument Queue");
            }

            return true;
        }

        public void InsertCommandAtTopOfAsyncQueue()
        {
            lock (Instrument.AsyncCommandListLock)
            {
                Instrument.AsyncCommandsInOrder.Insert(0, this);
            }
        }

        private string GetInputParametersAsString()
        {
            return string.Join(";", base.InputParameters.Variables.Select((VariableBase v) => v.Name + "=" + v.BaseValue));
        }

        private void SendInstrumentStartMessage(string instrumentProcessName, string plateProcessName, string workcellProcessName)
        {
            Instrument.UpdatePlatesOnNest();
            ThreadSafeObservableCollection<string> platesOnNests = Instrument.PlatesOnNests;
            if (platesOnNests.Count > 1)
            {
                Trace.WriteLine("SendInstrumentStartMessage " + platesOnNests.Count + ": " + string.Join(", ", platesOnNests.ToArray()));
            }

            InstrumentStartMessage message = new InstrumentStartMessage(this, DateTime.Now, GetSimulationDuration(), instrumentProcessName, plateProcessName, workcellProcessName, InstrumentInstanceName, base.Description, platesOnNests.ToList());
            MessagingService.SafePublish(message);
        }

        private void SendInstrumentEndMessage(string instrumentProcessName, string plateProcessName, string workcellProcessName)
        {
            Instrument.UpdatePlatesOnNest();
            Instrument.SetMostRecentCompletedTimeOnProcess();
            ThreadSafeObservableCollection<string> platesOnNests = Instrument.PlatesOnNests;
            if (platesOnNests.Count > 1)
            {
                Trace.WriteLine("SendInstrumentEndMessage " + platesOnNests.Count + ": " + string.Join(", ", platesOnNests.ToArray()));
            }

            InstrumentEndMessage message = new InstrumentEndMessage(this, DateTime.Now, instrumentProcessName, plateProcessName, workcellProcessName, InstrumentInstanceName, base.Description, platesOnNests.ToList());
            MessagingService.SafePublish(message);
        }

        private string TryGetVariableValue(string name)
        {
            VariableBase variableBase = ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == name).FirstOrDefault();
            if (variableBase != null)
            {
                return variableBase.BaseValue;
            }

            return string.Empty;
        }

        public override void SimulateExecution()
        {
            StopIsRequested = false;
            if (Instrument == null)
            {
                Instrument = ProgramManager.CurrentProgram.Instruments.First((Instrument i) => i.InstanceName == InstrumentInstanceName);
            }

            if (Instrument.Status == InstrumentStatus.Error)
            {
                Instrument.Status = InstrumentStatus.Ready;
            }

            if (Instrument.NonAsyncCompensatedStatus == InstrumentStatus.Busy && !IgnoreBusy)
            {
                if (!WaitForInstrumentToBeReadyBeforeExecution)
                {
                    throw new InvalidOperationException("Can not execute command while instrument " + Instrument.InstanceName + " is busy.");
                }

                string text = InstrumentInstanceName + " - " + base.Name + " - Waiting for status to change to 'Ready'";
                Log.WriteLine(EventType.Trace, this, text);
                while (Instrument.NonAsyncCompensatedStatus != 0)
                {
                    if (StopIsRequested)
                    {
                        return;
                    }

                    base.Clock.Delay(200.0);
                }

                string text2 = InstrumentInstanceName + " - " + base.Name + " - Status is '" + Instrument.Status.ToString() + "'";
                Log.WriteLine(EventType.Trace, this, text2);
            }

            if (!IgnoreBusy)
            {
                Log.Trace("Setting " + Instrument.InstanceName + " to Busy");
                Instrument.Status = InstrumentStatus.Busy;
            }

            string text3 = InstrumentInstanceName + " - " + base.Name + " - Simulating execution";
            Log.WriteLine(EventType.Trace, this, text3);
            DateTime now = base.Clock.Now;
            TimeSpan simulationDuration = GetSimulationDuration();
            DateTime dateTime = now + simulationDuration;
            base.Clock.AddEventTime(dateTime);
            string instrumentProcessName = TryGetVariableValue(VariableNameHelper.CurrentInstrumentProcessVariableName);
            string plateProcessName = TryGetVariableValue(VariableNameHelper.CurrentPlateProcessVariableName);
            string workcellProcessName = TryGetVariableValue(VariableNameHelper.CurrentWorkcellProcessVariableName);
            SendInstrumentStartMessage(instrumentProcessName, plateProcessName, workcellProcessName);
            if (SimulatedAction == null)
            {
                SimulatedAction = Instrument.Commands.Where((InstrumentCommand c) => c.Name == base.Name).First().SimulatedAction;
            }

            if (ContinueAction == null)
            {
                ContinueAction = Instrument.Commands.Where((InstrumentCommand c) => c.Name == base.Name).First().ContinueAction;
            }

             DateTime now2 = base.Clock.Now; 
            try
            {
                if (SimulatedAction == null)
                {
                    if (!base.IsAsyncronous)
                    {
                        if (simulationDuration < TimeSpan.FromSeconds(0.0))
                        {
                            throw new InvalidOperationException("Command simulation time is set to a negative value");
                        }

                        base.Clock.ForceAdvancementFromNonAsyncCommand(simulationDuration);
                    }
                    else
                    {
                        while (base.Clock.Now < dateTime && !StopIsRequested)
                        {
                            HasCheckedInWithClockInSimulationModeSinceLastSpinWait = true;
                            base.Clock.Delay(100.0);
                            TimeSpan timeSpan = base.Clock.Now - now2;
                            now2 = base.Clock.Now;
                            if (PauseHasBeenRequested)
                            {
                                dateTime += timeSpan;
                            }
                        }
                    }
                }

                if (SimulatedAction != null)
                {
                    Parameters parameters = base.InputParameters.Clone();
                    foreach (VariableBase variable in parameters.Variables)
                    {
                        variable.BaseValue = Variable.ReplaceVariablesInText(variable.BaseValue, ProgramManager.CurrentProgram.Variables);
                    }

                    Parameters parameters2 = SimulatedAction(parameters);
                    TimeSpan timeSpan2 = dateTime - base.Clock.Now;
                    if (!base.IsAsyncronous && timeSpan2 > TimeSpan.Zero)
                    {
                        base.Clock.ForceAdvancementFromNonAsyncCommand(timeSpan2);
                    }
                    else
                    {
                        while (base.Clock.Now < dateTime && !StopIsRequested)
                        {
                            HasCheckedInWithClockInSimulationModeSinceLastSpinWait = true;
                            base.Clock.Delay(100.0);
                            TimeSpan timeSpan3 = base.Clock.Now - now2;
                            now2 = base.Clock.Now;
                            if (PauseHasBeenRequested)
                            {
                                dateTime += timeSpan3;
                            }
                        }

                        HasCheckedInWithClockInSimulationModeSinceLastSpinWait = true;
                    }

                    foreach (VariableBase outVariable in parameters2.Variables)
                    {
                        (base.OutputParameters.Variables.Where((VariableBase v) => v.Name == outVariable.Name && v.Type == outVariable.Type).FirstOrDefault() ?? throw new InvalidOperationException("Could not map output parameter named " + outVariable.Name + ".")).BaseValue = outVariable.BaseValue;
                    }

                    //Instrument.Error = string.Empty;
                }
            }
            catch (Exception ex)
            {
                if (ProgramManager.CurrentProgram != null)
                {
                    LogInstrumentUtilization(now, base.Clock.Now, base.Name, GetInputParametersAsString(), ex.Message);
                    SendInstrumentEndMessage(instrumentProcessName, plateProcessName, workcellProcessName);
                }

                Instrument.Status = InstrumentStatus.Error;
               // Instrument.Error = ex.Message;
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            if (!IgnoreBusy && Instrument.Status != InstrumentStatus.Locked)
            {
                Instrument.Status = InstrumentStatus.Ready;
            }

            if (ProgramManager.CurrentProgram != null)
            {
                LogInstrumentUtilization(now, base.Clock.Now, base.Name, GetInputParametersAsString());
                SendInstrumentEndMessage(instrumentProcessName, plateProcessName, workcellProcessName);
            }
        }

        private void LogInstrumentUtilization(DateTime start, DateTime end, string commandName, string parameters, string error = "")
        {
            if (!DoNotLogUtilization)
            {
                BootStrapCache.InstrumentUtilizationManager.RecordInstrumentUtilization(InstrumentInstanceName, start, end, commandName, parameters, error);
            }
        }

        private TimeSpan GetSimulationDuration()
        {
            TimeSpan result = base.EstimatedCommandDuration;
            if (base.UseProcessTimeForEstimatedDuration)
            {
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Estimated Process Duration (sec)");
                if (variableBase != null)
                {
                    double result2 = 0.0;
                    if (double.TryParse(variableBase.BaseValue, out result2))
                    {
                        result = TimeSpan.FromSeconds(result2);
                    }
                }
            }

            return result;
        }

        public override Command CreateNewInstance()
        {
            InstrumentCommand obj = Activator.CreateInstance(GetType()) as InstrumentCommand;
            obj.Name = base.Name;
            obj.ImageLocation = base.ImageLocation;
            obj.InputParameters = base.InputParameters.Clone();
            obj.OutputParameters = base.OutputParameters.Clone();
            obj.Instrument = Instrument;
            obj.ViewKey = base.ViewKey;
            obj.DescriptionBuilder = DescriptionBuilder;
            obj.AllowAsync = base.AllowAsync;
            obj.IsSimulatable = base.IsSimulatable;
            obj.IgnoreBusy = IgnoreBusy;
            obj.Info = base.Info;
            obj.AlwaysRunLocal = AlwaysRunLocal;
            obj.IsAsyncronous = base.IsAsyncronous;
            obj.HelpText = HelpText;
            obj.SecondsToSimulate = base.SecondsToSimulate;
            return obj;
        }

        public bool IsViable(ProgramManager programManager)
        {
            bool result = true;
            Instrument instrument = ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == InstrumentInstanceName);
            if (instrument == null)
            {
                result = false;
            }
            else if (instrument.IsDisabled)
            {
                result = false;
            }

            if (instrument != Instrument || instrument == null)
            {
                Instrument = instrument;
            }

            if (Instrument != null && Instrument.Commands != null)
            {
                InstrumentCommand instrumentCommand = Instrument.Commands.FirstOrDefault((InstrumentCommand c) => c.Name == base.Name);
                if (instrumentCommand == null)
                {
                    Instrument = null;
                    base.IsDisabled = true;
                    result = false;
                }
                else
                {
                    DescriptionBuilder = instrumentCommand.DescriptionBuilder;
                }
            }

            return result;
        }

        public override string ToString()
        {
            if (DescriptionBuilder != null)
            {
                return DescriptionBuilder(base.InputParameters, base.OutputParameters);
            }

            if (ViewProvider == null)
            {
                ViewProvider = BootStrapper.GetInstance<ViewProvider>();
            }

            if (!string.IsNullOrEmpty(base.ViewKey) && ViewProvider.HasView(base.ViewKey))
            {
                object view = ViewProvider.GetView(base.ViewKey, this, ViewContext.Description);
                if (view != null)
                {
                    return view.ToString();
                }
            }

            if (InstrumentInstanceName != null && base.Name != null)
            {
                return InstrumentInstanceName + " - " + base.Name;
            }

            return base.ToString();
        }

        public override void RequestStop()
        {
            try
            {
                if (ProgramManager != null && ProgramManager.CurrentProgram != null)
                {

                    StopIsRequested = true;
                    Instrument.StopIsRequested = true; 
                }
                else
                {
                    StopIsRequested = true;
                    Instrument.StopIsRequested = true;
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("Instrument Command Request Stop"));
            }
        }
    }
}
