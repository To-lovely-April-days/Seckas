 
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler.Sequences; 
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

namespace BioFoundry.LiquidHandler.Processes
{
    public class SequenceProcess : InstrumentProcess
    {
        public ObservableCollection<Sequence> Sequences
        {
            get
            {
                return this.SequencesPrivate;
            }
            set
            {
                bool flag = this.SequencesPrivate != value;
                if (flag)
                {
                    this.SequencesPrivate = value;
                    this.OnPropertyChanged("Sequences");
                }
            }
        }
        private ObservableCollection<Sequence> SequencesPrivate = new ObservableCollection<Sequence>();

        public SequenceProcess()
        {
            this.Category = (ProcessCategory)0;
            ((Process)this).Name = "Run Sequence";
            ObservableCollection<ProcessExecutionStrategy> observableCollection1 = new ObservableCollection<ProcessExecutionStrategy>();
            ProcessExecutionStrategy executionStrategy = new ProcessExecutionStrategy();
            executionStrategy.Name = "Default";
            executionStrategy.Description = "Executes the process.";
            Parameters parameters = new Parameters();
            ObservableCollection<VariableBase> observableCollection2 = new ObservableCollection<VariableBase>();
            StringVariable stringVariable = new StringVariable("Sequence Name");
            ((VariableBase)stringVariable).HelpText = "The name of the sequence with which this process is associated";
            observableCollection2.Add((VariableBase)stringVariable);
            parameters.Variables = observableCollection2;
            executionStrategy.Parameters = parameters;
            observableCollection1.Add(executionStrategy);
            this.Strategies = observableCollection1;
            ((Process)this).ExecutionTimeSeconds = 5.0;
            ((Process)this).RobotGetTimeInSeconds = 0.0;
            ((Process)this).RobotPutTimeInSeconds = 0.0;
        }

        public override void OnBeginProgramUpdate(Program program)
        {
            base.OnBeginProgramUpdate(program);
            if (!base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Plate On " + base.InstrumentInstanceName))
            {
                base.ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Plate On " + base.InstrumentInstanceName));
            }
            string startProcedureName = base.InstrumentInstanceName + "." + base.Name + ".Start";
            if (!program.Procedures.Any((Procedure p) => p.Title == startProcedureName))
            {
                Procedure procedure = Procedure.Create(startProcedureName, program, open: false);
                InstrumentCommand instrumentCommand = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Run Sequence Activities").CreateNewInstance() as InstrumentCommand;
                instrumentCommand.InputParameters.Variables.First((VariableBase v) => v.Name == "Sequence Name").BaseValue = "{Sequence Name}";
                instrumentCommand.IsAsyncronous = true;
                procedure.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand
                });
            }
            string endProcedureName = base.InstrumentInstanceName + "." + base.Name + ".End";
            if (!program.Procedures.Any((Procedure p) => p.Title == endProcedureName))
            {
                Procedure procedure2 = Procedure.Create(endProcedureName, program, open: false);
                InstrumentCommand instrumentCommand2 = base.Instrument.Commands.First((InstrumentCommand c) => c.Name == "Run Sequence Activities").CreateNewInstance() as InstrumentCommand;
                instrumentCommand2.InputParameters.Variables.First((VariableBase v) => v.Name == "Sequence Name").BaseValue = "{Sequence Name}";
                instrumentCommand2.IsAsyncronous = true;
                procedure2.AddWorkflow(new WorkflowCommandHandler
                {
                    Command = instrumentCommand2
                });
            }
        }
        protected override ProcessStatus GetStatusInternal()
        {
            SequenceBasedLiquidHandlerInstrument instrument = this.Instrument as SequenceBasedLiquidHandlerInstrument;
            SequenceManager sequenceManager = instrument.SequenceManager;
            if (sequenceManager == null)
                throw new InvalidOperationException(((Process)this).Name + " could not get status as the sequence manager was null");
            string sequenceName1 = Variable.ReplaceVariablesInText(this.SelectedStrategy.Parameters.GetValue<string>("Sequence Name"), (IEnumerable<VariableBase>)((Process)this).ProgramManager.CurrentProgram.Variables);
            foreach (Sequence sequence in (Collection<Sequence>)sequenceManager.Sequences)
            {
                if (sequence.Name != sequenceName1 && sequence.CurrentStep > 1)
                {
                    ((Process)this).ProcessStatusRecordManager.AddOrSetStatus((Process)this, (ProcessStatus)1, string.Format("This sequence cannot operate as sequence '{0}' is currently running and is on step {1}", (object)sequence.Name, (object)sequence.CurrentStep));
                    return (ProcessStatus)1;
                }
            }
            if (sequenceName1 == "ANY")
            {
                string sequenceName2 = "Any";
                string processStatusReason = string.Empty;
                ProcessStatus statusInternal = sequenceManager.IsProcessReady((InstrumentProcess)this, out processStatusReason, out sequenceName2);
                ((Process)this).ProcessStatusRecordManager.AddOrSetStatus((Process)this, statusInternal, processStatusReason);
                instrument.SequenceChosenByProcess = sequenceName2;
                return statusInternal;
            }
            ProcessStatus statusInternal1 = base.GetStatusInternal();
            if (statusInternal1 !=ProcessStatus.ReadyToGivePlate && statusInternal1 != ProcessStatus.ReadyToTakeOrGivePlate && statusInternal1 != 0)
                return statusInternal1;
            string processStatusReason1 = string.Empty;
            ProcessStatus statusInternal2 = sequenceManager.IsProcessReady(sequenceName1, (InstrumentProcess)this, out processStatusReason1);
            ((Process)this).ProcessStatusRecordManager.AddOrSetStatus((Process)this, statusInternal2, processStatusReason1);
            return statusInternal2;
        }

