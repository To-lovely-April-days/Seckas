using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.Base.Common;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Prism.Mvvm;
using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Base.Common.Enums;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Engine
{
    public class WorkFlowEngine : BindableBase
    {
        #region 属性字段
        private const double LogFrequencyInSeconds = 5.0;
        private DateTime _timeOfLastLog = DateTime.Now;
        private bool LogCurrentlyExecutingCommand;
        private IMessagingService MessagingService;
        private WorkFlow CurrentWorkflow;
        private ProgramManager ProgramManager;
        private int WorkflowFindIndex;
        private DocumentManager DocumentManager;

        public Parameters Parameters { get; set; }
        public RuntimeInfo RuntimeInfo { get; set; }
        public ThreadSafeObservableCollection<Command> CurrentlyExecutingCommands { get; private set; }


        private ConcurrentStack<WorkFlow> _Stack;
        public ConcurrentStack<WorkFlow> Stack
        {
            get
            {
                return _Stack;
            }
            set
            {
                SetProperty(ref _Stack, value);
            }
        }


        private bool _IsOperating;
        public bool IsOperating
        {
            get
            {
                return _IsOperating;
            }
            set
            {
                if (_IsOperating != value)
                {
                    SetProperty(ref _IsOperating, value);
                    if (!value)
                    {
                        PublishStopNotification();
                        IsPaused = false;
                        ActionsToPerformOnRestart.Clear();
                    }
                    else
                    {
                        PublishStartNotification();
                    }
                }
            }
        }

        private bool _IsWaitingForAsyncCommandsToShutDown;
        public bool IsWaitingForAsyncCommandsToShutDown
        {
            get
            {
                return _IsWaitingForAsyncCommandsToShutDown;
            }
            set
            {
                SetProperty(ref _IsWaitingForAsyncCommandsToShutDown, value);
            }
        }

        private bool _IsPaused;
        public bool IsPaused
        {
            get
            {
                return _IsPaused;
            }
            set
            {
                if (_IsPaused == value)
                {
                    return;
                }
                SetProperty(ref _IsPaused, value);
                if (value)
                {
                    try
                    {
                        if (CurrentWorkflow != null)
                        {
                            ShowCurrentCommand(CurrentWorkflow);
                        }
                        else
                        {
                            ShowCurrentCommand(null);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Trace(LanguageManager.Instance.GetLangValue("Error attempting to show current command:") + ex.Message);
                    }

                    PublishPauseNotification();
                }
                else if (IsOperating)
                {
                    PublishStartNotification();
                }
            }
        }

        private bool _StepBack;
        public bool StepBack
        {
            get
            {
                return _StepBack;
            }
            set
            {
                SetProperty(ref _StepBack, value);

                if (value)
                {
                    PublishStepBackNotification();
                }
            }
        }

        private bool _RequestStop;
        public bool RequestStop
        {
            get
            {
                return _RequestStop;
            }
            set
            {
                SetProperty(ref _RequestStop, value);
            }
        }

        private bool _PerformNextStep;
        public bool PerformNextStep
        {
            get
            {
                return _PerformNextStep;
            }
            set
            {
                SetProperty(ref _PerformNextStep, value);
                if (value)
                {
                    PublishStepNotification();
                }
            }
        }

        public bool IsInSimulationMode
        {
            get
            {
                if (ProgramManager == null || ProgramManager.CurrentProgram == null)
                {
                    return false;
                }

                return ProgramManager.CurrentProgram.IsInSimulationMode;
            }
        }

        private ConcurrentBag<Task> _BackgroundTasks = new ConcurrentBag<Task>();
        public ConcurrentBag<Task> BackgroundTasks
        {
            get
            {
                return _BackgroundTasks;
            }
            set
            {
                SetProperty(ref _BackgroundTasks, value);
            }
        }

        private ConcurrentBag<Task> _ActionsToPerformOnRestart = new ConcurrentBag<Task>();
        public ConcurrentBag<Task> ActionsToPerformOnRestart
        {
            get
            {
                return _ActionsToPerformOnRestart;
            }
            set
            {
                SetProperty(ref _ActionsToPerformOnRestart, value);
            }
        }

        public ThreadSafeObservableCollection<WorkFlow> CommandsInError { get; private set; } 
        #endregion
         
        public void AddToCurrentlyExecutingCommands(Command command)
        {
            UIHelper.RunOnGuiThread(delegate
            {
                CurrentlyExecutingCommands.Add(command);
            });
        }

        public bool RemoveCommand(Command command)
        {
            bool removed = false;
            UIHelper.RunOnGuiThread(delegate
            {
                removed = CurrentlyExecutingCommands.Remove(command);
                if (!removed)
                {
                    Log.Trace("Could not remove currently execting command: " + command.Description);
                }
            });
            return removed;
        }

        public bool CurrentlyExecutingCommandsContains(Command command)
        {
            bool doesContain = false;
            UIHelper.RunOnGuiThread(delegate
            {
                doesContain = CurrentlyExecutingCommands.Contains(command);
            });
            return doesContain;
        }

        public void StopCurrentlyExecutingCommands()
        {
            UIHelper.RunOnGuiThread(delegate
            {
                RequestStop = true;
                try
                {
                    Command[] array = CurrentlyExecutingCommands.ToArray();
                    for (int i = 0; i < array.Length; i++)
                    {
                        array[i].RequestStop();
                    }

                    if (CurrentWorkflow != null)
                    {
                        CurrentWorkflow.RequestStop();
                    }
                }
                catch (Exception ex)
                {
                    Log.LogError("WorkflowEngine", "WorkflowEnging", LanguageManager.Instance.GetLangValue("Error while attempting to stop currently executing commands. Error message:") + ex.Message);
                    Log.LogException(ex, LanguageManager.Instance.GetLangValue("StopCurrentlyExecutingCommands"));
                }
            });
        }

        public bool WaitForAsyncCommands()
        {
            bool anyAsync = false;
            UIHelper.RunOnGuiThread(delegate
            {
                anyAsync = CurrentlyExecutingCommands.Any((Command c) => c.IsAsyncronous);
            });
            return anyAsync;
        }

        public bool AsyncCommandsWaitingToRunOnInstrument(Instrument instrument)
        {
            bool anyAsync = false;
            UIHelper.RunOnGuiThread(delegate
            {
                anyAsync = ProgramManager.Engine.CurrentlyExecutingCommands.Any((Command c) => c is InstrumentCommand && (c as InstrumentCommand).Instrument == instrument && !(c as InstrumentCommand).IgnoreBusy);
            });
            return anyAsync;
        }

        public void SetClockFlagOnCurrentlyExecutingCommands()
        {
            UIHelper.RunOnGuiThread(delegate
            {
                foreach (Command currentlyExecutingCommand in CurrentlyExecutingCommands)
                {
                    if (currentlyExecutingCommand is InstrumentCommand)
                    {
                        (currentlyExecutingCommand as InstrumentCommand).HasCheckedInWithClockInSimulationModeSinceLastSpinWait = false;
                    }
                }
            });
        }

        public bool AnyCommandsHaveNotCheckedInWithClock()
        {
            bool anyUnchecked = false;
            UIHelper.RunOnGuiThread(delegate
            {
                anyUnchecked = CurrentlyExecutingCommands.Any((Command c) => c is InstrumentCommand && !(c as InstrumentCommand).HasCheckedInWithClockInSimulationModeSinceLastSpinWait);
            });
            return anyUnchecked;
        }

        public bool OtherCommandsHigherInQueue(Command command)
        {
            bool othersAheadInLine = false;
            UIHelper.RunOnGuiThread(delegate
            {
                ThreadSafeObservableCollection<Command> currentCommands = CurrentlyExecutingCommands;
                Command thisCommand = currentCommands.FirstOrDefault((Command c) => c == command);
                if (thisCommand == null || !(thisCommand is InstrumentCommand))
                {
                    othersAheadInLine = false;
                }
                else
                {
                    int myIndex = currentCommands.IndexOf(thisCommand);
                    othersAheadInLine = currentCommands.Any((Command c) => c is InstrumentCommand && (c as InstrumentCommand).Instrument == (thisCommand as InstrumentCommand).Instrument && !(c as InstrumentCommand).IgnoreBusy && currentCommands.IndexOf(c) < myIndex);
                }
            });
            if (othersAheadInLine && _timeOfLastLog.AddSeconds(5.0) < DateTime.Now)
            {
                _timeOfLastLog = DateTime.Now;
                Log.Debug("Waiting for Execute while instrument status is Busy reason: Other Commands Higher in Queue");
            }

            return othersAheadInLine;
        }

        public WorkFlowEngine(ProgramManager manager)
        {
            CurrentlyExecutingCommands = new ThreadSafeObservableCollection<Command>();
            CommandsInError = new ThreadSafeObservableCollection<WorkFlow>();
            Stack = new ConcurrentStack<WorkFlow>();
            Parameters = new Parameters();
            RuntimeInfo = new RuntimeInfo();
            ProgramManager = manager;
        }

        public Task Run(WorkFlow workflow, Parameters parameters, RuntimeInfo runtimeInfo)
        {
            RuntimeInfo = runtimeInfo;
            Parameters = parameters;
            RequestStop = false;
            PerformNextStep = false;
            IsOperating = true;
            IsPaused = false;
            StepBack = false;
            IsWaitingForAsyncCommandsToShutDown = false;
            CommandManager.InvalidateRequerySuggested();
            Application.Current.MainWindow.Focus();
            UIHelper.ForceUIToUpdate();
            Stack.Push(workflow);
            return Task.Factory.StartNew(delegate
            {
                Operate();
                Application.Current.Dispatcher.Invoke(delegate
                {
                    IsOperating = false;
                });
                foreach (Procedure procedure in ProgramManager.CurrentProgram.Procedures)
                {
                    procedure.IsActive = false;
                }
            });
        }

        private void Operate()
        {
            bool flag = true;
            while (Stack.Count > 0)
            {
                if (!StackTryPeek(out var workflow))
                {
                    Thread.Sleep(1000);
                    continue;
                }

                CurrentWorkflow = workflow;
                workflow.IsActive = true;
                AutoScrollToCurrentWorkflow(CurrentWorkflow);
                bool flag2 = false;
                if (!workflow.IsDisabledOrNotViable)
                {
                    try
                    {
                        if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is EndProgramCommand)
                        {
                            LogStart(workflow);
                            workflow.Operate(this);
                            workflow.IsActive = false;
                            workflow.Initialize();
                            while (WaitForAsyncCommands())
                            {
                                Thread.Sleep(100);
                            }

                            LogEnd(workflow);
                            foreach (WorkFlow item in Stack)
                            {
                                item.Initialize();
                                LogEnd(item);
                            }

                            Stack.Clear();
                            PerformNextStep = false;
                            IsOperating = false;
                            IsPaused = false;
                            StepBack = false;
                            return;
                        }

                        if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is EndProcedureCommand)
                        {
                            LogStart(workflow);
                            workflow.Operate(this);
                            if (ProgramManager.ProcedureStack.Count <= 0)
                            {
                                LogEnd(workflow);
                                workflow.IsActive = false;
                                workflow.Initialize();
                                foreach (WorkFlow item2 in Stack)
                                {
                                    item2.Initialize();
                                    LogEnd(item2);
                                }

                                Stack.Clear();
                                PerformNextStep = false;
                                IsOperating = false;
                                IsPaused = false;
                                StepBack = false;
                                return;
                            }

                            Procedure procedure = ProgramManager.ProcedureStack.Pop();
                            MessagingService.SafePublish(new ProcedureCompleteMessage(this, procedure.FileName, Clock.Get().Now));
                            foreach (Procedure procedure2 in ProgramManager.CurrentProgram.Procedures)
                            {
                                procedure2.IsActive = false;
                            }

                            procedure.IsActive = true;
                            WorkFlow workflow2;
                            while (StackTryPop(out workflow2) && workflow2 != procedure.WorkFlow)
                            {
                                workflow.IsActive = false;
                                LogEnd(workflow);
                                workflow2.Initialize();
                                procedure.WorkFlow.Initialize();
                                LogEnd(procedure.WorkFlow);
                            }
                        }

                        if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is PopWorkflowCommand)
                        {
                            WorkFlow workflowToPop = ((workflow as WorkflowCommandHandler).Command as PopWorkflowCommand).WorkflowToPop;
                            LogStart(workflow);
                            workflow.Operate(this);
                            WorkFlow workflow3;
                            while (StackTryPop(out workflow3) && workflow3 != workflowToPop)
                            {
                                workflow.IsActive = false;
                                LogEnd(workflow);
                                workflow3.Initialize();
                            }
                        }

                        flag2 = true;
                        if (flag && workflow.HasBreakPointSet && ProgramManager.CurrentProgram.BreakPointsAreEnabled && ProgramManager.User.Role != UserRoles.CommonUser)
                        {
                            IsPaused = true;
                            PerformNextStep = false;
                            Application.Current.Dispatcher.BeginInvoke((Action)delegate
                            {
                                Application.Current.MainWindow.Focus();
                                CommandManager.InvalidateRequerySuggested();
                            });
                        }
                        else if (ClearLookAheadOptimization(workflow, out flag2))
                        {
                            LogStart(workflow);

                            if (workflow?.Name =="Run Scheduler")
                            {
                                int ii = 0;
                            }
                            flag2 = workflow.Operate(this);
                        }

                        flag = false;
                    }
                    catch (Exception exception)
                    {
                        flag2 = new WorkFlowExceptionHandler().HandleException(workflow, exception, this);
                    }
                }
                else
                {
                    flag2 = false;
                }

                if (!flag2)
                {
                    StackTryPop(out var _);
                    LogEnd(workflow);
                }

                if (StackTryPeek(out var workflow5) && workflow5.HasBreakPointSet && ProgramManager.CurrentProgram.BreakPointsAreEnabled && ProgramManager.User.Role != UserRoles.CommonUser)
                {
                    IsPaused = true;
                    PerformNextStep = false;
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        Application.Current.MainWindow.Focus();
                        CommandManager.InvalidateRequerySuggested();
                    });
                }

                //即不是SequentialWorkflow 也不是 BranchingWorkflow，是暂停状态IsPaused  
                ///====== workflowcommandhandler 就暂停-- -while

                while (IsPaused && !PerformNextStep && !(workflow5 is SequentialWorkflow) && (!(workflow5 is BranchingWorkflow) || !(workflow5 as BranchingWorkflow).HasEvaluated))
                {
                    //暂停之后--又点击了stop 终止。 清空栈--     Stack.Clear();
                    if (RequestStop)
                    {
                        LogEnd(workflow);
                        workflow.IsActive = false;
                        workflow.Initialize();
                        foreach (WorkFlow item3 in Stack)
                        {
                            item3.Initialize();
                            item3.IsActive = false;
                            LogEnd(item3);
                        }

                        Stack.Clear();
                        IsOperating = false;
                        PerformNextStep = false;
                        IsPaused = false;
                        return;
                    }

                    if (StepBack)
                    {
                        if (StackTryPop(out var workflow6))
                        {
                            workflow5.IsActive = false;
                            AutoScrollToCurrentWorkflow(workflow6);
                            StackTryPeek(out workflow5);
                            AutoScrollToCurrentWorkflow(workflow5);
                            if (workflow5.StepBack(this))
                            {
                                StackTryPeek(out workflow5);
                                if (workflow5 != null)
                                {
                                    AutoScrollToCurrentWorkflow(workflow5);
                                    workflow5.StepBack(this);
                                }
                            }
                            else if (workflow5 is SequentialWorkflow)
                            {
                                StackTryPop(out workflow6);
                                AutoScrollToCurrentWorkflow(workflow6);
                                StackTryPeek(out workflow5);
                                if (workflow5 != null)
                                {
                                    AutoScrollToCurrentWorkflow(workflow5);
                                    workflow5.StepBack(this);
                                }
                            }
                        }

                        StepBack = false;
                    }

                    if (workflow5 != null)
                    {
                        workflow5.IsActive = true;
                    }
                    else
                    {
                        Log.Trace("NextWorkflow == null.");
                        IsPaused = false;
                        PerformNextStep = true;
                    }

                    Thread.Sleep(100);
                }

                if (!(workflow5 is SequentialWorkflow))
                {
                    PerformNextStep = false;
                }

                if (!workflow.IsAsyncronous || workflow.IsDisabled)
                {
                    workflow.IsActive = false;
                }

                if (!RequestStop)
                {
                    continue;
                }

                SequentialWorkflow sequentialWorkflow = workflow as SequentialWorkflow;
                if (sequentialWorkflow != null && sequentialWorkflow.Sequence != null)
                {
                    sequentialWorkflow.Sequence.ForEach(delegate (WorkFlow swf)
                    {
                        swf.IsActive = false;
                    });
                }

                LogEnd(workflow);
                workflow.Initialize();
                foreach (WorkFlow item4 in Stack)
                {
                    item4.Initialize();
                    LogEnd(item4);
                }

                Stack.Clear();
                IsOperating = false;
                PerformNextStep = false;
                IsPaused = false;
                return;
            }

            IsWaitingForAsyncCommandsToShutDown = true;
            Log.Trace("Leaving Operation Loop");
            if (WaitForAsyncCommands())
            {
                Log.Trace("Waiting for Async command execution to complete.");
            }

            while (WaitForAsyncCommands() || ((IEnumerable<Task>)BackgroundTasks).Any())
            {
                Thread.Sleep(500);
            }

            IsWaitingForAsyncCommandsToShutDown = false;
        }

        private bool StackTryPopMultipleTimes(out WorkFlow workflow)
        {
            if (StackTryPop(out workflow))
            {
                return true;
            }

            Log.Trace("Attempt to pop workflow from stack failed.");
            Thread.Sleep(1000);
            if (StackTryPop(out workflow))
            {
                return true;
            }

            Log.Trace("Attempt to pop workflow from stack failed.");
            Thread.Sleep(1000);
            if (StackTryPop(out workflow))
            {
                return true;
            }

            Log.Trace("Attempt to pop workflow from stack failed.");
            return false;
        }

        private bool ClearLookAheadOptimization(WorkFlow workflow, out bool result)
        {
            result = false;
            if (workflow == null)
            {
                return false;
            }

            if (workflow.OutOfSequenceExecutionContext == null)
            {
                return true;
            }

            if (CurrentlyExecutingCommandsContains(workflow.OutOfSequenceExecutionContext as Command))
            {
                while (CurrentlyExecutingCommandsContains(workflow.OutOfSequenceExecutionContext as Command))
                {
                    Thread.Sleep(100);
                }
            }

            workflow.OutOfSequenceExecutionContext = null;
            return false;
        }

        public void Stop()
        {
            RequestStop = true;
            IsPaused = false;
            IsOperating = false;
            if (CurrentWorkflow == null)
            {
                return;
            }

            CurrentWorkflow.IsInError = false;
            StopCurrentlyExecutingCommands();
            CurrentWorkflow.IsActive = false;
            CurrentWorkflow.Initialize();
            foreach (WorkFlow item in Stack)
            {
                item.Initialize();
            }

            Stack.Clear();
            PerformNextStep = false;
            IsOperating = false;
            IsPaused = false;
            ActionsToPerformOnRestart.Clear();
            ProgramManager.CancelExecutingWorkflowProcesses();
        }

        public void Pause()
        {
            IsPaused = true;
        }

        public void UnPause()
        {
            IsPaused = false;
            Task[] array = ((IEnumerable<Task>)ActionsToPerformOnRestart).ToArray();
            foreach (Task task in array)
            {
                // ActionsToPerformOnRestart.Remove(task);
                var t = task;
                ActionsToPerformOnRestart.TryTake(out t);
                task.Start();
            }
        }

        public void Push(WorkFlow workflow)
        {
            Stack.Push(workflow);
        }

        public bool StackTryPeek(out WorkFlow workflow)
        {
            if (Stack.TryPeek(out workflow))
            {
                return true;
            }

            Log.Trace("Workflow Stack Empty");
            return false;
        }

        public bool StackTryPop(out WorkFlow workflow)
        {
            if (Stack.TryPop(out workflow))
            {
                return true;
            }

            Log.Trace("Workflow Stack Empty");
            return false;
        }

        public void PublishError(string value, Exception exception, Command command)
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            MessagingService.SafePublish(new ProgramErrorMessage(this, value, exception, command));
        }

        public void PublishPauseNotification()
        {
            Log.Trace("Sending Pause Notification");
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            try
            {
                MessagingService.SafePublish(new ProgramPauseMessage(this));
            }
            catch (Exception ex)
            {
                Log.Trace(LanguageManager.Instance.GetLangValue("Error during pause notification:") + ex.Message);
            }

            Log.Trace("Pause Notification Complete");
        }

        public void PublishStopNotification()
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            MessagingService.SafePublish(new ProgramStopMessage(this));
        }

        public void PublishStartNotification()
        {
            Log.Trace("Publishing Start Notification");
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            try
            {
                MessagingService.SafePublish(new ProgramRunMessage(this));
            }
            catch (Exception ex)
            {
                Log.LogException(ex, LanguageManager.Instance.GetLangValue("Publishing start nofitication failed."));
                Log.Trace(LanguageManager.Instance.GetLangValue("Error while publishing start notification:") + ex.Message);
            }

            Log.Trace("Start Notification Complete");
        }

        public void PublishStepNotification()
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            MessagingService.SafePublish(new ProgramStepMessage(this));
        }

        public void PublishStepBackNotification()
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            MessagingService.SafePublish(new ProgramStepBackMessage(this));
        }

        public void PublishIgnoreNotification()
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            MessagingService.SafePublish(new IgnoreErrorMessage(this));
        }

        public void PublishRetryNotification()
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            MessagingService.SafePublish(new RetryErrorMessage(this));
        }

        public void PublishModifyNotification()
        {
            if (MessagingService == null)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }

            MessagingService.SafePublish(new ModifyErrorMessage(this));
        }

    

        public void FindCurrenWorkflow()
        {
            Application.Current.Dispatcher.Invoke(delegate
            {
                try
                {
                    List<object> list = null;
                    list = CommandsInError.Cast<object>().Concat(CurrentlyExecutingCommands).ToList();
                    if (CurrentWorkflow != null && !list.Contains(CurrentWorkflow))
                    {
                        list.Insert(0, CurrentWorkflow);
                    }

                    if (list.Count() > 0)
                    {
                        if (WorkflowFindIndex >= list.Count())
                        {
                            WorkflowFindIndex = 0;
                        }

                        try
                        {
                            object source = list[WorkflowFindIndex];
                            ValidationError validationError = new ValidationError();
                            validationError.Source = source;
                            validationError.Find();
                        }
                        catch (Exception exception)
                        {
                            Log.LogException(exception, LanguageManager.Instance.GetLangValue("Workflow engine - FindCurrentWorkflow"));
                        }

                        WorkflowFindIndex++;
                    }
                    else if (ProgramManager.ProcedureStack.Count > 0)
                    {
                        ValidationError validationError2 = new ValidationError();
                        validationError2.Source = CurrentWorkflow;
                        validationError2.Find();
                    }
                }
                catch (Exception exception2)
                {
                    Log.LogException(exception2, LanguageManager.Instance.GetLangValue("Workflow engine - FindCurrentWorkflow"));
                }
            });
        }

        public void CancelCommand(Command command)
        {
            if (System.Windows.MessageBox.Show("Warning! Canceling some active command can have complex and unintended consequences, and may cause the run to become unstable or invalid.  Use with caution! Continue with cancel?", "Warning! Are you sure?", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
            {
                command.RequestStop();
                if (LogCurrentlyExecutingCommand)
                {
                    Log.WriteLine("WorkFlowEngine - Removing command from CurrentlyExecutingCommands. Name: '" + command.Name + "' Description: '" + command.Description + "'");
                }

                RemoveFromCurrentlyExecutingCommands(command);
                if (LogCurrentlyExecutingCommand)
                {
                    Log.WriteLine("WorkFlowEngine - Successfully removed command from CurrentlyExecutingCommands. Name: '" + command.Name + "' Description: '" + command.Description + "'");
                }
            }
        }

        public void RemoveFromCurrentlyExecutingCommands(Command command)
        {
            if (command is InstrumentCommand)
            {
                Instrument instrument = (command as InstrumentCommand).Instrument;
                try
                {
                    lock (instrument.AsyncCommandListLock)
                    {
                        InstrumentCommand instrumentCommand = instrument.AsyncCommandsInOrder.FirstOrDefault();
                        if (instrumentCommand != null)
                        {
                            _ = instrumentCommand.InstrumentInstanceName + " " + instrumentCommand.Name;
                        }

                        instrument.AsyncCommandsInOrder.Remove(command as InstrumentCommand);
                    }
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, LanguageManager.Instance.GetLangValue("Failed to dequeue command."));
                }
            }

            if (!RemoveCommand(command))
            {
                Log.Trace("First attempt failed on remove currently execting command: " + command.Description);
                Thread.Sleep(500);
                RemoveCommand(command);
            }
        }

        public void RemoveBackroundTask(Task task)
        {
            bool removed = BackgroundTasks.TryTake(out task);
            if (removed)
            {
                return;
            }

            Log.Trace("First attempt failed on remove backround task.");
            Thread.Sleep(500);
            UIHelper.QueueOnGuiThread(delegate
            {
                removed = BackgroundTasks.TryTake(out task);
                if (!removed)
                {
                    Log.Trace("Could not remove background task.");
                }
            });
        }


        private void ShowCurrentCommand(WorkFlow workFlow)
        {
            try
            {
                if (ProgramManager == null)
                {
                    ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }

                if (DocumentManager == null)
                {
                    DocumentManager = BootStrapper.GetInstance<DocumentManager>();
                }

                Procedure document = ProgramManager.ProcedureStack.Peek();
                DocumentManager.OpenDocument(document);
                if (workFlow != null)
                {
                    AutoScrollToCurrentWorkflow(workFlow);
                }
            }
            catch
            {
            }
        }

        private void AutoScrollToCurrentWorkflow(WorkFlow workflow)
        {
            if (ProgramManager.CurrentProgram.DisableAutoScroll && !IsPaused)
            {
                return;
            }

            Application.Current.Dispatcher.Invoke(delegate
            {
                try
                {
                    foreach (WorkFlowView cachedView in ProgramManager.ProcedureStack.Peek().GetCachedViews())
                    {
                         cachedView.ScrollWorkflowIntoView(workflow);
                    }
                }
                catch
                {
                }
            });
        }

        private void LogStart(WorkFlow workflow)
        {
            if (workflow is SequentialWorkflow || workflow is ActionWorkflow || workflow.SkipLogging || (workflow is BranchingWorkflow && (workflow as BranchingWorkflow).HasEvaluated))
            {
                return;
            }

            Instrument instrument = null;
            if (!(workflow is WorkflowCommandHandler) || !((workflow as WorkflowCommandHandler).Command is EmptyCommand))
            {
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is InstrumentCommand)
                {
                    instrument = ((workflow as WorkflowCommandHandler).Command as InstrumentCommand).Instrument;
                }

                string text = ((instrument != null) ? $"Start - {instrument.InstanceName} - {workflow.Name}" : ((!(workflow is CallProcedureWorkflow)) ? $"Start {workflow.Name}" : $"Start {workflow.Name} {(workflow as CallProcedureWorkflow).ProcedureName}"));
              
                if (!workflow.SkipLogging) //&& workflow?.Name != "Run Scheduler"
                {
                    Log.LogWorkflow(workflow.Name, workflow.Guid, text);
                }
            }
        }

        private void LogTryPop()
        {
            Log.Write(EventType.Workflow, "Trying to pop next workflow from stack" + Environment.NewLine);
        }

        private void LogPopped(WorkFlow workflow)
        {
            if (workflow is SequentialWorkflow || workflow is ActionWorkflow || workflow is BranchingWorkflow)
            {
                Log.Write(EventType.Workflow, workflow.Name + "," + workflow.Guid + ", Popped " + workflow.Name + Environment.NewLine);
                return;
            }

            Instrument instrument = null;
            if (!(workflow is WorkflowCommandHandler) || !((workflow as WorkflowCommandHandler).Command is EmptyCommand))
            {
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is InstrumentCommand)
                {
                    instrument = ((workflow as WorkflowCommandHandler).Command as InstrumentCommand).Instrument;
                }

                string text = ((instrument != null) ? $"Popped - {instrument.InstanceName} - {workflow.Name}" : ((!(workflow is CallProcedureWorkflow)) ? $"Popped {workflow.Name}" : $"Popped {workflow.Name} {(workflow as CallProcedureWorkflow).ProcedureName}"));
                Log.Write(EventType.Workflow, workflow.Name + "," + workflow.Guid + "," + text + Environment.NewLine);
            }
        }

        private void LogEnd(WorkFlow workflow)
        {
            if (workflow is SequentialWorkflow || workflow is ActionWorkflow || workflow.SkipLogging || (workflow is BranchingWorkflow && (workflow as BranchingWorkflow).HasEvaluated))
            {
                return;
            }

            Instrument instrument = null;
            if (!(workflow is WorkflowCommandHandler) || !((workflow as WorkflowCommandHandler).Command is EmptyCommand))
            {
                if (workflow is WorkflowCommandHandler && (workflow as WorkflowCommandHandler).Command is InstrumentCommand)
                {
                    instrument = ((workflow as WorkflowCommandHandler).Command as InstrumentCommand).Instrument;
                }

                Log.LogWorkflow(text: (instrument != null) ? $"End - {instrument.InstanceName} - {workflow.Name}" : ((!(workflow is CallProcedureWorkflow)) ? $"End - {workflow.Name}" : $"End {workflow.Name} {(workflow as CallProcedureWorkflow).ProcedureName}"), item: workflow.Name, guid: workflow.Guid);
            }
        }

    }
}
