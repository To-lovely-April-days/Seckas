using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace BioFoundry.ApplicationManager.Validates
{
    public class ValidationError : BindableBase
    {

      private ProgramManager ProgramManager;


        private string _Message;
        public string Message
        {
            get
            {
                return _Message;
            }
            set
            {
              SetProperty(ref _Message, value);
            }
        }
         
        private object _Source;
        public object Source
        {
            get
            {
                return _Source;
            }
            set
            {
                SetProperty(ref _Source, value);
            }
        }
         

        public ValidationError(string message, object source)
        {
            Message = message;
            Source = source;
        }

        public ValidationError()
        {
        }


        public void Find()
        {
            DocumentManager instance = BootStrapper.GetInstance<DocumentManager>();
            SelectionManager instance2 = BootStrapper.GetInstance<SelectionManager>();
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }

            if (Source is IDocument)
            {
                instance.OpenDocument(Source as IDocument);
            }
            else if (Source is WorkFlow)
            {
                Procedure procedure = GetProcedure(Source as WorkFlow, ProgramManager.CurrentProgram);
                if (procedure != null)
                {
                    instance.OpenDocument(procedure);
                    ScrollToWorkflow(procedure, Source as WorkFlow);
                }
            }
            else
            {
                if (Source is Command)
                {
                    Procedure procedure2 = GetProcedure(Source as Command, ProgramManager.CurrentProgram);
                    if (procedure2 != null)
                    {
                        instance.OpenDocument(procedure2);
                    }

                    object workflowCommandHandler = GetWorkflowCommandHandler(Source as Command, ProgramManager.CurrentProgram);
                    if (!(workflowCommandHandler is IDocument))
                    {
                        instance2.Select(this, workflowCommandHandler);
                        ScrollToWorkflow(procedure2, workflowCommandHandler as WorkFlow);
                    }

                    return;
                }

                if (Source is Control)
                {
                    //Screen screen = ProgramManager.CurrentProgram.Screens.FirstOrDefault((Screen s) => s.Controls.Contains(Source as Control));
                    //if (screen != null)
                    //{
                    //    instance.OpenDocument(screen);
                    //}
                }
                else
                {
                    if (Source is VariableBase)
                    {
                        if (ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == (Source as VariableBase) ?.Name))
                        {
                            instance2.Select(this, Source);
                            return;
                        }

                        IEnumerable<WorkFlow> enumerable = ProgramManager.CurrentProgram.Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildrenRecursive());
                        WorkFlow workFlow = enumerable.Where((WorkFlow w) => w is WorkflowCommandHandler && ((w as WorkflowCommandHandler).Command.InputParameters.Variables.Contains(Source) || (w as WorkflowCommandHandler).Command.OutputParameters.Variables.Contains(Source))).FirstOrDefault() ;
                        if (workFlow == null)
                        {
                            List<WorkFlow> list = new List<WorkFlow>();
                            foreach (WorkFlow item in enumerable)
                            {
                                foreach (WorkFlow child in GetChildren(item))
                                {
                                    list.Add(child);
                                }
                            }

                            workFlow = list.Where((WorkFlow w) => w is WorkflowCommandHandler && ((w as WorkflowCommandHandler).Command.InputParameters.Variables.Contains(Source) || (w as WorkflowCommandHandler).Command.OutputParameters.Variables.Contains(Source))).FirstOrDefault() !;
                        }

                        Procedure procedure3 = GetProcedure(workFlow, ProgramManager.CurrentProgram);
                        if (procedure3 != null)
                        {
                            instance.OpenDocument(procedure3);
                            ScrollToWorkflow(procedure3, workFlow);
                        }

                        instance2.Select(this, workFlow);
                        return;
                    }

                    if (Source is Process)
                    {
                        ProgramManager.SetCurrentTab(2);
                    }
                }
            }

            if (!(Source is IDocument))
            {
                instance2.Select(this, Source);
            }
        }

        private void ScrollToWorkflow(Procedure procedure, WorkFlow workflow)
        {
            Application.Current.Dispatcher.Invoke(delegate
            {
                try
                {
                  //  (procedure.GetView(ViewContext.Control) as WorkFlowView).ScrollWorkflowIntoView(workflow);
                }
                catch (Exception exception)
                {
                    Log.LogException(exception, "ScrollToWorkflow");
                }
            });
        }

        private WorkflowCommandHandler GetWorkflowCommandHandler(Command command, Program program)
        {
            if (command == null || program == null)
            {
                return null;
            }

            Procedure procedure = GetProcedure(command, program);
            return GetChildren(procedure.WorkFlow).FirstOrDefault((WorkFlow c) => c is WorkflowCommandHandler && (c as WorkflowCommandHandler).Command == command) as WorkflowCommandHandler;
        }

        private Procedure GetProcedure(WorkFlow workFlow, Program program)
        {
            if (workFlow == null)
            {
                return null;
            }

            while (workFlow.Parent != null)
            {
                workFlow = workFlow.Parent;
            }

            return program.Procedures.FirstOrDefault((Procedure p) => p.WorkFlow == workFlow);
        }

        private Procedure GetProcedure(Command command, Program program)
        {
            foreach (Procedure procedure in program.Procedures)
            {
                if (GetChildren(procedure.WorkFlow).Any((WorkFlow w) => w is WorkflowCommandHandler && (w as WorkflowCommandHandler).Command == command))
                {
                    return procedure;
                }
            }

            return null;
        }

        private Procedure GetProcedure(Script script, Program program)
        {
            foreach (Procedure procedure in program.Procedures)
            {
                if (GetChildren(procedure.WorkFlow).Any((WorkFlow w) => w is RunScriptWorkflow && (w as RunScriptWorkflow).ScriptName == script.Name))
                {
                    return procedure;
                }
            }

            return null;
        }

        private IEnumerable<WorkFlow> GetChildren(WorkFlow workFlow)
        {
            List<WorkFlow> list = new List<WorkFlow>();
            foreach (WorkFlow child in workFlow.GetChildren())
            {
                list.Add(child);
                list.AddRange(GetChildren(child));
            }

            return list;
        }
    }
}