        public override string GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex context)
        {
            SequenceBasedLiquidHandlerInstrument instrument = this.Instrument as SequenceBasedLiquidHandlerInstrument;
            SequenceManager sequenceManager = instrument.SequenceManager;
            if (sequenceManager == null)
                throw new InvalidOperationException(((Process)this).Name + " could not get status as the sequence manager was null");
            string sequenceName1 = Variable.ReplaceVariablesInText(this.SelectedStrategy.Parameters.GetValue<string>("Sequence Name"), (IEnumerable<VariableBase>)((Process)this).ProgramManager.CurrentProgram.Variables);
            if (sequenceName1 == "ANY")
            {
                if (!string.IsNullOrWhiteSpace(instrument.SequenceChosenByProcess))
                {
                    sequenceName1 = instrument.SequenceChosenByProcess;
                }
                else
                {
                    string sequenceName2 = "Any";
                    string processStatusReason = string.Empty;
                    sequenceManager.IsProcessReady((InstrumentProcess)this, out processStatusReason, out sequenceName2);
                    sequenceName1 = sequenceName2;
                    if (string.IsNullOrWhiteSpace(sequenceName1))
                        throw new InvalidOperationException("Sequence name evaluated to empty on sequence process " + ((Process)this).Name);
                }
            }
            return sequenceManager.GetNestVariableName(sequenceName1, (InstrumentProcess)this, context);
        }

        public override string GetNestVariableName()
        {
            SequenceBasedLiquidHandlerInstrument instrument = this.Instrument as SequenceBasedLiquidHandlerInstrument;
            SequenceManager sequenceManager = instrument.SequenceManager;
            if (sequenceManager == null)
                throw new InvalidOperationException(((Process)this).Name + " could not get status as the sequence manager was null");
            string sequenceName1 = Variable.ReplaceVariablesInText(this.SelectedStrategy.Parameters.GetValue<string>("Sequence Name"), (IEnumerable<VariableBase>)((Process)this).ProgramManager.CurrentProgram.Variables);
            if (sequenceName1 == "ANY")
            {
                if (!string.IsNullOrWhiteSpace(instrument.SequenceChosenByProcess))
                {
                    sequenceName1 = instrument.SequenceChosenByProcess;
                }
                else
                {
                    string sequenceName2 = "Any";
                    string processStatusReason = string.Empty;
                    sequenceManager.IsProcessReady((InstrumentProcess)this, out processStatusReason, out sequenceName2);
                    sequenceName1 = sequenceName2;
                    if (string.IsNullOrWhiteSpace(sequenceName1))
                        throw new InvalidOperationException("Sequence name evaluated to empty on sequence process " + ((Process)this).Name);
                }
            }
            return sequenceManager.GetNestVariableName(sequenceName1, (InstrumentProcess)this);
        }

        public override string GetEndProcedureName() => this.InstrumentInstanceName + "." + ((Process)this).Name + ".End";

        public override string GetRunProcedureName() => this.InstrumentInstanceName + "." + ((Process)this).Name + ".Start";

        private void SetUseEstimatedProcessTime(Command command)
        {
            PropertyInfo propertyInfo = ((IEnumerable<PropertyInfo>)((object)command).GetType().GetProperties()).FirstOrDefault<PropertyInfo>((Func<PropertyInfo, bool>)(p => p.Name == "UseProcessTimeForEstimatedDuration"));
            if (!(propertyInfo != (PropertyInfo)null))
                return;
            propertyInfo.SetValue((object)command, (object)true, (object[])null);
        }

        public override void OnAddedToProcess()
        {
            base.OnAddedToProcess();
            if (!(base.ProgramManager.CurrentProgram).GetType().GetProperties().Any((PropertyInfo p) => p.Name == "DynamicStringOptionsProvider"))
            {
                return;
            }
            foreach (VariableBase item2 in from v in Strategies.SelectMany((ProcessExecutionStrategy s) => s.Parameters.Variables)
                                           where v.Name == "Sequence Name"
                                           select v)
            {
                if (!(item2 is StringVariable))
                {
                    continue;
                }
                string item = "[" + base.InstrumentInstanceName + " Sequences]";
                StringVariable stringVariable = item2 as StringVariable;
                if (stringVariable.Options == null)
                {
                    stringVariable.Options = new ObservableCollection<string> { item };
                }
                else if (!stringVariable.Options.Contains(item))
                {
                    stringVariable.Options.Insert(0, item);
                }
                if (string.IsNullOrEmpty(item2.BaseValue))
                {
                    string text = (base.Instrument as SequenceBasedLiquidHandlerInstrument).SequenceManager.Sequences.Select((Sequence s) => s.Name).FirstOrDefault();
                    if (text == null)
                    {
                        text = string.Empty;
                    }
                    item2.BaseValue = text;
                }
            }
        }


        public override void Initialize(RunType runType)
        {
            SequenceManager sequenceManager = (this.Instrument as SequenceBasedLiquidHandlerInstrument).SequenceManager;
            if (sequenceManager == null)
                return;
            if (!sequenceManager.SequencesHaveBeenLoaded)
                sequenceManager.LoadSequences();
            foreach (Sequence sequence in (Collection<Sequence>)sequenceManager.Sequences)
                sequence.ValidateStepVariable();
        }

        protected virtual void InitializeForDesignTime()
        {
            SequenceManager sequenceManager = (this.Instrument as SequenceBasedLiquidHandlerInstrument).SequenceManager;
            if (sequenceManager == null)
                return;
            if (!sequenceManager.SequencesHaveBeenLoaded)
                sequenceManager.LoadSequences();
            foreach (Sequence sequence in (Collection<Sequence>)sequenceManager.Sequences)
                sequence.ValidateStepVariable();
        }

        public ProcessStatus IsProcessReady(InstrumentProcess process, out string processStatusReason, out string sequenceName)
        {
            List<Sequence> list = Enumerable.ToList<Sequence>(Enumerable.Where<Sequence>(this.Sequences, (Sequence s) => s.OwnsProcess(process)));
            List<Sequence> running = Enumerable.ToList<Sequence>(Enumerable.Where<Sequence>(list, (Sequence s) => s.CurrentStep > 1));
            foreach (Sequence sequence in running)
            {
                string text = string.Empty;
                ProcessStatus processStatus = sequence.IsProcessReady(process, out text);
                bool flag = processStatus == ProcessStatus.ReadyToTakePlate;
                if (flag)
                {
                    text = text + "; Sequence Name = " + sequence.Name;
                    processStatusReason = text;
                    sequenceName = sequence.Name;
                    return ProcessStatus.ReadyToTakePlate;
                }
            }
            foreach (Sequence sequence2 in running)
            {
                string text2 = string.Empty;
                ProcessStatus processStatus2 = sequence2.IsProcessReady(process, out text2);
                bool flag2 = processStatus2 == ProcessStatus.ReadyToGivePlate;
                if (flag2)
                {
                    text2 = text2 + "; Sequence Name = " + sequence2.Name;
                    processStatusReason = text2;
                    sequenceName = sequence2.Name;
                    return ProcessStatus.ReadyToGivePlate;
                }
            }
            IEnumerable<Sequence> enumerable = Enumerable.Where<Sequence>(list, (Sequence s) => !running.Contains(s));
            foreach (Sequence sequence3 in enumerable)
            {
                string text3 = string.Empty;
                ProcessStatus processStatus3 = sequence3.IsProcessReady(process, out text3);
                bool flag3 = processStatus3 == ProcessStatus.ReadyToTakePlate;
                if (flag3)
                {
                    text3 = text3 + "; Sequence Name = " + sequence3.Name;
                    processStatusReason = text3;
                    sequenceName = sequence3.Name;
                    return ProcessStatus.ReadyToTakePlate;
                }
            }
            foreach (Sequence sequence4 in enumerable)
            {
                string text4 = string.Empty;
                ProcessStatus processStatus4 = sequence4.IsProcessReady(process, out text4);
                bool flag4 = processStatus4 == ProcessStatus.ReadyToGivePlate;
                if (flag4)
                {
                    text4 = text4 + "; Sequence Name = " + sequence4.Name;
                    processStatusReason = text4;
                    sequenceName = sequence4.Name;
                    return ProcessStatus.ReadyToGivePlate;
                }
            }
            processStatusReason = "No sequences owning this process reported ready to take or to give";
            bool flag5 = list.Count > 0;
            if (flag5)
            {
                sequenceName = Enumerable.First<Sequence>(list).Name;
            }
            else
            {
                sequenceName = string.Empty;
            }
            return ProcessStatus.Busy;
        }
    }
}
