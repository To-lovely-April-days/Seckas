using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Instruments;
using System.Windows;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.ApplicationManager.Programes;
using System.Runtime.CompilerServices;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.Controls.Languages;
using BioFoundry.ApplicationManager.RemoteExecution;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class WorkflowCommandHandler : WorkFlow, ISelectable, IViewable
    {
        #region 属性字段
        private object Locker = new object();
        private static object OperationLocker = new object();

        [XmlIgnore]
        private Task RetryTask;

        private bool OperationIsRetry;


        protected ViewProvider ViewProvider { get; set; }

        [XmlAttribute]
        public override string BackgroundImageLocation
        {
            get
            {
                if (Command != null && !string.IsNullOrWhiteSpace(Command.BackgroundImageLocation))
                {
                    return Command.BackgroundImageLocation;
                }

                return "pack://application:,,,/BioFoundry.Controls;component/Images/Transparent12.png";
            }
            set
            {
                base.BackgroundImageLocation = value;
                if (Command != null)
                {
                    Command.BackgroundImageLocation = value;
                }
            }
        }

        [XmlAttribute]
        public override bool HaltOnError
        {
            get
            {
                if (Command == null)
                {
                    return true;
                }

                return Command.HaltOnError;
            }
            set
            {
                if (Command != null && Command.HaltOnError != value)
                {
                    Command.HaltOnError = value;
                }
            }
        }

        [XmlAttribute]
        public override bool MapErrorToVariable
        {
            get
            {
                if (Command == null)
                {
                    return false;
                }

                return Command.MapErrorToVariable;
            }
            set
            {
                if (Command != null && Command.MapErrorToVariable != value)
                {
                    Command.MapErrorToVariable = value;
                }
            }
        }

        [XmlAttribute]
        public override string MapErrorToVariableName
        {
            get
            {
                if (Command == null)
                {
                    return string.Empty;
                }

                return Command.MapErrorToVariableName;
            }
            set
            {
                if (Command != null && Command.MapErrorToVariableName != value)
                {
                    Command.MapErrorToVariableName = value;
                }
            }
        }

        [XmlIgnore]
        public override bool IsDisabled
        {
            get
            {
                if (Command == null)
                {
                    return true;
                }

                return Command.IsDisabled;
            }
            set
            {
                if (Command != null)
                {
                    Command.IsDisabled = value;
                }
            }
        }

        [XmlIgnore]
        public bool UseProcessTimeForEstimatedDuration
        {
            get
            {
                if (Command != null)
                {
                    return Command.UseProcessTimeForEstimatedDuration;
                }

                return false;
            }
            set
            {
                if (Command != null)
                {
                    Command.UseProcessTimeForEstimatedDuration = value;
                }
            }
        }

        [XmlIgnore]
        public override bool IsDisabledOrNotViable
        {
            get
            {
                if (Command is InstrumentCommand)
                {
                    if ((Command as InstrumentCommand).IsViable(base.ProgramManager) && !IsDisabled)
                    {
                        return false;
                    }

                    return true;
                }

                return IsDisabled;
            }
        }

        [XmlAttribute]
        public override string Name
        {
            get
            {
                if (Command != null)
                {
                    return Command.Name;
                }

                return base.Name;
            }
            set
            {
                base.Name = value;
            }
        }

        [XmlIgnore]
        public override string ImageLocation
        {
            get
            {
                if (Command != null)
                {
                    return Command.ImageLocation;
                }

                return base.ImageLocation;
            }
            set
            {
                base.ImageLocation = value;
            }
        }

        private bool _IsSelected;
        [XmlIgnore]
        public bool IsSelected
        {
            get
            {
                return _IsSelected;
            }
            set
            {
                if (_IsSelected != value)
                {
                    _IsSelected = value; OnPropertyChanged();
                }
            }
        }

        private Command _Command;
        [XmlElement]
        public Command Command
        {
            get
            {
                return _Command;
            }
            set
            {
                if (_Command != value)
                {
                    _Command = value;
                    Command.Guid = base.Guid;
                    InitializeCommand();
                }
            }
        }

        [XmlIgnore]
        public override bool IsAsyncronous
        {
            get
            {
                if (Command != null)
                {
                    return Command.IsAsyncronous;
                }

                return false;
            }
            set
            {
                if (Command != null && Command.IsAsyncronous != value)
                {
                    Command.IsAsyncronous = value;
                    OnPropertyChanged("IsAsyncronous");
                }
            }
        }

        [XmlIgnore]
        public override double PaletteIndex
        {
            get
            {
                if (Command == null)
                {
                    return -1.0;
                }

                return Command.PaletteIndex;
            }
            set
            {
                if (Command != null)
                {
                    Command.PaletteIndex = value;
                }
            }
        }

        [XmlAttribute]
        public override bool HasBreakPointSet
        {
            get
            {
                if (Command != null)
                {
                    return Command.HasBreakPointSet;
                }

                return base.HasBreakPointSet;
            }
            set
            {
                if (Command != null)
                {
                    Command.HasBreakPointSet = value;
                }
            }
        }

        [XmlIgnore]
        public override bool RunScriptOnError
        {
            get
            {
                if (Command != null)
                {
                    return Command.RunScriptOnError;
                }

                return base.RunScriptOnError;
            }
            set
            {
                if (Command != null)
                {
                    Command.RunScriptOnError = value;
                }
            }
        }

        [XmlIgnore]
        public override bool RunScriptOnComplete
        {
            get
            {
                if (Command != null)
                {
                    return Command.RunScriptOnComplete;
                }

                return base.RunScriptOnComplete;
            }
            set
            {
                if (Command != null)
                {
                    Command.RunScriptOnComplete = value;
                }
            }
        }

        [XmlIgnore]
        public override string ScriptToRunOnError
        {
            get
            {
                return Command.ScriptToRunOnError;
            }
            set
            {
                if (Command != null)
                {
                    Command.ScriptToRunOnError = value;
                }
            }
        }

        [XmlIgnore]
        public string ScriptToRunOnComplete
        {
            get
            {
                return Command.ScriptToRunOnComplete;
            }
            set
            {
                if (Command != null)
                {
                    Command.ScriptToRunOnComplete = value;
                }
            }
        }

        private bool _OperationIsContinue;
        [XmlIgnore]
        public bool OperationIsContinue
        {
            get
            {
                return _OperationIsContinue;
            }
            set
            {
                if (_OperationIsContinue != value)
                {
                    _OperationIsContinue = value; OnPropertyChanged();
                }
            }
        }

        #endregion
        public WorkflowCommandHandler()
        {
            base.ChangesToIgnore.Add("IsSelected");
            base.ChangesToIgnore.Add("IsActive");
            base.Enable = new XRelayCommand(delegate
            {
                SelectionManager instance = BootStrapper.GetInstance<SelectionManager>();
                if (instance.CurrentlySelectedItems.Contains(this))
                {
                    foreach (WorkFlow item in instance.CurrentlySelectedItems.Where((object w) => w is WorkFlow).Cast<WorkFlow>())
                    {
                        item.IsDisabled = false;
                    }
                }

                IsDisabled = false;
                if (IsDisabledOrNotViable)
                {
                    System.Windows.MessageBox.Show("This command will still act as disabled because its instrument is disabled or missing from the current program", "Warning!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }, () => IsDisabled);
            base.ExecuteFromContextMenu = new XRelayCommand(delegate
            {
                Task.Factory.StartNew(delegate
                {
                    bool flag = false;
                    if (Command is InstrumentCommand && !(Command as InstrumentCommand).Instrument.HasBeenInitialized)
                    {
                        Instrument instrument = (Command as InstrumentCommand).Instrument;
                        try
                        {
                            if (instrument.IsRemote)
                            {
                                BootStrapper.GetInstance<RemoteExecutionManager>().Initialize(instrument);
                                instrument.LocalInitializeIfRunningRemote();
                            }
                            else
                            {
                                instrument.Initialize();
                            }

                            instrument.HasBeenInitialized = true;
                            flag = true;
                        }
                        catch (Exception ex)
                        {
                            System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The instrument failed to initialize:") + ex.Message);
                            return;
                        }
                    }

                    try
                    {
                        Parameters parameters = BootStrapCache.ProgramManager.CurrentProgram.Parameters;
                        Command.SkipLogging = base.SkipLogging;
                        Parameters parameters2 = Command.InputParameters.Clone();
                        Parameters outputParameters = Command.Execute(parameters2, parameters);
                        parameters2.DisposeOfEventSubscriptions();
                        Command.MapOutputParametersToGlobalParameters(parameters, outputParameters);
                        if (Command.RunScriptOnComplete && !string.IsNullOrWhiteSpace(Command.ScriptToRunOnComplete) && System.Windows.MessageBox.Show("Would you like to execute the Run On Complete Script?", "Execute Run On Complete Script?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                        {
                            try
                            {
                                new ScriptService().RunScriptOnError(Command.ScriptToRunOnComplete);
                            }
                            catch (Exception ex2)
                            {
                                System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Script failed to run:") + ex2.Message);
                            }
                        }
                    }
                    catch (Exception ex3)
                    {
                        if (Command is InstrumentCommand && (Command as InstrumentCommand).ContinueAction != null)
                        {
                            if (System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The command failed to execute:") + ex3.Message + Environment.NewLine + "Continue?", "Continue?", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                            {
                                (Command as InstrumentCommand).Continue();
                            }
                        }
                        else
                        {
                            System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The command failed to execute:") + ex3.Message);
                        }

                        System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The command failed to execute:") + ex3.Message + Environment.NewLine, "Continue?", MessageBoxButton.YesNo);
                    }

                    if (flag && Command is InstrumentCommand && (Command as InstrumentCommand).Instrument.HasBeenInitialized)
                    {
                        Instrument instrument2 = (Command as InstrumentCommand).Instrument;
                        try
                        {
                            if (instrument2.IsRemote)
                            {
                                BootStrapper.GetInstance<RemoteExecutionManager>().Shutdown(instrument2);
                            }
                            else
                            {
                                instrument2.ProtectedShutdown();
                            }

                            instrument2.HasBeenInitialized = false;
                        }
                        catch (Exception ex4)
                        {
                            System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("The instrument failed to shut down:") + ex4.Message);
                        }
                    }
                });
            }, () => !base.ProgramManager.CurrentProgram.IsRunning || base.ProgramManager.CurrentProgram.IsPaused);

            base.IgnoreErrorCommand = new XRelayCommand(delegate
            {
                WorkFlowEngine engine = BootStrapCache.ProgramManager.Engine;
                if (engine.CommandsInError.Contains(this))
                {
                    engine.CommandsInError.Remove(this);
                }

                base.IsInError = false;
                OperationIsRetry = false;
                if (RetryTask != null && engine.ActionsToPerformOnRestart.Contains(RetryTask))
                {
                    engine.ActionsToPerformOnRestart.TryTake(out RetryTask);
                    RetryTask = null;
                }
                else
                {
                    WorkFlow workflow = null;
                    if (engine.StackTryPeek(out workflow) && workflow == this)
                    {
                        engine.StackTryPop(out workflow);
                    }
                }
            });
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            RetryTask = null;
            bool isRetry = OperationIsRetry;
            OperationIsRetry = false;
            bool isContinue = OperationIsContinue;
            OperationIsContinue = false;
            bool simulate = engine.IsInSimulationMode;
            if (Command is InstrumentCommand && (Command as InstrumentCommand).Instrument != null)
            {
                if ((Command as InstrumentCommand).Instrument.IsSelectivelySimulated)
                {
                    simulate = true;
                }

                (Command as InstrumentCommand).Instrument.CurrentlyExecutingWorkflowGuid = base.Guid;
                (Command as InstrumentCommand).Instrument.CurrentlyExecutingWorkflowName = Name;
            }

            lock (OperationLocker)
            {
            }

            if (simulate)
            {
                if (!(Command is EmptyCommand))
                {
                    string name = Command.Name;
                    string text = string.Join(";", Command.InputParameters.Variables.Select((VariableBase v) => v.Name + " = " + v.BaseValue));
                    if (text.Length > 1)
                    {
                        text = Environment.NewLine + "Input: " + text;
                    }

                    string text2 = string.Join(";", Command.OutputParameters.Variables.Select((VariableBase v) => v.Name + " into " + v.OutputMappedToGlobalVariable));
                    if (text2.Length > 1)
                    {
                        text2 = Environment.NewLine + "Output:" + text2;
                    }

                    name = ((!(Command is InstrumentCommand)) ? (Command.Name + text + text2) : ((Command as InstrumentCommand).Instrument.InstanceName + " - " + Command.Name + " - Running in simulation mode." + text + text2));
                    Log.WriteLine(EventType.Operation, this, name);
                }
            }
            else
            {
                string text3 = string.Join(";", Command.InputParameters.Variables.Select((VariableBase v) => v.Name + " = " + v.BaseValue));
                if (text3.Length > 1)
                {
                    text3 = Environment.NewLine + "Input: " + text3;
                }

                string text4 = string.Join(";", Command.OutputParameters.Variables.Select((VariableBase v) => v.Name + " into " + v.OutputMappedToGlobalVariable));
                if (text4.Length > 1)
                {
                    text4 = Environment.NewLine + "Output:" + text4;
                }

                if (!(Command is EmptyCommand))
                {
                    string text5 = (isContinue ? " - Continuing " : " - Running ");
                    string text6 = Command.Name + text5 + text3 + text4;
                    text6 = (!(Command is InstrumentCommand)) ? (Command.Name + text5 + text3 + text4) : ((Command as InstrumentCommand).Instrument.Name + " - " + Command.Name + text5 + text3 + text4);
                    Log.WriteLine(EventType.Operation, this, text6);
                }
            }

            while (engine.CurrentlyExecutingCommandsContains(Command))
            {
                Thread.Sleep(100);
            }

            if (!engine.CurrentlyExecutingCommandsContains(Command))
            {
                engine.AddToCurrentlyExecutingCommands(Command);
            }

            if (Command.IsAsyncronous)
            {
                if (Command is InstrumentCommand)
                {
                    Instrument instrument = (Command as InstrumentCommand).Instrument;
                    instrument.AsyncBusySet = true;
                    lock (instrument.AsyncCommandListLock)
                    {
                        if (!isRetry && instrument.AsyncCommandsInOrder.FirstOrDefault() != Command)
                        {
                            instrument.AsyncCommandsInOrder.Add(Command as InstrumentCommand);
                        }
                    }

                    if (base.ProgramManager.CurrentProgram != null)
                    {
                        VariableBase variable = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == instrument.InstanceName + ".Status");
                        if (variable != null)
                        {
                            Application.Current.Dispatcher.Invoke(delegate
                            {
                                variable.BaseValue = "Busy";
                            });
                        }
                    }
                }

                Task task = null;
                task = Task.Factory.StartNew(delegate
                {
                    try
                    {
                        Log.Trace("Starting Async Command.");
                        RunCommand(engine.Parameters, simulate, isContinue);
                        if (Command is InstrumentCommand)
                        {
                            (Command as InstrumentCommand).Instrument.AsyncBusySet = false;
                        }
                    }
                    finally
                    {
                        try
                        {
                            base.IsActive = false;
                            engine.RemoveFromCurrentlyExecutingCommands(Command);
                            engine.RemoveBackroundTask(task);
                        }
                        catch (Exception exception2)
                        {
                            Log.LogException(exception2, LanguageManager.Instance.GetLangValue("Async currently executing command removal failure."));
                        }

                        if (Command is InstrumentCommand)
                        {
                            (Command as InstrumentCommand).Instrument.AsyncBusySet = false;
                        }
                    }
                });
                task.ContinueWith(delegate (Task t)
                {
                    if (t.IsFaulted)
                    {
                        Log.Debug(Command.Name, Command.Guid, "Async Command Faulted.");
                        ProgramManager.BringBioFoundryToFront();
                        t.Exception.Handle((Exception e) => true);
                        if (HaltOnError)
                        {
                            Log.Debug(Command.Name, Command.Guid, "Async Command - Halt on Error.");
                            base.IsInError = true;
                            engine.CommandsInError.Add(this);
                            Instrument instrument2 = null;
                            bool flag = false;
                            Log.Debug(Command.Name, Command.Guid, "Workflow Engine Pause.");
                            engine.Pause();
                            Log.Debug(Command.Name, Command.Guid, "Workflow Engine Paused.");
                            BootStrapper.GetInstance<ProgramManager>();
                            if (t.Exception != null)
                            {
                                try
                                {
                                    if (t.Exception.InnerException != null && !string.IsNullOrEmpty(t.Exception.InnerException.Message))
                                    {
                                        Log.LogError(Command.Name, Command.Guid, t.Exception.InnerException.Message);
                                    }
                                    else
                                    {
                                        Log.LogError(Command.Name, Command.Guid, t.Exception.Message);
                                    }
                                }
                                catch (Exception exception)
                                {
                                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Async command error Logging task exception message."));
                                }
                            }

                            Log.Debug(Command.Name, Command.Guid, "Workflow Command Handler command determination");
                            if (Command is InstrumentCommand)
                            {
                                instrument2 = base.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i.InstanceName == (Command as InstrumentCommand).Instrument.InstanceName).FirstOrDefault();
                                if (instrument2 != null)
                                {
                                    Log.LogError(Command.Name, Command.Guid, "Processing Error on: " + instrument2.InstanceName + "." + Command.Name);
                                    instrument2.HandleErrorBeforeUserNotification(Command as InstrumentCommand);
                                    flag = true;
                                }
                                else
                                {
                                    Log.LogError(Command.Name, Command.Guid, "Could not run instrument error handler since an instrument by the name " + (Command as InstrumentCommand).InstrumentInstanceName + " was not found.");
                                    flag = false;
                                }
                            }

                            engine.PublishError(t.Exception.InnerException.Message, t.Exception.InnerException, Command);
                            ProgramManager.RuntimeExceptionResponse runtimeExceptionResponse = ProgramManager.RuntimeExceptionResponse.Abort;
                            if (flag)
                            {
                                ErrorDirectory instance = BootStrapper.GetInstance<ErrorDirectory>();
                                switch (instance.RecordErrorAndGetRule(instrument2, Command, t.Exception.InnerException.Message).Action)
                                {
                                    case ErrorAction.Ignore:
                                        Log.LogError(Command.Name, Command.Guid, "Error Directory has a rule for this error. Error is being ignored.");
                                        runtimeExceptionResponse = ProgramManager.RuntimeExceptionResponse.Ignore;
                                        break;
                                    case ErrorAction.Retry:
                                        if (!isRetry)
                                        {
                                            Thread.Sleep(5000);
                                            Log.LogError(Command.Name, Command.Guid, "Error Directory has a rule for this error. Command is being retried.");
                                            runtimeExceptionResponse = ProgramManager.RuntimeExceptionResponse.Retry;
                                        }
                                        else
                                        {
                                            Log.LogError(Command.Name, Command.Guid, "Command retry failed, notifying user.");
                                            runtimeExceptionResponse = base.ProgramManager.GetResponseToException(t.Exception.InnerException, this, instance.SelectedRecord.UserNotes, isFailedAutoRetry: true);
                                        }

                                        break;
                                    case ErrorAction.AlertUser:
                                        runtimeExceptionResponse = base.ProgramManager.GetResponseToException(t.Exception.InnerException, this, instance.SelectedRecord.UserNotes);
                                        break;
                                    default:
                                        throw new InvalidOperationException("ErrorRule.Action is invalid");
                                }
                            }
                            else
                            {
                                runtimeExceptionResponse = base.ProgramManager.GetResponseToException(t.Exception.InnerException, this);
                            }

                            if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Retry)
                            {
                                if (flag && instrument2 != null && Command is InstrumentCommand)
                                {
                                    instrument2.HandleErrorAfterUserNotification(Command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Retry);
                                }

                                if (engine.CommandsInError.Contains(this))
                                {
                                    engine.CommandsInError.Remove(this);
                                }

                                base.IsInError = false;
                                if (flag && instrument2 != null && Command is InstrumentCommand && Command.IsAsyncronous)
                                {
                                    (Command as InstrumentCommand).InsertCommandAtTopOfAsyncQueue();
                                }

                                engine.UnPause();
                                OperationIsRetry = true;
                                Operate(engine);
                                engine.PublishRetryNotification();
                            }

                            if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Continue)
                            {
                                if (flag && instrument2 != null && Command is InstrumentCommand)
                                {
                                    instrument2.HandleErrorAfterUserNotification(Command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Continue);
                                }

                                if (engine.CommandsInError.Contains(this))
                                {
                                    engine.CommandsInError.Remove(this);
                                }

                                base.IsInError = false;
                                engine.UnPause();
                                OperationIsContinue = true;
                                Operate(engine);
                                engine.PublishRetryNotification();
                            }

                            if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Ignore)
                            {
                                if (flag && instrument2 != null && Command is InstrumentCommand)
                                {
                                    instrument2.HandleErrorAfterUserNotification(Command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Ignore);
                                }

                                if (engine.CommandsInError.Contains(this))
                                {
                                    engine.CommandsInError.Remove(this);
                                }

                                base.IsInError = false;
                                engine.UnPause();
                                engine.PublishIgnoreNotification();
                            }

                            if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Abort)
                            {
                                if (flag && instrument2 != null && Command is InstrumentCommand)
                                {
                                    instrument2.HandleErrorAfterUserNotification(Command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Abort);
                                }

                                if (engine.CommandsInError.Contains(this))
                                {
                                    engine.CommandsInError.Remove(this);
                                }

                                base.IsInError = false;
                                engine.StopCurrentlyExecutingCommands();
                                base.ProgramManager.StopProgram(fireSilently: true);
                                base.IsActive = false;
                            }

                            if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Modify)
                            {
                                if (flag && instrument2 != null && Command is InstrumentCommand)
                                {
                                    instrument2.HandleErrorAfterUserNotification(Command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Modify);
                                }

                                if (flag && instrument2 != null && Command is InstrumentCommand && Command.IsAsyncronous)
                                {
                                    (Command as InstrumentCommand).InsertCommandAtTopOfAsyncQueue();
                                }

                                RetryTask = new Task(delegate
                                {
                                    Operate(engine);
                                });
                                Task task2 = new Task(delegate
                                {
                                    if (engine.CommandsInError.Contains(this))
                                    {
                                        engine.CommandsInError.Remove(this);
                                    }
                                });
                                engine.ActionsToPerformOnRestart.Add(task2);
                                engine.ActionsToPerformOnRestart.Add(RetryTask);
                                engine.PublishModifyNotification();
                            }

                            ProgramManager.BringBioFoundryToFront();
                        }
                        else
                        {
                            Log.Trace("Halt on error = false");
                            if (!string.IsNullOrWhiteSpace(MapErrorToVariableName) && MapErrorToVariable)
                            {
                                string text7 = ((t.Exception.InnerException == null) ? t.Exception.Message : t.Exception.InnerException.Message);
                                Log.LogError(Command.Name, Command.Guid, "An error has been encountered, but will be handled by program: " + text7);
                                Log.LogException(t.Exception, "An error has been encountered, but will be handled by program");
                                Log.LogError(Command.Name, Command.Guid, "Mapping Error to " + (string.IsNullOrEmpty(MapErrorToVariableName) ? "NONE" : MapErrorToVariableName));
                                VariableBase variableBase = engine.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name == MapErrorToVariableName);
                                Exception ex = null;
                                if (variableBase == null)
                                {
                                    ex = new InvalidOperationException(MapErrorToVariableName + " is not a variable. Can not map error message.");
                                }

                                if (!(variableBase is StringVariable))
                                {
                                    ex = new InvalidOperationException("Can not map error to a non text variable.");
                                }

                                if (ex != null)
                                {
                                    Log.LogError(Command.Name, Command.Guid, "Error while mapping error text to " + MapErrorToVariableName + " - " + ex.Message);
                                    throw ex;
                                }

                                variableBase.BaseValue = text7;
                            }
                        }
                    }
                });
                engine.BackgroundTasks.Add(task);
            }
            else
            {
                try
                {
                    RunCommand(engine.Parameters, simulate, isContinue);
                }
                finally
                {
                    engine.RemoveFromCurrentlyExecutingCommands(Command);
                }

                base.IsActive = false;
            }

            return false;
        }

        public override void OnLoaded()
        {
            base.OnLoaded();
            if (Command != null)
            {
                Command.OnLoaded();
            }
        }

        private void RunCommand(Parameters parameters, bool isInSimulationMode, bool isContinue = false)
        {
            CheckInstrumentLock();
            bool flag = false;
            lock (Locker)
            {
                try
                {
                    if (isInSimulationMode)
                    {
                        if (Command.AllowErrorSimulation && Command.SimulateError)
                        {
                            if (Command is InstrumentCommand)
                            {
                                (Command as InstrumentCommand).Instrument.Status = InstrumentStatus.Error;
                            }

                            throw new SimulatedErrorException(Command.SimulatedErrorText);
                        }

                        if (Command.IsSimulatable)
                        {
                            Command.SimulateExecution();
                            return;
                        }

                        Command.SkipLogging = base.SkipLogging;
                        if (isContinue && Command is InstrumentCommand)
                        {
                            (Command as InstrumentCommand).Continue();
                            return;
                        }

                        Parameters parameters2 = Command.InputParameters.Clone();
                        Command.Execute(parameters2, parameters);   
                        parameters2.DisposeOfEventSubscriptions();
                    }
                    else
                    {
                            Command.SkipLogging = base.SkipLogging;
                            if (isContinue && Command is InstrumentCommand)
                            {
                                (Command as InstrumentCommand).Continue();
                                return;
                            }

                            Parameters parameters3 = Command.InputParameters.Clone();
                            //todo-ma--这里没有返回返回值--但是放在了base.outputParameters里面了。 后面会拿到
                            Command.Execute(Command.InputParameters.Clone(), parameters);
                            parameters3.DisposeOfEventSubscriptions();
                      }

                }
                catch (Exception source)
                {
                    flag = true;
                    ExceptionDispatchInfo.Capture(source).Throw();
                }
                finally
                {
                    lock (OperationLocker)
                    { 
                        if (isInSimulationMode && Command.IsSimulatable)
                        {
                            if (Command is InstrumentCommand)
                            {
                                string name = (Command as InstrumentCommand).InstrumentInstanceName;
                                base.ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i.InstanceName == name).SimulateOutput(Command as InstrumentCommand);
                                if ((Command as InstrumentCommand).SimulatedAction != null && !flag)
                                {
                                    Command.MapOutputParametersToGlobalParameters(parameters);
                                }
                            }

                            if (!flag)
                            {
                                Command.MapSimulationOutput(parameters);
                            }
                        }
                        else if (!flag)
                        {
                            //todo-ma--从base.outputParameter 拿到返回值--加入返回值 
                            Command.MapOutputParametersToGlobalParameters(parameters);
                        }

                        if (Command.RunScriptOnComplete && !string.IsNullOrWhiteSpace(Command.ScriptToRunOnComplete))
                        {
                            new ScriptService().RunScriptOnError(Command.ScriptToRunOnComplete);
                        }
                    }
                }
            }
        }

        public void CheckInstrumentLock()
        {
            try
            {
                if (!(Command is InstrumentCommand) || !(Command as InstrumentCommand).Instrument.IsLocked)
                {
                    return;
                }

                InstrumentLockWindow lockWindow = null;
                Application.Current.Dispatcher.Invoke(delegate
                {
                    try
                    {
                        lockWindow = new InstrumentLockWindow((Command as InstrumentCommand).Instrument);
                        lockWindow.Owner = Application.Current.MainWindow;
                        lockWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                        lockWindow.Show();
                    }
                    catch (Exception exception3)
                    {
                        Log.LogException(exception3, LanguageManager.Instance.GetLangValue("Show instrument lock window"));
                    }
                });
                Log.Trace("In instrument lock wait.");
                while ((Command as InstrumentCommand).Instrument.IsLocked && !(Command as InstrumentCommand).StopIsRequested)
                {
                    Thread.Sleep(500);
                }

                Application.Current.Dispatcher.Invoke(delegate
                {
                    try
                    {
                        if (lockWindow != null)
                        {
                            lockWindow.ManuallyClosed = false;
                            lockWindow.Close();
                        }
                    }
                    catch (Exception exception2)
                    {
                        Log.LogException(exception2, LanguageManager.Instance.GetLangValue("closing instrument lock window."));
                    }
                });
            }
            catch (Exception exception)
            {
                Log.LogException(exception, LanguageManager.Instance.GetLangValue("CheckInstrumentLock"));
            }
        }

        private void InitializeCommand()
        {
            OnPropertyChanged("Command");
            Command.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
            {
                OnPropertyChanged("Command." + e.PropertyName);
            };
        }

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            base.OnPropertyChanged(propertyName);
            if (propertyName == "Command.HasBreakPointSet")
            {
                OnPropertyChanged("HasBreakPointSet");
            }
            if (propertyName == "Command.Description")
            {
                OnPropertyChanged("Description");
            }
            if (propertyName == "Command.IsDisabled")
            {
                OnPropertyChanged("IsDisabled");
                OnPropertyChanged("IsDisabledOrNotViable");
            }
            if (propertyName == "Command.IsAsyncronous")
            {
                OnPropertyChanged("IsAsyncronous");
            }
            if (propertyName != "Command.IsSelected" && propertyName != "IsSelected")
            {
                OnChanged();
            }
        }

        public void RaisePropertyChanged(string property)
        {
            OnPropertyChanged(property);
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        public override bool CanDelete()
        {
            if (Command != null && Command is EmptyCommand)
            {
                return false;
            }

            return base.CanDelete();
        }

        public override WorkFlow Create()
        {
            WorkflowCommandHandler workflowCommandHandler = new WorkflowCommandHandler();
            if (Command != null)
            {
                workflowCommandHandler.Command = Command.CreateNewInstance();
            }

            return workflowCommandHandler;
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            return Command.IsValid(program, errors);
        }

        public virtual object GetView(ViewContext context)
        {
            if (Command != null && Command is IViewable)
            {
                return (Command as IViewable).GetView(context);
            }

            if (ViewProvider == null)
            {
                ViewProvider = BootStrapper.GetInstance<ViewProvider>();
            }

            if (ViewProvider.HasView(Command.GetType()))
            {
                return ViewProvider.GetView(Command.GetType(), Command, context);
            }

            object obj = null;
            if (!string.IsNullOrEmpty(Command.ViewKey))
            {
                obj = ViewProvider.GetView(Command.ViewKey, Command, context);
                if (obj != null)
                {
                    return obj;
                }
            }

            return ViewProvider.GetView(typeof(Command), Command, context);
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return new WorkFlow[0];
        }

        public override void CheckViability()
        {
            if (Command is InstrumentCommand)
            {
                OnPropertyChanged("IsDisabledOrNotViable");
            }
        }

        public override void RenameVariableReferences(string oldName, string newName)
        {
            base.RenameVariableReferences(oldName, newName);
            Command.RenameVariableReferences(oldName, newName);
        }

        public override string ToString()
        {
            return Command.ToString();
        }

        public override bool ContainsText(string text)
        {
            if (!base.ContainsText(text) && !Command.InputParameters.Variables.Any((VariableBase v) => v.Name.ContainsAnyCase(text) || v.BaseValue.ContainsAnyCase(text)))
            {
                return Command.OutputParameters.Variables.Any((VariableBase v) => v.Name.ContainsAnyCase(text) || v.OutputMappedToGlobalVariable.ContainsAnyCase(text));
            }

            return true;
        }
    }
}
