using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace BioFoundry.ApplicationManager.Engine
{
    internal class WorkFlowExceptionHandler
    {
        private ProgramManager ProgramManager;

        private DocumentManager DocumentManager;

        private ErrorDirectory ErrorDirectory;

        private static object locker = new object();

        public void ShowCurrentCommand(WorkFlow workFlow)
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (DocumentManager == null)
            {
                DocumentManager = BootStrapper.GetInstance<DocumentManager>();
            }
            if (ErrorDirectory == null)
            {
                ErrorDirectory = BootStrapper.GetInstance<ErrorDirectory>();
            }
            Procedure document = ProgramManager.ProcedureStack.Peek();
            DocumentManager.OpenDocument(document);
            AutoScrollToCurrentWorkflow(workFlow);
        }

        public bool HandleException(WorkFlow workFlow, Exception exception, WorkFlowEngine engine)
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (DocumentManager == null)
            {
                DocumentManager = BootStrapper.GetInstance<DocumentManager>();
            }
            if (ErrorDirectory == null)
            {
                ErrorDirectory = BootStrapper.GetInstance<ErrorDirectory>();
            }
            bool result = false;
            ProgramManager.BringBioFoundryToFront();
            string name = workFlow.Name;
            string guid = workFlow.Guid;
            if (workFlow is WorkflowCommandHandler && (workFlow as WorkflowCommandHandler).Command != null)
            {
                name = (workFlow as WorkflowCommandHandler).Command.Name;
                guid = (workFlow as WorkflowCommandHandler).Command.Guid;
            }
            lock (locker)
            {
                ProgramManager.CurrentProgram.SaveVariableStateOnError();
            }
            if (workFlow.HaltOnError)
            {
                Log.LogError(workFlow.Name, workFlow.Guid, "Halting because of Error: " + exception.Message);
                Instrument instrument = null;
                Command command = null;
                bool flag = false;
                if (workFlow is WorkflowCommandHandler)
                {
                    command = (workFlow as WorkflowCommandHandler).Command;
                    if (command is InstrumentCommand)
                    {
                        instrument = ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i.InstanceName == (command as InstrumentCommand).InstrumentInstanceName).FirstOrDefault();
                        if (instrument != null)
                        {
                            Log.LogError(name, guid, "Processing Error on " + instrument.Name);
                            instrument.HandleErrorBeforeUserNotification(command as InstrumentCommand);
                            flag = true;
                        }
                        else
                        {
                            Log.LogError(name, guid, "Could not run instrument error handler since an instrument by the name " + (command as InstrumentCommand).InstrumentInstanceName + " was not found.");
                        }
                    }
                }
                ShowCurrentCommand(workFlow);
                if (!engine.CommandsInError.Contains(workFlow))
                {
                    engine.CommandsInError.Add(workFlow);
                }
                workFlow.IsInError = true;
                if (workFlow.RunScriptOnError)
                {
                    new ScriptService().RunScriptOnError(workFlow.ScriptToRunOnError);
                }
                engine.PublishError(exception.Message, exception, (workFlow is WorkflowCommandHandler) ? (workFlow as WorkflowCommandHandler).Command : null);
                ProgramManager.RuntimeExceptionResponse runtimeExceptionResponse = ProgramManager.RuntimeExceptionResponse.Abort;
                if (flag && !instrument.RetryFlag)
                {
                    switch (ErrorDirectory.RecordErrorAndGetRule(instrument, command, exception.Message).Action)
                    {
                        case ErrorAction.Ignore:
                            Log.LogError(name, guid, "Error Directory has a rule for this error. Error is being ignored.");
                            runtimeExceptionResponse = ProgramManager.RuntimeExceptionResponse.Ignore;
                            break;
                        case ErrorAction.Retry:
                            Log.LogError(name, guid, "Error Directory has a rule for this error. Command is being retried.");
                            runtimeExceptionResponse = ProgramManager.RuntimeExceptionResponse.Retry;
                            instrument.RetryFlag = true;
                            break;
                        case ErrorAction.AlertUser:
                            runtimeExceptionResponse = ProgramManager.GetResponseToException(exception, workFlow, ErrorDirectory.SelectedRecord.UserNotes);
                            break;
                        default:
                            throw new InvalidOperationException("ErrorRule.Action is invalid");
                    }
                }
                else
                {
                    runtimeExceptionResponse = ProgramManager.GetResponseToException(exception, workFlow);
                }
                if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Continue)
                {
                    Log.LogError(name, guid, "User has elected to execute the continue action.");
                    result = true;
                    try
                    {
                        if (flag && instrument != null && command != null && command is InstrumentCommand)
                        {
                            instrument.HandleErrorAfterUserNotification(command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Continue);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.LogError(name, guid, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:") + ex.Message);
                        Log.LogException(exception, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:"));
                    }
                    if (workFlow is WorkflowCommandHandler)
                    {
                        (workFlow as WorkflowCommandHandler).OperationIsContinue = true;
                    }
                    if (engine.CommandsInError.Contains(workFlow))
                    {
                        engine.CommandsInError.Remove(workFlow);
                    }
                    workFlow.IsInError = false;
                    engine.PublishRetryNotification();
                }
                if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Retry)
                {
                    Log.LogError(name, guid, "User has elected to retry.");
                    result = true;
                    try
                    {
                        if (flag && instrument != null && command != null && command is InstrumentCommand)
                        {
                            instrument.HandleErrorAfterUserNotification(command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Retry);
                        }
                    }
                    catch (Exception ex2)
                    {
                        Log.LogError(name, guid, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:") + ex2.Message);
                        Log.LogException(exception, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:"));
                    }
                    if (engine.CommandsInError.Contains(workFlow))
                    {
                        engine.CommandsInError.Remove(workFlow);
                    }
                    workFlow.IsInError = false;
                    engine.PublishRetryNotification();
                }
                if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Ignore)
                {
                    Log.LogError(name, guid, "User has elected to ignore.");
                    result = false;
                    workFlow.IsActive = false;
                    try
                    {
                        if (flag && instrument != null && command != null && command is InstrumentCommand)
                        {
                            instrument.HandleErrorAfterUserNotification(command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Ignore);
                        }
                    }
                    catch (Exception ex3)
                    {
                        Log.LogError(name, guid, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:") + ex3.Message);
                        Log.LogException(exception, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:"));
                    }
                    if (engine.CommandsInError.Contains(workFlow))
                    {
                        engine.CommandsInError.Remove(workFlow);
                    }
                    workFlow.IsInError = false;
                    engine.PublishIgnoreNotification();
                }
                if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Abort)
                {
                    Log.LogError(name, guid, "User has elected to abort.");
                    try
                    {
                        if (flag && instrument != null && command != null && command is InstrumentCommand)
                        {
                            instrument.HandleErrorAfterUserNotification(command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Abort);
                        }
                    }
                    catch (Exception ex4)
                    {
                        Log.LogError(name, guid, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:") + ex4.Message);
                        Log.LogException(exception, LanguageManager.Instance.GetLangValue("Error during driver handling of user response to error:"));
                    }
                    if (engine.CommandsInError.Contains(workFlow))
                    {
                        engine.CommandsInError.Remove(workFlow);
                    }
                    workFlow.IsInError = false;
                    engine.StopCurrentlyExecutingCommands();
                    while (engine.WaitForAsyncCommands())
                    {
                        Thread.Sleep(100);
                    }
                    workFlow.IsActive = false;
                    workFlow.Initialize();
                    foreach (WorkFlow item in engine.Stack)
                    {
                        item.Initialize();
                    }
                    engine.Stack.Clear();
                    engine.PerformNextStep = false;
                    engine.IsOperating = false;
                    engine.IsPaused = false;
                    ProgramManager.CancelExecutingWorkflowProcesses();
                    result = false;
                }
                if (runtimeExceptionResponse == ProgramManager.RuntimeExceptionResponse.Modify)
                {
                    Log.LogError(name, guid, "User has elected to modify the workflow.");
                    if (flag && instrument != null && command != null && command is InstrumentCommand)
                    {
                        instrument.HandleErrorAfterUserNotification(command as InstrumentCommand, ProgramManager.RuntimeExceptionResponse.Modify);
                    }
                    engine.Pause();
                    result = true;
                    engine.PublishModifyNotification();
                }
                ProgramManager.BringBioFoundryToFront();
            }
            else
            {
                Log.Trace("Halt on error = false");
                if (!string.IsNullOrWhiteSpace(workFlow.MapErrorToVariableName) && workFlow.MapErrorToVariable)
                {
                    Log.LogError(workFlow.Name, workFlow.Guid, "An error has been encountered, but will be handled by program: " + Environment.NewLine + exception.Message);
                    Log.LogError(workFlow.Name, workFlow.Guid, "Mapping Error to " + workFlow.MapErrorToVariableName);
                    VariableBase variableBase = engine.Parameters.Variables.FirstOrDefault((VariableBase v) => v.Name == workFlow.MapErrorToVariableName);
                    Exception ex5 = null;
                    if (variableBase == null)
                    {
                        ex5 = new InvalidOperationException(workFlow.MapErrorToVariableName + " is not a variable. Can not map error message.");
                    }
                    if (!(variableBase is StringVariable))
                    {
                        ex5 = new InvalidOperationException("Can not map error to a non text variable.");
                    }
                    if (ex5 != null)
                    {
                        Log.LogError(workFlow.Name, workFlow.Guid, "Error while mapping error text to " + workFlow.MapErrorToVariableName + ex5.Message);
                        throw ex5;
                    }
                    variableBase.BaseValue = exception.Message;
                }
                if (workFlow.PublishError)
                {
                    engine.PublishError(exception.Message, exception, (workFlow is WorkflowCommandHandler) ? (workFlow as WorkflowCommandHandler).Command : null);
                }
            }
            return result;
        }

        private void AutoScrollToCurrentWorkflow(WorkFlow workflow)
        {
            if (!ProgramManager.CurrentProgram.DisableAutoScroll)
            {
                Application.Current.Dispatcher.Invoke(delegate
                {
                  // (ProgramManager.ProcedureStack.Peek().GetView(ViewContext.Control) as WorkFlowView).ScrollWorkflowIntoView(workflow);
                });
            }
        }
    }
}
