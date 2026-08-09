using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class WorkflowProcess : Process
    {

        private WorkflowProcessType _Type;
        public WorkflowProcessType Type
        {
            get
            {
                return _Type;
            }
            set
            {
               SetProperty(ref _Type, value);
            }
        }

        private Parameters _Parameters;
        public Parameters Parameters
        {
            get
            {
                return _Parameters;
            }
            set
            {
             SetProperty(ref _Parameters, value);
            }
        }

        private string _Target;
        public string Target
        {
            get
            {
                return _Target;
            }
            set
            {
                SetProperty(ref _Target, value);
            }
        }

        [XmlIgnore]
        public string ItemDescription
        {
            get
            {
                if (Type == WorkflowProcessType.Procedure)
                {
                    return "Procedure Name";
                }

                if (Type == WorkflowProcessType.Screen)
                {
                    return "Screen Name";
                }

                if (Type == WorkflowProcessType.Trigger)
                {
                    return "Trigger";
                }

                return "Script Name";
            }
        }
         
        private string _ItemName;
        public string ItemName
        {
            get
            {
                return _ItemName;
            }
            set
            {
                if (_ItemName != value)
                {
                    LogChange(ItemDescription, _ItemName, value);
                    SetProperty(ref _ItemName, value);
                    base.Name = ((Type == WorkflowProcessType.Trigger) ? "Trigger: " : "Run ") + ItemName;
                    Unsave();
                }
            }
        }

        public ObservableCollection<string> Options
        {
            get
            {
                if (Type == WorkflowProcessType.Procedure)
                {
                    return new ObservableCollection<string>(base.ProgramManager.CurrentProgram.Procedures.Select((Procedure p) => p.Title));
                }

                //todo:script screen 暂时不考虑
                //if (Type == WorkflowProcessType.Screen)
                //{
                //    return new ObservableCollection<string>(base.ProgramManager.CurrentProgram.Screens.Select((Screen p) => p.Title));
                //}

                //if (Type == WorkflowProcessType.Script)
                //{
                //    return new ObservableCollection<string>(base.ProgramManager.CurrentProgram.Scripts.Select((Script p) => p.Title));
                //}

                return GetTriggers();
            }
        }

        public override object PropertiesView => new WorkflowProcessPropertiesView
        {
            DataContext = this
        };

        private ObservableCollection<string> GetTriggers()
        {
            return new ObservableCollection<string>();
        }

        public WorkflowProcess()
        {
            Parameters = new Parameters();
        }

        public override Process Clone(bool isMove)
        {
            return new WorkflowProcess
            {
                Name = base.Name,
                ItemName = ItemName,
                Type = Type,
                Target = Target,
                Parameters = Parameters.Clone(),
                ImageSource = base.ImageSource
            };
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.Name = "Run " + ItemName;
            //todo:script screen 暂时不考虑
            //if (Type == WorkflowProcessType.Screen)
            //{
            //    string startProcedureName = "ShowScreen." + ItemName;
            //    if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            //    {
            //        ShowScreenWorkflow showScreenWorkflow = new ShowScreenWorkflow();
            //        showScreenWorkflow.ScreenName = ItemName;
            //        CreateProcedure(startProcedureName).AddWorkflow(showScreenWorkflow);
            //    }
            //}
            //else if (Type == WorkflowProcessType.Script)
            //{
            //    string startProcedureName2 = "RunScript." + ItemName;
            //    if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName2))
            //    {
            //        RunScriptWorkflow runScriptWorkflow = new RunScriptWorkflow();
            //        runScriptWorkflow.ScriptName = ItemName;
            //        CreateProcedure(startProcedureName2).AddWorkflow(runScriptWorkflow);
            //    }
            //}
        }

        public override List<string> GetRunProcedureNames()
        {
            string name;
            if (Type == WorkflowProcessType.Procedure)
            {
                name = ItemName;
            }
            else if (Type == WorkflowProcessType.Screen)
            {
                name = "ShowScreen." + ItemName;
            }
            else
            {
                name = "RunScript." + ItemName;
            }

            if (!base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == name))
            {
                throw new InvalidOperationException(Type.ToString() + " WorkflowProcess - Could not find a procedure named " + name);
            }

            return new List<string> { name };
        }

        public void ExecuteDelegate(object argument)
        {
            if (Type != WorkflowProcessType.Trigger)
            {
                return;
            }

            WorkcellProcess workcellProcess = null;
            workcellProcess = ((!(base.Parent is WorkcellProcess)) ? (base.Parent.Parent as WorkcellProcess) : (base.Parent as WorkcellProcess));
            foreach (Process subProcess in workcellProcess.SubProcesses)
            {
                if (subProcess is PlateProcess)
                {
                    MatchProcess(subProcess as PlateProcess);
                }
            }
        }

        private void MatchProcess(PlateProcess plateProcess)
        {
            foreach (Process subProcess in plateProcess.SubProcesses)
            {
                if (subProcess is InstrumentProcess)
                {
                    (subProcess as InstrumentProcess).CheckTrigger(ItemName);
                }
            }
        }

        public WorkFlow GetWorkflowToRun()
        {
            if (Type == WorkflowProcessType.Trigger)
            {
                return new ActionWorkflow(ExecuteDelegate, null);
            }

            string name;
            if (Type == WorkflowProcessType.Procedure)
            {
                name = ItemName;
            }
            else if (Type == WorkflowProcessType.Screen)
            {
                name = "ShowScreen." + ItemName;
            }
            else
            {
                name = "RunScript." + ItemName;
            }

            if (!base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == name))
            {
                throw new InvalidOperationException(Type.ToString() + " WorkflowProcess - Could not find a procedure named " + name);
            }

            return new CallProcedureWorkflow
            {
                ProcedureName = name
            };
        }
         
        protected override ProcessStatus GetStatusInternal()
        {
            base.ProcessStatusRecordManager.AddOrSetStatus(this, ProcessStatus.NotApplicable, "Only option for this process");
            return ProcessStatus.NotApplicable;
        }
    }
}
