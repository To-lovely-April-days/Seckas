using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class LookAheadManager : IPartImportsSatisfiedNotification
    {
        private ProgramManager ProgramManagerPrivate;

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public void OnImportsSatisfied()
        {
        }

        public void SetContextsToNull()
        {
            foreach (Procedure procedure in ProgramManager.CurrentProgram.Procedures)
            {
                WorkFlow workFlow = procedure.WorkFlow;
                foreach (WorkFlow item in GetChildren(workFlow).ToList())
                {
                    item.OutOfSequenceExecutionContext = null;
                }
            }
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

        public void LookAhead()
        {
            List<string> list = new List<string>();
            foreach (WorkcellProcess allRunningAssay in ProgramManager.CurrentProgram.ScheduleDataTableManager.GetAllRunningAssays())
            {
                foreach (PlateProcess subProcess in allRunningAssay.SubProcesses)
                {
                    foreach (Process subProcess2 in ProcessDataHelper.GetSubProcesses(subProcess))
                    {
                        foreach (string lookAheadProcedureName in subProcess2.GetLookAheadProcedureNames())
                        {
                            list.Add(lookAheadProcedureName);
                        }
                    }
                }
            }
            foreach (string name in list)
            {
                Procedure procedure = ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == name).FirstOrDefault();
                if (procedure == null)
                {
                    throw new InvalidOperationException("Look Ahead Manager couldn't find a procedure named " + name);
                }
                foreach (WorkFlow item in ((procedure.WorkFlow as SequentialWorkflow) ?? throw new InvalidOperationException("Look Ahead Manager couldn't access the sequential workflow in procedure " + procedure.Title)).Sequence)
                {
                    if (item.CanBeExecutedOutOfSequence && item.OutOfSequenceExecutionContext == null)
                    {
                        Execute(item);
                    }
                }
            }
        }

        private void Execute(WorkFlow workflow)
        {
            if (!(workflow is WorkflowCommandHandler) || !((workflow as WorkflowCommandHandler).Command is InstrumentCommand) || ((workflow as WorkflowCommandHandler).Command as InstrumentCommand).Instrument.Status == InstrumentStatus.Ready)
            {
                bool isAsyncronous = workflow.IsAsyncronous;
                workflow.IsAsyncronous = true;
                workflow.Operate(ProgramManager.Engine);
                workflow.IsAsyncronous = isAsyncronous;
                if (!(workflow is WorkflowCommandHandler))
                {
                    throw new InvalidOperationException("Look Ahead Manager error: at this time, only WorkFlowCommandHandlers can be used in look ahead optimizations. The workflow '" + workflow.ToString() + "' is not valid.");
                }
                workflow.OutOfSequenceExecutionContext = (workflow as WorkflowCommandHandler).Command;
            }
        }
    }
}
