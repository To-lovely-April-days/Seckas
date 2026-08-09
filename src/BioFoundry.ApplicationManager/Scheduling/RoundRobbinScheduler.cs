using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.UI;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Scheduling
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class RoundRobbinScheduler : WorkFlow, ISelectable, IViewable
    {
        public const string ProcedureQueueTableName = "Procedure_Queue"; 
        public const string ProcedureQueueColumnName = "Procedure"; 
        private int TimesThroughEvaluationWithoutAdvancement; 
        private DeadlockResolutionManager DeadlockResolutionManager = BootStrapCache.DeadlockResolutionManager;

        private bool IsSelectedPrivate; 
        private bool HasCalled; 
        private List<string> WorkcellShutdownHasIteratedList = new List<string>(); 
        private ProcessStatusRecordManager ProcessStatusRecordManagerPrivate; 
        private IMessagingService MessagingServicePrivate; 
        private LookAheadManager LookAheadManagerPrivate; 
        private DocumentManager DocumentManagerPrivate; 
        private StartupHelper StartupHelper = new StartupHelper(); 
        private RuntimeDataManager RuntimeDataManagerPrivate;
        private bool SkipNextItteration;
        private const bool TRACE = true;

        [XmlIgnore]
        public bool IsSelected
        {
            get
            {
                return IsSelectedPrivate;
            }
            set
            {
                if (IsSelectedPrivate != value)
                {
                    IsSelectedPrivate = value;
                    OnPropertyChanged("IsSelected");
                }
            }
        }

        public ProcessStatusRecordManager ProcessStatusRecordManager
        {
            get
            {
                if (ProcessStatusRecordManagerPrivate == null)
                {
                    ProcessStatusRecordManagerPrivate = BootStrapper.GetInstance<ProcessStatusRecordManager>();
                }
                return ProcessStatusRecordManagerPrivate;
            }
        }

        [XmlIgnore]
        public IMessagingService MessagingService
        {
            get
            {
                if (MessagingServicePrivate == null)
                {
                    MessagingServicePrivate = BootStrapper.GetInstance<IMessagingService>();
                }
                return MessagingServicePrivate;
            }
        }

        [XmlIgnore]
        public LookAheadManager LookAheadManager
        {
            get
            {
                if (LookAheadManagerPrivate == null)
                {
                    LookAheadManagerPrivate = BootStrapper.GetInstance<LookAheadManager>();
                }
                return LookAheadManagerPrivate;
            }
        }

        [XmlIgnore]
        public DocumentManager DocumentManager
        {
            get
            {
                if (DocumentManagerPrivate == null)
                {
                    DocumentManagerPrivate = BootStrapper.GetInstance<DocumentManager>();
                }
                return DocumentManagerPrivate;
            }
        }

        [XmlIgnore]
        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public RoundRobbinScheduler()
        {
            ImageLocation = "pack://application:,,,/BioFoundry.ApplicationManager;component/Images/schedule.png";
            Name = "Run Scheduler";
            PaletteIndex = 99.0;
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            try
            {
                if (RuntimeDataManager.ContainsTable("Procedure_Queue"))
                {
                    bool flag = false;
                    string[][] array = BootStrapCache.RuntimeDataManager.GetAllRows("Procedure_Queue", new string[2] { "rowid", "Procedure" }).ToArray();
                    SequentialWorkflow sequentialWorkflow = new SequentialWorkflow();
                    string[][] array2 = array;
                    foreach (string[] array3 in array2)
                    {
                        string value = array3[1];
                        string whereColumnValue = array3[0];
                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            sequentialWorkflow.AddToSequence(new CallProcedureWorkflow
                            {
                                ProcedureName = array3[1]
                            });
                            flag = true;
                        }
                        BootStrapCache.RuntimeDataManager.DeleteRow("Procedure_Queue", "rowid", whereColumnValue);
                    }
                    if (flag)
                    {
                        BootStrapCache.ProgramManager.Engine.Push(sequentialWorkflow);
                        SkipNextItteration = true;
                        HasCalled = true;
                        return true;
                    }
                    HasCalled = true;
                    return true;
                }
                Clock.Get().FreezeClock = true;
                if (HasCalled)
                {
                    HasCalled = false;
                    return false;
                }
                _ = base.Parent;
                SequentialWorkflow sequenceToAdd = new SequentialWorkflow();
                DeadlockResolutionManager.SchedulerPasses++;
                bool flag2 = true;
                ObservableCollection<WorkcellProcess> assays = base.ProgramManager.CurrentProgram.Assays;
                WorkcellProcess[] array4 = new WorkcellProcess[assays.Count];
                for (int j = 0; j < assays.Count; j++)
                {
                    array4[j] = assays[j];
                }
                if (assays.Count > 1)
                {
                    Array.Sort(array4, (WorkcellProcess process1, WorkcellProcess process2) => process1.SchedulerChecks.CompareTo(process2.SchedulerChecks));
                }
                WorkcellProcess[] array5 = array4;
                foreach (WorkcellProcess assay in array5)
                {
                    assay.SchedulerChecks++;
                    ObservableCollection<Process> observableCollection = new ObservableCollection<Process>();
                    AssayStatus status = base.ProgramManager.CurrentProgram.ScheduleDataTableManager.GetStatus(assay.CurrentRunID);
                    if (status == AssayStatus.Running || status == AssayStatus.Suspended || status == AssayStatus.Postponed)
                    {
                        flag2 = false;
                    }
                    if (status != AssayStatus.Running && status != AssayStatus.Postponed)
                    {
                        continue;
                    }
                    switch (assay.RunState)
                    {
                        case WorkcellProcessRunState.Startup:
                            if (WorkcellShutdownHasIteratedList.Contains(assay.Name))
                            {
                                WorkcellShutdownHasIteratedList.Remove(assay.Name);
                            }
                            WriteToSchedulerLog(assay.Name + " scheduler evaluating startup process");
                            observableCollection = new ObservableCollection<Process> { assay.StartupProcess };
                            if (IsStartupFinished(assay))
                            {
                                WriteToSchedulerLog(assay.Name + " incrementing state from Startup to Plate Processes");
                                assay.IncrementState();
                            }
                            break;
                        case WorkcellProcessRunState.Shutdown:
                            observableCollection = new ObservableCollection<Process> { assay.ShutdownProcess };
                            if (IsShutdownFinished(assay))
                            {
                                if (WorkcellShutdownHasIteratedList.Contains(assay.Name))
                                {
                                    WriteToSchedulerLog(assay.Name + " incrementing state from Shutdown");
                                    base.ProgramManager.UpdateScheduleTableWithOutputVariables(assay.CurrentRunID);
                                    assay.IncrementState();
                                    base.ProgramManager.OnAssayComplete(assay.CurrentRunID);
                                    continue;
                                }
                                WorkcellShutdownHasIteratedList.Add(assay.Name);
                            }
                            break;
                        case WorkcellProcessRunState.PlateProcesses:
                            observableCollection = assay.SubProcesses;
                            if (IsPlateProcessPortionFinished(assay))
                            {
                                WriteToSchedulerLog(assay.Name + " incrementing state from Plate Processes to Shutdown");
                                assay.IncrementState();
                               
                            }
                            break;
                    }
                    if (DeadlockResolutionManager.CheckForDeadlockByTimeout(assay.DeadlockInactivityTimeoutInSeconds))
                    {
                        Program currentProgram = base.ProgramManager.CurrentProgram;
                        RunInactivityTimeoutWarningMessage message = new RunInactivityTimeoutWarningMessage(this, assay.Name);
                        MessagingService.SafePublish(message);
                        //Script script = null;
                        //if (!string.IsNullOrEmpty(assay.RunScriptOnInactivityTimeout) && (script = currentProgram.Scripts.FirstOrDefault((Script s) => s.Title == assay.RunScriptOnInactivityTimeout)) != null)
                        //{
                        //    if (currentProgram.RuntimeInfo == null)
                        //    {
                        //        currentProgram.RuntimeInfo = new RuntimeInfo();
                        //    }
                        //    script.Run(base.ProgramManager.CurrentProgram.Parameters, currentProgram.RuntimeInfo);
                        //}
                        if (assay.EnableDeadlockDetection)
                        {
                            DeadlockResolutionManager.Reset();
                            WriteToSchedulerLog("Reporting timeout based on inactive time with no instruments operating");
                            throw new InvalidOperationException("Scheduler reporting a timeout based on inactive time with no instruments operating. Timeout can be disabled or lengthened in the workcell process properties. This error is sometimes due to unintended method setup involving a storage configuration that prevents plates from entering the system. Please verify plate storage is configured as intended.");
                        }
                    }
                    IEnumerable<PlateProcess> enumerable2;
                    if (!assay.EnableDeadlockResolution)
                    {
                        IEnumerable<PlateProcess> enumerable = new PlateProcess[0];
                        enumerable2 = enumerable;
                    }
                    else
                    {
                        enumerable2 = from r in DeadlockResolutionManager.GetResolutions()
                                      select r.ResolutionPlateProcess;
                    }
                    IEnumerable<PlateProcess> second = enumerable2;
                    foreach (Process item in observableCollection)
                    {
                        if (item.AgePriority)
                        {
                            item.AgedPriority -= item.AgeBy;
                        }
                    }
                    bool flag3 = true;
                    foreach (Process item2 in from p in observableCollection.Concat(second)
                                                                                      orderby p.AgedPriority
                                                                                      select p)
                    {
                        item2.AgedPriority = item2.Priority;
                        string dataTableName = RuntimeDataManager.CleanName(assay.Name + " " + item2.Name + "_Runtime");
                        if (item2.SubProcesses.Count((Process p) => !(p is EmptyProcess)) > 0)
                        {
                            Procedure schedulerTrace = base.ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == "Scheduler Trace").FirstOrDefault();
                            if (schedulerTrace != null)
                            {
                                Application.Current.Dispatcher.Invoke(delegate
                                {
                                    schedulerTrace.WorkFlow = sequenceToAdd;
                                });
                            }
                            if (SetAndRunPlateProcess(assay, item2, status, dataTableName, sequenceToAdd))
                            {
                                TimesThroughEvaluationWithoutAdvancement = 0;
                                flag3 = false;
                                Clock.Get().FreezeClock = false;
                                if (schedulerTrace == null || !base.ProgramManager.CurrentProgram.ShowSchedulerTrace)
                                {
                                    sequenceToAdd.Initialize();
                                    engine.Push(sequenceToAdd);
                                }
                                else
                                {
                                    SequentialWorkflow sequentialWorkflow2 = new SequentialWorkflow();
                                    CallProcedureWorkflow workflow = new CallProcedureWorkflow
                                    {
                                        ProcedureName = "Scheduler Trace"
                                    };
                                    sequentialWorkflow2.AddToSequence(workflow);
                                    sequentialWorkflow2.Initialize();
                                    Thread.Sleep(50);
                                    engine.Push(sequentialWorkflow2);
                                }
                                DeadlockResolutionManager.Reset();
                                HasCalled = true;
                                return true;
                            }
                            continue;
                        }
                        HasCalled = true;
                        return true;
                    }
                    if (!flag3)
                    {
                        continue;
                    }
                    TimesThroughEvaluationWithoutAdvancement++;
                    if (TimesThroughEvaluationWithoutAdvancement <= 2)
                    {
                        continue;
                    }
                    Clock.Get().AdvanceTowardsNextEvent();
                    TimesThroughEvaluationWithoutAdvancement = 0;
                    if (base.ProgramManager.CurrentProgram.FastSimulate)
                    {
                        engine.SetClockFlagOnCurrentlyExecutingCommands();
                        while (engine.AnyCommandsHaveNotCheckedInWithClock())
                        {
                            Thread.Sleep(1);
                        }
                    }
                }
                if (flag2 && (base.ProgramManager.AssayToRunImmediately == null || base.ProgramManager.AssayToRunImmediately.Count == 0))
                {
                    string text = "All Workcell Processes were reported complete. Status':";
                    bool flag4 = true;
                    foreach (WorkcellProcess assay2 in base.ProgramManager.CurrentProgram.Assays)
                    {
                        AssayStatus status2 = base.ProgramManager.CurrentProgram.ScheduleDataTableManager.GetStatus(assay2);
                        if (status2 == AssayStatus.Running || status2 == AssayStatus.Suspended || status2 == AssayStatus.Postponed)
                        {
                            flag4 = false;
                        }
                        text = text + Environment.NewLine + assay2.Name + ": " + status2;
                    }
                    WriteToSchedulerLog(text);
                    if (!flag4)
                    {
                        throw new InvalidOperationException("The scheduler found that all workcell processes were complete, but before shutting down the system ran a verification that showed a workcell process running again. If there is a process running please use the 'Ignore' or 'Modify' option.");
                    }
                    base.ProgramManager.CurrentProgram.IsShuttingDown = true;
                    ((base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "All Workcell Processes Complete").FirstOrDefault() as BooleanVariable) ?? throw new InvalidOperationException("Run View Model could not find a variable named 'All Workcell Processes Complete'")).BaseValue = "True";
                }
                HasCalled = true;
                return true;
            }
            finally
            {
                Clock.Get().FreezeClock = false;
            }
        }

        private bool SetAndRunPlateProcess(WorkcellProcess assay, Process plateProcess, AssayStatus status, string dataTableName, SequentialWorkflow sequenceToAdd)
        {
            bool flag = false;
            bool flag2 = false;
            if (plateProcess is PlateProcess)
            {
                flag2 = (plateProcess as PlateProcess).IsUpAgainstPlateLimit();
            }
            if (plateProcess.SubProcesses[0] is WorkflowProcess || plateProcess.SubProcesses[0].GetStatus() == ProcessStatus.NotApplicable)
            {
                sequenceToAdd.AddToSequence(new ActionWorkflow(SetProcessNames, plateProcess.SubProcesses[0])
                {
                    DescriptionText = "Set Process Name " + plateProcess.Name
                });
                SetInitialNonLabwareProcesses(sequenceToAdd, plateProcess);
                return true;
            }
            int num = 0;
            foreach (Process subProcess in plateProcess.SubProcesses)
            {
                if (subProcess.AgePriority)
                {
                    subProcess.AgedPriority -= subProcess.AgeBy;
                }
            }
            Process[] array = plateProcess.SubProcesses.OrderBy((Process p) => p.AgedPriority).ToArray();
            foreach (Process process in array)
            {
                num = plateProcess.SubProcesses.IndexOf(process);
                if (flag)
                {
                    return flag;
                }
                process.AgedPriority = process.Priority;
                Process process2 = plateProcess.SubProcesses[num];
                Process process3 = ((plateProcess.SubProcesses.Count > num + 1) ? plateProcess.SubProcesses[num + 1] : null);
                if (num >= 1)
                {
                    _ = plateProcess.SubProcesses[num - 1];
                }
                InstrumentProcess instrumentProcess = null;
                bool thisIsPoolProcess = false;
                if (process2 is InstrumentProcess && !(process2 is EmptyProcess))
                {
                    instrumentProcess = process2 as InstrumentProcess;
                }
                else if (process2 is PoolProcess)
                {
                    instrumentProcess = (process2 as PoolProcess).GetReadyToGiveInstrumentProcess();
                    thisIsPoolProcess = true;
                }
                int num2 = num + 1;
                List<Process> list = new List<Process>();
                while (num2 <= plateProcess.SubProcesses.Count && (process3 is WorkflowProcess || (process3 is InstrumentProcess && (process3 as InstrumentProcess).GetStatus() == ProcessStatus.NotApplicable)))
                {
                    num2++;
                    list.Add(process3);
                    process3 = ((plateProcess.SubProcesses.Count > num2) ? plateProcess.SubProcesses[num2] : null);
                }
                while (process3 != null && process3.ShouldBeSkipped(process2.GetBarcodeOfPlate()))
                {
                    num2++;
                    process3 = ((plateProcess.SubProcesses.Count > num2) ? plateProcess.SubProcesses[num2] : null);
                }
                string barcodeOfPlate = process2.GetBarcodeOfPlate();
                InstrumentProcess instrumentProcess2 = null;
                bool flag3 = false;
                PoolProcess poolProcess = null;
                if (process3 is InstrumentProcess && !(process3 is EmptyProcess))
                {
                    instrumentProcess2 = process3 as InstrumentProcess;
                }
                else if (process3 is PoolProcess)
                {
                    poolProcess = process3 as PoolProcess;
                    instrumentProcess2 = poolProcess.GetReadyToTakeInstrumentProcess(barcodeOfPlate);
                    flag3 = true;
                }
                if (!base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.ContainsKey("Barcode Of Plate To Move") && instrumentProcess != null)
                {
                    base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.Add("Barcode Of Plate To Move", barcodeOfPlate);
                }
                if (!base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.ContainsKey("Source Process") && instrumentProcess != null)
                {
                    base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.Add("Source Process", instrumentProcess);
                }
                if (!base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.ContainsKey("Destination Process") && instrumentProcess2 != null)
                {
                    base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag.Add("Destination Process", instrumentProcess2);
                }
                base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag["Barcode Of Plate To Move"] = barcodeOfPlate;
                if (instrumentProcess != null)
                {
                    base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag["Source Process"] = instrumentProcess;
                }
                if (instrumentProcess2 != null)
                {
                    base.ProgramManager.CurrentProgram.RuntimeInfo.ObjectBag["Destination Process"] = instrumentProcess2;
                }
                ProcessStatus processStatus = instrumentProcess?.GetStatus() ?? ProcessStatus.Error;
                ProcessStatus processStatus2 = instrumentProcess2?.GetStatus(barcodeOfPlate) ?? ProcessStatus.Error;
                if (instrumentProcess != null && (processStatus == ProcessStatus.ReadyToGivePlate || processStatus == ProcessStatus.ReadyToTakeOrGivePlate) && process3 != null)
                {
                    if (flag3 && instrumentProcess2 == null)
                    {
                        IEnumerable<Process> source = poolProcess.SubProcesses.Where((Process p) => p is InstrumentProcess);
                        if ((from p in source
                             where p.GetStatus() == ProcessStatus.Locked
                             select p.Name).ToArray().Length == source.Count())
                        {
                            throw new InvalidOperationException("Scheduler shows that process '" + instrumentProcess.Name + "' is ready to give a plate but all members of the next pool process, (" + string.Join(", ", (from p in poolProcess.SubProcesses
                                                                                                                                                                                                                          where p is InstrumentProcess
                                                                                                                                                                                                                          select p.Name).ToArray()) + ") are locked.");
                        }
                    }
                    else if (processStatus2 == ProcessStatus.Locked)
                    {
                        throw new InvalidOperationException("Scheduler shows that process '" + instrumentProcess.Name + "' is ready to give a plate but the next process, '" + process3.Name + "' is locked.");
                    }
                }
                bool flag4 = instrumentProcess != null && (instrumentProcess.Category == ProcessCategory.GetPlate || instrumentProcess.Category == ProcessCategory.Incubate);
                if (flag4 && flag2)
                {
                    processStatus = ProcessStatus.Busy;
                    ProcessStatusRecordManager.AddOrSetStatus(process2, ProcessStatus.Busy, "Up against max plate limit for this plate process.");
                }
                bool flag5 = instrumentProcess != null && !flag4 && !(instrumentProcess.Parent is PoolProcess) && instrumentProcess.Parent.SubProcesses[0] == instrumentProcess;
                if (flag5 && (processStatus2 == ProcessStatus.ReadyToTakePlate || processStatus2 == ProcessStatus.ReadyToTakeOrGivePlate))
                {
                    processStatus = GetStatusOfStartPlateOnInstrumentOperation(instrumentProcess);
                }
                if (instrumentProcess2 != null && instrumentProcess2.IsWaitingForTrigger)
                {
                    processStatus2 = ProcessStatus.Busy;
                }
                if (instrumentProcess2 != null)
                {
                    instrumentProcess2.DeadlockStatusReason = string.Empty;
                }
                _ = assay.EnableDeadlockResolution;
                string reason;
                if (instrumentProcess2 != null && instrumentProcess != null && instrumentProcess.InstrumentInstanceName == instrumentProcess2.InstrumentInstanceName && processStatus2 == ProcessStatus.Busy && (processStatus == ProcessStatus.ReadyToGivePlate || processStatus == ProcessStatus.ReadyToTakeOrGivePlate))
                {
                    processStatus2 = ProcessStatus.ReadyToTakePlate;
                }
                else if (DeadlockResolutionManager.WillInduceDeadlock(instrumentProcess, instrumentProcess2, assay, out reason))
                {
                    instrumentProcess2.DeadlockStatusReason = "Deadlock scenario may be induced: " + reason;
                    processStatus2 = ProcessStatus.Busy;
                }
                bool flag6 = (processStatus == ProcessStatus.ReadyToGivePlate || processStatus == ProcessStatus.ReadyToTakeOrGivePlate) && (processStatus2 == ProcessStatus.ReadyToTakePlate || processStatus2 == ProcessStatus.ReadyToTakeOrGivePlate);
                if (status == AssayStatus.Postponed && (flag4 || flag5))
                {
                    flag6 = false;
                }
                if (flag6)
                {
                    if (instrumentProcess != null && instrumentProcess.HasGetPreparation && !instrumentProcess.HasRunGetPreparation)
                    {
                        LogWorkflowTrace("Pre process needs to execute - Enqueuing " + instrumentProcess.GetPreparationProcedureName);
                        instrumentProcess.HasRunGetPreparation = true;
                        sequenceToAdd.AddToSequence(new ActionWorkflow(SetTransition, new PlateTransition
                        {
                            SourceProcess = instrumentProcess,
                            DestinationProcess = instrumentProcess2,
                            Barcode = barcodeOfPlate
                        })
                        {
                            DescriptionText = "Set Plate Transition"
                        });
                        sequenceToAdd.AddToSequence(new ActionWorkflow(SetProcessNames, instrumentProcess2)
                        {
                            DescriptionText = "Set Process Name " + plateProcess.Name
                        });
                        sequenceToAdd.AddToSequence(new ActionWorkflow(SetStrategy, instrumentProcess.SelectedStrategy.Name)
                        {
                            DescriptionText = "Set Strategy " + instrumentProcess.SelectedStrategy.Name
                        });
                        ActionWorkflow workflow = new ActionWorkflow(SetVariablesOfAProcess, instrumentProcess)
                        {
                            DescriptionText = "Set Process Variables for " + plateProcess.Name
                        };
                        sequenceToAdd.AddToSequence(workflow);
                        ActionWorkflow workflow2 = new ActionWorkflow(SetLabware, new SetLabwareData(assay, plateProcess, instrumentProcess.GetNestVariableName()))
                        {
                            DescriptionText = "Set Labware Data"
                        };
                        sequenceToAdd.AddToSequence(workflow2);
                        sequenceToAdd.AddToSequence(new CallProcedureWorkflow
                        {
                            ProcedureName = instrumentProcess.GetPreparationProcedureName
                        });
                        flag = true;
                        flag6 = false;
                    }
                    if (instrumentProcess2 != null && instrumentProcess2.HasPutPreparation && !instrumentProcess2.HasRunPutPreparation)
                    {
                        LogWorkflowTrace("Pre process needs to execute - Enqueuing " + instrumentProcess2.PutPreparationProcedureName);
                        instrumentProcess2.HasRunPutPreparation = true;
                        sequenceToAdd.AddToSequence(new ActionWorkflow(SetTransition, new PlateTransition
                        {
                            SourceProcess = instrumentProcess,
                            DestinationProcess = instrumentProcess2,
                            Barcode = barcodeOfPlate
                        })
                        {
                            DescriptionText = "Set Plate Transition"
                        });
                        sequenceToAdd.AddToSequence(new ActionWorkflow(SetProcessNames, instrumentProcess2)
                        {
                            DescriptionText = "Set Process Name " + plateProcess.Name
                        });
                        sequenceToAdd.AddToSequence(new ActionWorkflow(SetStrategy, instrumentProcess2.SelectedStrategy.Name)
                        {
                            DescriptionText = "Set Strategy " + instrumentProcess2.SelectedStrategy.Name
                        });
                        ActionWorkflow workflow3 = new ActionWorkflow(SetVariablesOfAProcess, instrumentProcess2)
                        {
                            DescriptionText = "Set Process Variables for " + plateProcess.Name
                        };
                        sequenceToAdd.AddToSequence(workflow3);
                        ActionWorkflow workflow4 = new ActionWorkflow(SetLabware, new SetLabwareData(assay, plateProcess, instrumentProcess.GetNestVariableName()))
                        {
                            DescriptionText = "Set Labware Data"
                        };
                        sequenceToAdd.AddToSequence(workflow4);
                        sequenceToAdd.AddToSequence(new CallProcedureWorkflow
                        {
                            ProcedureName = instrumentProcess2.PutPreparationProcedureName
                        });
                        flag = true;
                        flag6 = false;
                    }
                }
                if (!flag6 && base.ProgramManager.CurrentProgram.LogScheduler)
                {
                    string text = "Ready to switch = " + flag6 + " (" + instrumentProcess?.ToString() + ": " + processStatus.ToString() + ", " + instrumentProcess2?.ToString() + ": " + processStatus2.ToString() + ")";
                    LogWorkflowTrace(text);
                    WriteToSchedulerLog(text);
                }
                if (!flag6)
                {
                    continue;
                }
                instrumentProcess.HasRunGetPreparation = false;
                instrumentProcess2.HasRunPutPreparation = false;
                flag = SetAndRunSequence(instrumentProcess, instrumentProcess2, processStatus, processStatus2, flag4, flag5, dataTableName, assay, plateProcess, list, thisIsPoolProcess, flag3, sequenceToAdd);
               
                if (instrumentProcess.Name == "Get From Hotel" || instrumentProcess.Name == "Get From Stack")
                {
                    PlateProcess plate = ((process.Parent is PoolProcess) ? (process.Parent.Parent as PlateProcess) : (process.Parent as PlateProcess));
                    if (plate != null)
                    {
                        foreach (var item in plate.SubProcesses)
                        {
                            var p = item as InstrumentProcess;
                            if (p == null) continue;
                            p.IsFinished = false;
                            p.IsRunning = false;
                        }
                    }
                }
                instrumentProcess.IsFinished = true;
                instrumentProcess.IsRunning = false;
                instrumentProcess2.IsRunning = true;
                if (flag)
                {
                    instrumentProcess2.ResetTrigger();
                    if (instrumentProcess != null && instrumentProcess.Parent is PoolProcess)
                    {
                        (instrumentProcess.Parent as PoolProcess).RegisterProcessGivingPlate(instrumentProcess);
                    }
                    if (instrumentProcess2 != null && instrumentProcess2.Parent is PoolProcess)
                    {
                        (instrumentProcess2.Parent as PoolProcess).RegisterProcessAcceptingPlate(instrumentProcess2);
                    }
                }
            }
            return flag;
        }

        private bool SetAndRunSequence(InstrumentProcess thisInstrumentProcess, InstrumentProcess nextInstrumentProcess, ProcessStatus thisProcessStatus, ProcessStatus nextProcessStatus, bool isAGetPlateOperation, bool isStartPlateOnInstrumentOperation, string dataTableName, WorkcellProcess assay, Process plateProcess, List<Process> interleavedNonLabwareProcesses, bool thisIsPoolProcess, bool nextIsPoolProcess, SequentialWorkflow sequenceToAdd)
        {
            TimeSpan timeSpan = default(TimeSpan);
            TimeSpan zero = TimeSpan.Zero;
            bool flag = ProcessesInvolvesMoveRobot(thisInstrumentProcess, nextInstrumentProcess);
            bool flag2 = true;
            string logText = "Ready to switch = " + flag2 + Environment.NewLine + thisInstrumentProcess?.ToString() + ": " + thisProcessStatus.ToString() + Environment.NewLine + nextInstrumentProcess?.ToString() + ": " + nextProcessStatus;
            if (base.ProgramManager.CurrentProgram.LogScheduler)
            {
                WriteToSchedulerLog(logText);
            }
            if (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == thisInstrumentProcess.GetNestVariableName()).FirstOrDefault() == null && thisInstrumentProcess.Instrument.Nests.Count > 0)
            {
                throw new InvalidOperationException("Scheduler could not find a corresponding variable for Plate On " + thisInstrumentProcess.InstrumentInstanceName);
            }
            IEnumerable<Instrument> source = base.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument);
            if (!source.Any())
            {
                throw new InvalidOperationException("Scheduler - Could not find a robot arm to used to handle barcode.");
            }
            string variableName = "Plate On " + source.First().InstanceName;
            if (source.Count() > 1)
            {
                variableName = "Plate On <Robot/>";
            }
            string presentPlateProcedureName = thisInstrumentProcess.GetPresentPlateProcedureName();
            string endProcedureName = thisInstrumentProcess.GetEndProcedureName();
            string grabPlateProcedureName = thisInstrumentProcess.GetGrabPlateProcedureName();
            string putPlateProcedureName = nextInstrumentProcess.GetPutPlateProcedureName();
            bool flag3 = nextInstrumentProcess.Category == ProcessCategory.ReturnPlate;
            List<string> runProcedureNames = nextInstrumentProcess.GetRunProcedureNames();
            bool flag4 = thisInstrumentProcess.GetNestVariableName() == nextInstrumentProcess.GetNestVariableName() && thisInstrumentProcess.Category != ProcessCategory.GetPlate && thisInstrumentProcess.Category != ProcessCategory.Incubate && thisInstrumentProcess.Category != ProcessCategory.ReturnPlate;
            string barcodeOfPlate = thisInstrumentProcess.GetBarcodeOfPlate();
            if (thisInstrumentProcess.Parent is PoolProcess)
            {
                (thisInstrumentProcess.Parent as PoolProcess).ClearPromisedReadyToGiveInstrument();
            }
            sequenceToAdd.AddToSequence(new ActionWorkflow(SetTransition, new PlateTransition
            {
                SourceProcess = thisInstrumentProcess,
                DestinationProcess = nextInstrumentProcess,
                Barcode = barcodeOfPlate
            })
            {
                DescriptionText = "Set Plate Transition"
            });
            sequenceToAdd.AddToSequence(new ActionWorkflow(SetProcessNames, nextInstrumentProcess)
            {
                DescriptionText = "Set Process Name " + plateProcess.Name
            });
            sequenceToAdd.AddToSequence(new ActionWorkflow(SetStrategy, thisInstrumentProcess.SelectedStrategy.Name)
            {
                DescriptionText = "Set Strategy " + thisInstrumentProcess.SelectedStrategy.Name
            });
            ActionWorkflow workflow = new ActionWorkflow(SetVariablesOfAProcess, thisInstrumentProcess)
            {
                DescriptionText = "Set Process Variables for " + plateProcess.Name
            };
            sequenceToAdd.AddToSequence(workflow);
            ActionWorkflow workflow2 = new ActionWorkflow(SetLabware, new SetLabwareData(assay, plateProcess, thisInstrumentProcess.GetNestVariableName()))
            {
                DescriptionText = "Set Labware Data"
            };
            sequenceToAdd.AddToSequence(workflow2);
            if (flag)
            {
                SetVariableCommand command = new SetVariableCommand
                {
                    TargetVariable = "Move From",
                    Left = thisInstrumentProcess.GetMoveFromName(barcodeOfPlate),
                    LeftIsVariable = false
                };
                SetVariableCommand command2 = new SetVariableCommand
                {
                    TargetVariable = "Move To",
                    Left = nextInstrumentProcess.GetMoveToName(barcodeOfPlate),
                    LeftIsVariable = false
                };
                sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command
                });
                sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                {
                    Command = command2
                });
            }
            if (isAGetPlateOperation && presentPlateProcedureName != string.Empty)
            {
                SetVariableCommand setVariableCommand = CreateSetEstimatedTimeVariableCommand(thisInstrumentProcess.ExecutionTimeSeconds);
                if (setVariableCommand != null)
                {
                    sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                    {
                        Command = setVariableCommand
                    });
                }
                zero += TimeSpan.FromSeconds(thisInstrumentProcess.RobotGetTimeInSeconds);
                CallProcedureWorkflow workflow3 = new CallProcedureWorkflow
                {
                    ProcedureName = presentPlateProcedureName
                };
                sequenceToAdd.AddToSequence(workflow3);
                sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                {
                    thisInstrumentProcess.OnRun();
                }, null)
                {
                    DescriptionText = thisInstrumentProcess.Name + ".OnRun()"
                });
            }
            else if (isStartPlateOnInstrumentOperation)
            {
                AddStartOnInstrumentOperation(thisInstrumentProcess, dataTableName, sequenceToAdd);
            }
            bool flag5 = false;
            if (isAGetPlateOperation || isStartPlateOnInstrumentOperation)
            {
                flag5 = false;
            }
            else
            {
                if (thisInstrumentProcess.Category == ProcessCategory.ReturnPlate)
                {
                    sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                    {
                        MarkPlateComplete(thisInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessEnd), dataTableName);
                    }, null));
                }
                int fileLineNumber = new System.Diagnostics.StackFrame(0,  true).GetFileLineNumber();
                string text = thisInstrumentProcess.InstrumentInstanceName + "_" + thisInstrumentProcess.Name;
                ActionWorkflow workflow4 = new ActionWorkflow(LogPlateEndingProcess, new LogPlateData(dataTableName, thisInstrumentProcess, thisInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessEnd), LogPlateStatus.Other)
                {
                    CallingLineNumber = fileLineNumber
                })
                {
                    DescriptionText = "Log end of process " + text
                };
                sequenceToAdd.AddToSequence(workflow4);
                flag5 = true;
            }
            TimeHolder timeHolder = new TimeHolder();
            if (!flag4)
            {
                if (!flag)
                {
                    SetVariableCommand setVariableCommand2 = CreateSetEstimatedTimeVariableCommand(thisInstrumentProcess.RobotGetTimeInSeconds);
                    if (setVariableCommand2 != null)
                    {
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = setVariableCommand2
                        });
                    }
                    zero += TimeSpan.FromSeconds(thisInstrumentProcess.RobotGetTimeInSeconds);
                    if (base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Source Grip"))
                    {
                        SetVariableCommand command3 = new SetVariableCommand
                        {
                            TargetVariable = "Source Grip",
                            Left = thisInstrumentProcess.Instrument.Grip.ToString().Replace("_", " "),
                            LeftIsVariable = false
                        };
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = command3
                        });
                    }
                    if (base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Destination Grip"))
                    {
                        SetVariableCommand command4 = new SetVariableCommand
                        {
                            TargetVariable = "Destination Grip",
                            Left = thisInstrumentProcess.Instrument.Grip.ToString().Replace("_", " "),
                            LeftIsVariable = false
                        };
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = command4
                        });
                    }
                    CallProcedureWorkflow callProcedureWorkflow = new CallProcedureWorkflow
                    {
                        ProcedureName = grabPlateProcedureName
                    };
                    bool flag6 = thisInstrumentProcess.Instrument.Grip != nextInstrumentProcess.Instrument.Grip;
                    if (flag6)
                    {
                        string nameWithNecessaryGrip = grabPlateProcedureName + " " + nextInstrumentProcess.Instrument.Grip;
                        if (base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == nameWithNecessaryGrip))
                        {
                            callProcedureWorkflow.ProcedureName = nameWithNecessaryGrip;
                            flag6 = false;
                        }
                    }
                    timeSpan = TimeSpan.FromSeconds(thisInstrumentProcess.RobotGetTimeInSeconds);
                    StartMessageProperties argument = new StartMessageProperties(this, timeSpan, thisInstrumentProcess.Name, nextInstrumentProcess.PlateProcessName, nextInstrumentProcess.AssayName, thisInstrumentProcess.InstrumentInstanceName, StartAndEndMessageBarcodeScheme.Nest, "", thisInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessEnd), timeHolder);
                    sequenceToAdd.AddToSequence(new ActionWorkflow(SendPlateGetStartMessage, argument));
                    sequenceToAdd.AddToSequence(callProcedureWorkflow);
                    string nestVariableName = "Plate On " + thisInstrumentProcess.Instrument.DesignatedRobot;
                    EndMessageProperties argument2 = new EndMessageProperties(this, thisInstrumentProcess.Name, nextInstrumentProcess.PlateProcessName, nextInstrumentProcess.AssayName, thisInstrumentProcess.InstrumentInstanceName, StartAndEndMessageBarcodeScheme.Nest, "", nestVariableName);
                    sequenceToAdd.AddToSequence(new ActionWorkflow(SendPlateGetEndMessage, argument2));
                    if (!string.IsNullOrEmpty(thisInstrumentProcess.Instrument.DesignatedRobot) && !string.IsNullOrEmpty(nextInstrumentProcess.Instrument.DesignatedRobot) && thisInstrumentProcess.Instrument.DesignatedRobot != nextInstrumentProcess.Instrument.DesignatedRobot)
                    {
                        string procedureName2 = "Handoff " + thisInstrumentProcess.Instrument.DesignatedRobot + " To " + nextInstrumentProcess.Instrument.DesignatedRobot;
                        Procedure procedure = base.ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title.ToLower() == procedureName2.ToLower());
                        if (procedure != null)
                        {
                            CallProcedureWorkflow workflow5 = new CallProcedureWorkflow
                            {
                                ProcedureName = procedure.Title
                            };
                            sequenceToAdd.AddToSequence(workflow5);
                            flag6 = false;
                        }
                    }
                    if (flag6)
                    {
                        string procedureName = ("Regrip " + thisInstrumentProcess.Instrument.Grip.ToString() + " To " + nextInstrumentProcess.Instrument.Grip).Replace("_", " ");
                        Procedure procedure2 = base.ProgramManager.CurrentProgram.Procedures.FirstOrDefault((Procedure p) => p.Title.ToLower() == procedureName.ToLower());
                        if (procedure2 != null)
                        {
                            CallProcedureWorkflow workflow6 = new CallProcedureWorkflow
                            {
                                ProcedureName = procedure2.Title
                            };
                            sequenceToAdd.AddToSequence(workflow6);
                        }
                    }
                }
                else
                {
                    SetVariableCommand setVariableCommand3 = CreateSetEstimatedTimeVariableCommand(thisInstrumentProcess.RobotGetTimeInSeconds + nextInstrumentProcess.RobotPutTimeInSeconds);
                    if (setVariableCommand3 != null)
                    {
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = setVariableCommand3
                        });
                    }
                    zero += TimeSpan.FromSeconds(thisInstrumentProcess.RobotGetTimeInSeconds + nextInstrumentProcess.RobotPutTimeInSeconds);
                    CallProcedureWorkflow workflow7 = new CallProcedureWorkflow
                    {
                        ProcedureName = GetMoveProcedureName()
                    };
                    sequenceToAdd.AddToSequence(workflow7);
                    Instrument instrument = source.FirstOrDefault();
                    string text2 = "Plate On " + instrument.InstanceName;
                    string nestVariableName2 = thisInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.MoveFrom);
                    SetVariableCommand command5 = new SetVariableCommand
                    {
                        TargetVariable = text2,
                        Left = nestVariableName2,
                        LeftIsVariable = true
                    };
                    sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                    {
                        Command = command5
                    });
                    if (text2 != nestVariableName2)
                    {
                        SetVariableCommand command6 = new SetVariableCommand
                        {
                            TargetVariable = nestVariableName2,
                            Left = string.Empty,
                            LeftIsVariable = false
                        };
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = command6
                        });
                    }
                }
            }
            if (base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == endProcedureName))
            {
                CallProcedureWorkflow workflow8 = new CallProcedureWorkflow
                {
                    ProcedureName = endProcedureName
                };
                sequenceToAdd.AddToSequence(workflow8);
            }
            if (isAGetPlateOperation && thisInstrumentProcess.Category != ProcessCategory.Incubate)
            {
                SetVariableCommand setVariableCommand4 = CreateSetEstimatedTimeVariableCommand(0.0);
                if (setVariableCommand4 != null)
                {
                    sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                    {
                        Command = setVariableCommand4
                    });
                }
                string left = "Plate On " + nextInstrumentProcess.Instrument.DesignatedRobot;
                BranchingWorkflow branchingWorkflow = new BranchingWorkflow(ignoreChange: true);
                branchingWorkflow.Evaluation = new VariableEvaluation
                {
                    LeftType = Identifier.Variable,
                    Left = left,
                    RightType = Identifier.Value,
                    Right = ""
                };
                if (base.ProgramManager.CurrentProgram.ShowSchedulerTrace)
                {
                    branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                    {
                        Command = new EndProcedureCommand()
                    });
                }
                else
                {
                    branchingWorkflow.YesBranch.AddToSequence(new WorkflowCommandHandler
                    {
                        Command = new PopWorkflowCommand(sequenceToAdd)
                    });
                }
                sequenceToAdd.AddToSequence(branchingWorkflow);
                string text3 = thisInstrumentProcess.InstrumentInstanceName + "_" + thisInstrumentProcess.Name;
                string nowString = Clock.Get().NowString;
                ActionWorkflow workflow9 = new ActionWorkflow(LogPlateStartingProcess, new LogPlateData(dataTableName, thisInstrumentProcess, variableName, LogPlateStatus.Get, nowString))
                {
                    DescriptionText = "Log start of process " + text3
                };
                branchingWorkflow.NoBranch.AddToSequence(workflow9);
            }
            if (!flag5)
            {
                if (thisInstrumentProcess.Category == ProcessCategory.ReturnPlate)
                {
                    sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                    {
                        MarkPlateComplete(thisInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessEnd), dataTableName);
                    }, null));
                }
                int fileLineNumber2 = new System.Diagnostics.StackFrame(0,  true).GetFileLineNumber();
                string text4 = thisInstrumentProcess.InstrumentInstanceName + "_" + thisInstrumentProcess.Name;
                ActionWorkflow workflow10 = new ActionWorkflow(LogPlateEndingProcess, new LogPlateData(dataTableName, thisInstrumentProcess, variableName, LogPlateStatus.Other, "", clearVariable: false, timeHolder)
                {
                    CallingLineNumber = fileLineNumber2
                })
                {
                    DescriptionText = "Log end of process " + text4
                };
                sequenceToAdd.AddToSequence(workflow10);
            }
            foreach (Process interleavedNonLabwareProcess in interleavedNonLabwareProcesses)
            {
                AddNonLabwareProcess(sequenceToAdd, interleavedNonLabwareProcess);
            }
            string text5 = nextInstrumentProcess.InstrumentInstanceName + "_" + nextInstrumentProcess.Name;
            bool flag7 = !(nextInstrumentProcess.Parent is PoolProcess) && nextInstrumentProcess.Parent.SubProcesses[nextInstrumentProcess.Parent.SubProcesses.Count - 1] == nextInstrumentProcess;
            BarcodeHolder barcodeHolder = null;
            if (!nextInstrumentProcess.Instrument.ImplementsStreamlinedProcessTiming && (flag3 || flag7))
            {
                ActionWorkflow workflow11 = new ActionWorkflow(LogPlateStartingProcess, new LogPlateData(dataTableName, nextInstrumentProcess, variableName, LogPlateStatus.Return))
                {
                    DescriptionText = "Logging start of process " + text5
                };
                sequenceToAdd.AddToSequence(workflow11);
                barcodeHolder = new BarcodeHolder(variableName);
                ActionWorkflow workflow12 = new ActionWorkflow(SetBarcodeInHolder, barcodeHolder);
                sequenceToAdd.AddToSequence(workflow12);
            }
            ActionWorkflow workflow13 = new ActionWorkflow(SetVariablesOfNextProcess, nextInstrumentProcess)
            {
                DescriptionText = "Set Process Variables"
            };
            zero += TimeSpan.FromSeconds(nextInstrumentProcess.ExecutionTimeSeconds);
            sequenceToAdd.AddToSequence(workflow13);
            if (!flag4)
            {
                if (!flag)
                {
                    SetVariableCommand setVariableCommand5 = CreateSetEstimatedTimeVariableCommand(nextInstrumentProcess.RobotPutTimeInSeconds);
                    if (setVariableCommand5 != null)
                    {
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = setVariableCommand5
                        });
                    }
                    zero += TimeSpan.FromSeconds(nextInstrumentProcess.RobotPutTimeInSeconds);
                    string nestVariableName3 = "Plate On " + nextInstrumentProcess.Instrument.DesignatedRobot;
                    timeSpan = TimeSpan.FromSeconds(nextInstrumentProcess.RobotPutTimeInSeconds);
                    StartMessageProperties argument3 = new StartMessageProperties(this, timeSpan, nextInstrumentProcess.Name, nextInstrumentProcess.PlateProcessName, nextInstrumentProcess.AssayName, nextInstrumentProcess.InstrumentInstanceName, StartAndEndMessageBarcodeScheme.Nest, "", nestVariableName3);
                    sequenceToAdd.AddToSequence(new ActionWorkflow(SendPlatePutStartMessage, argument3));
                    CallProcedureWorkflow workflow14 = new CallProcedureWorkflow
                    {
                        ProcedureName = putPlateProcedureName
                    };
                    sequenceToAdd.AddToSequence(workflow14);
                    EndMessageProperties argument4 = new EndMessageProperties(this, nextInstrumentProcess.Name, nextInstrumentProcess.PlateProcessName, nextInstrumentProcess.AssayName, nextInstrumentProcess.InstrumentInstanceName, StartAndEndMessageBarcodeScheme.Nest, "", nextInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessStart));
                    sequenceToAdd.AddToSequence(new ActionWorkflow(SendPlatePutEndMessage, argument4));
                }
                else
                {
                    CreateSetEstimatedTimeVariableCommand(nextInstrumentProcess.RobotPutTimeInSeconds + thisInstrumentProcess.RobotGetTimeInSeconds);
                    zero += TimeSpan.FromSeconds(nextInstrumentProcess.RobotPutTimeInSeconds + thisInstrumentProcess.RobotGetTimeInSeconds);
                    string nestVariableName4 = nextInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.MoveTo);
                    Instrument instrument2 = source.First();
                    string text6 = "Plate On " + instrument2.InstanceName;
                    if (nestVariableName4 != text6)
                    {
                        SetVariableCommand command7 = new SetVariableCommand
                        {
                            TargetVariable = nestVariableName4,
                            Left = text6,
                            LeftIsVariable = true
                        };
                        SetVariableCommand command8 = new SetVariableCommand
                        {
                            TargetVariable = text6,
                            Left = string.Empty,
                            LeftIsVariable = false
                        };
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = command7
                        });
                        sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                        {
                            Command = command8
                        });
                    }
                }
            }
            double executionTimeSeconds = nextInstrumentProcess.ExecutionTimeSeconds;
            SetVariableCommand setVariableCommand6 = CreateSetEstimatedTimeVariableCommand(executionTimeSeconds);
            if (setVariableCommand6 != null)
            {
                sequenceToAdd.AddToSequence(new WorkflowCommandHandler
                {
                    Command = setVariableCommand6
                });
            }
            string nestVariableName5 = nextInstrumentProcess.GetNestVariableName();
            ActionWorkflow workflow15 = new ActionWorkflow(SetLabware, new SetLabwareData(assay, plateProcess, nestVariableName5))
            {
                DescriptionText = "Set Labware Data"
            };
            sequenceToAdd.AddToSequence(workflow15);
            sequenceToAdd.AddToSequence(new ActionWorkflow(SetStrategy, nextInstrumentProcess.SelectedStrategy.Name)
            {
                DescriptionText = "Set Strategy " + nextInstrumentProcess.SelectedStrategy.Name
            });
            bool flag8 = false;
            string nestVariableName6 = nextInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessStart);
            if (nextInstrumentProcess.Instrument.ImplementsStreamlinedProcessTiming || (!flag3 && !flag7))
            {
                if (nextInstrumentProcess.Category == ProcessCategory.Incubate)
                {
                    flag8 = true;
                }
                else
                {
                    ActionWorkflow workflow16 = new ActionWorkflow(LogPlateStartingProcess, new LogPlateData(dataTableName, nextInstrumentProcess, nestVariableName6, LogPlateStatus.Other))
                    {
                        DescriptionText = "Log start of process " + text5
                    };
                    sequenceToAdd.AddToSequence(workflow16);
                }
            }
            foreach (string item in runProcedureNames)
            {
                sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                {
                    nextInstrumentProcess.ProcessStartTime = Clock.Get().Now;
                }, null));
                CallProcedureWorkflow workflow17 = new CallProcedureWorkflow
                {
                    ProcedureName = item
                };
                sequenceToAdd.AddToSequence(workflow17);
                sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                {
                    nextInstrumentProcess.OnRun();
                }, null)
                {
                    DescriptionText = nextInstrumentProcess.Name + ".OnRun()"
                });
            }
            if (flag8)
            {
                ActionWorkflow workflow18 = new ActionWorkflow(LogPlateStartingProcess, new LogPlateData(dataTableName, nextInstrumentProcess, nextInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessStart), LogPlateStatus.Other))
                {
                    DescriptionText = "Log start of process " + text5
                };
                sequenceToAdd.AddToSequence(workflow18);
            }
            string barcode = string.Empty;
            if (thisInstrumentProcess != null)
            {
                barcode = thisInstrumentProcess.GetBarcodeOfPlate();
            }
            nextInstrumentProcess.CheckDeadlockRelease(barcode);
            variableName = nextInstrumentProcess.GetNestVariableName();
            if (flag3)
            {
                if (nextInstrumentProcess.Category == ProcessCategory.ReturnPlate)
                {
                    sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                    {
                        MarkPlateComplete(nextInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessEnd), dataTableName);
                    }, null));
                }
                bool clearVariable = !nextInstrumentProcess.DoNotClearPlateVariableOnEndOfReturnPlateProcess;
                int fileLineNumber3 = new System.Diagnostics.StackFrame(0,  true).GetFileLineNumber();
                ActionWorkflow workflow19 = new ActionWorkflow(LogPlateEndingProcess, new LogPlateData(dataTableName, nextInstrumentProcess, variableName, LogPlateStatus.Return, "", clearVariable)
                {
                    CallingLineNumber = fileLineNumber3
                })
                {
                    DescriptionText = "Log end of process " + text5
                };
                sequenceToAdd.AddToSequence(workflow19);
            }
            else if (flag7)
            {
                if (nextInstrumentProcess.Category == ProcessCategory.ReturnPlate)
                {
                    sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                    {
                        MarkPlateComplete(nextInstrumentProcess.GetNestVariableName(InstrumentProcess.NestVariableNameRequestContex.LogProcessEnd), dataTableName);
                    }, null));
                }
                int fileLineNumber4 = new System.Diagnostics.StackFrame(0,  true).GetFileLineNumber();
                ActionWorkflow workflow20 = new ActionWorkflow(LogPlateEndingProcess, new LogPlateData(dataTableName, nextInstrumentProcess, variableName, LogPlateStatus.Return)
                {
                    CallingLineNumber = fileLineNumber4
                })
                {
                    DescriptionText = "Log end of process " + text5
                };
                sequenceToAdd.AddToSequence(workflow20);
            }
            Clock clock = Clock.Get();
            clock.AddEventTime(clock.Now + zero);
            return true;
        }

        private bool ProcessesInvolvesMoveRobot(InstrumentProcess thisInstrumentProcess, InstrumentProcess nextInstrumentProcess)
        {
            if (ProcessIsMoveRobot(thisInstrumentProcess) || ProcessIsMoveRobot(nextInstrumentProcess))
            {
                return true;
            }
            return false;
        }

        private bool ProcessIsMoveRobot(InstrumentProcess instrumentProcess)
        {
            if (instrumentProcess.Instrument is IRobotInstrument && (instrumentProcess.Instrument as IRobotInstrument).Robot.PlateTransferStyle == PlateTransferStyle.Move)
            {
                return true;
            }
            return false;
        }

        private void MarkPlateComplete(string barcodeVariableName, string dataTableName)
        {
            string orDefault = base.ProgramManager.CurrentProgram.Parameters.GetOrDefault(barcodeVariableName, string.Empty);
            if (!string.IsNullOrEmpty(orDefault))
            {
                RuntimeDataManager.UpdateRow(dataTableName, "Barcode", orDefault, "Complete", "True");
            }
        }

        private SetVariableCommand CreateSetEstimatedTimeVariableCommand(double timeInSeconds)
        {
            if (base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Estimated Process Duration (sec)"))
            {
                return new SetVariableCommand
                {
                    TargetVariable = "Estimated Process Duration (sec)",
                    Left = timeInSeconds.ToString(),
                    LeftIsVariable = false
                };
            }
            return null;
        }

        private void SetInitialNonLabwareProcesses(SequentialWorkflow sequenceToAdd, Process plateProcess)
        {
            int num = 0;
            List<Process> list = new List<Process>();
            AddNonLabwareProcess(sequenceToAdd, plateProcess.SubProcesses[0]);
            num++;
            Process process = ((plateProcess.SubProcesses.Count > num) ? plateProcess.SubProcesses[num] : null);
            bool flag = false;
            if (process != null && process.GetStatus() == ProcessStatus.NotApplicable)
            {
                flag = true;
            }
            while (num < plateProcess.SubProcesses.Count && (process is WorkflowProcess || flag))
            {
                num++;
                list.Add(process);
                process = ((plateProcess.SubProcesses.Count > num) ? plateProcess.SubProcesses[num] : null);
                flag = false;
                if (process != null && process.GetStatus() == ProcessStatus.NotApplicable)
                {
                    flag = true;
                }
            }
            foreach (Process item in list)
            {
                AddNonLabwareProcess(sequenceToAdd, item);
            }
        }

        private void AddNonLabwareProcess(SequentialWorkflow sequenceToAdd, Process process)
        {
            if (process is WorkflowProcess)
            {
                WorkFlow workflowToRun = (process as WorkflowProcess).GetWorkflowToRun();
                sequenceToAdd.AddToSequence(workflowToRun);
                return;
            }
            if (!(process is InstrumentProcess))
            {
                throw new InvalidOperationException("The scheduler cannot add non labware process as it is neither a Workflow nor Instrument process");
            }
            sequenceToAdd.AddToSequence(new ActionWorkflow(SetStrategy, (process as InstrumentProcess).SelectedStrategy.Name)
            {
                DescriptionText = "Set Strategy " + (process as InstrumentProcess).SelectedStrategy.Name
            });
            ActionWorkflow workflow = new ActionWorkflow(SetVariablesOfAProcess, process as InstrumentProcess)
            {
                DescriptionText = "Set Process Variables " + process.Name
            };
            sequenceToAdd.AddToSequence(workflow);
            foreach (string runProcedureName in process.GetRunProcedureNames())
            {
                CallProcedureWorkflow workflow2 = new CallProcedureWorkflow
                {
                    ProcedureName = runProcedureName
                };
                sequenceToAdd.AddToSequence(workflow2);
            }
        }

        private void LogPlateStartingProcess(object logPlateData)
        {
            LogPlateData logPlateData2 = logPlateData as LogPlateData;
            if (logPlateData2 == null)
            {
                throw new InvalidOperationException("Scheduler - Log start process received an invalid argument: " + logPlateData.ToString());
            }
            string tableName = logPlateData2.TableName;
            InstrumentProcess processName = logPlateData2.ProcessName;
            string text = processName.InstrumentInstanceName + "_" + processName.Name;
            string variableName = logPlateData2.VariableName;
            string text2 = logPlateData2.LogTimeString;
            string barcode = string.Empty;
            if (logPlateData2.BarcodeHolder != null)
            {
                barcode = logPlateData2.BarcodeHolder.Barcode;
            }
            else
            {
                if (variableName.Contains("<Robot/>"))
                {
                    variableName = GetRobotWithPlateVariableName();
                }
                if (string.IsNullOrEmpty(text2))
                {
                    text2 = Clock.Get().NowString;
                }
                VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
                if (variableBase == null)
                {
                    throw new InvalidOperationException("Scheduler - Log start of process - could not find variable named: " + variableName);
                }
                barcode = variableBase.BaseValue;
            }
            string text3 = RuntimeDataManager.CleanName(text + "_Start");
            string text4 = RuntimeDataManager.CleanName(text);
            string text5 = text3;
            List<string> list = new List<string> { "Barcode", text3 };
            foreach (ColumnInfo item in RuntimeDataManager.GetColumnInfo(tableName).ToList())
            {
                if (item.Name != text3 && item.Name.Contains(text4 + "_Pass") && item.Name.EndsWith("_Start"))
                {
                    list.Add(item.Name);
                }
            }
            string[] array = (from r in RuntimeDataManager.GetAllRows(tableName, list.ToArray()).ToList()
                              where r.Length != 0 && r[0] == barcode
                              select r).FirstOrDefault();
            if (array != null)
            {
                int num = 1;
                for (int i = 1; i < array.Length && !string.IsNullOrWhiteSpace(array[i]); i++)
                {
                    num++;
                }
                if (num >= list.Count)
                {
                    string text6 = list[list.Count - 1];
                    string text7 = text6.Replace(text4, "");
                    if (text7.ToLower().Contains("pass"))
                    {
                        int num2 = text7.ToLower().IndexOf("pass") + 5;
                        string s = text7.Substring(num2, text7.Length - num2).TrimEnd("_Start".ToCharArray());
                        int result = -1;
                        if (!int.TryParse(s, out result))
                        {
                            throw new InvalidOperationException("Scheduler could not parse the pass number to create a new column. Last column: " + text6);
                        }
                        text5 = text4 + "_Pass_" + (result + 1) + "_Start";
                    }
                    else
                    {
                        text5 = text4 + "_Pass_2_Start";
                    }
                    RuntimeDataManager.AddColumn(tableName, text5, "TEXT");
                }
                else
                {
                    text5 = list[num];
                }
            }
            if (string.IsNullOrWhiteSpace(barcode))
            {
                throw new InvalidOperationException("Scheduler - Log Plate Starting Process couldn't execute since barcode was blank. Please verify value of variable " + variableName);
            }
            string text8 = string.Empty;
            VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Current Labware").FirstOrDefault();
            if (variableBase2 != null)
            {
                text8 = variableBase2.BaseValue;
            }
            if (string.IsNullOrWhiteSpace(text8))
            {
                RuntimeDataManager.InsertOrUpdate(tableName, "Barcode", barcode, new string[1] { text5 }, new string[1] { text2 });
            }
            else
            {
                RuntimeDataManager.InsertOrUpdate(tableName, "Barcode", barcode, new string[2] { text5, "Labware_Type" }, new string[2] { text2, text8 });
                if (barcode.ToLower().Contains("expression") || tableName.ToLower().Contains("expression"))
                {
                    Log.Trace("Expression");
                }
            }
            Log.Trace("Scheduler - Plate " + barcode + " started process " + text);
            processName.Instrument.CurrentlyExecutingProcess = processName;
            TimeSpan estimatedDuration = TimeSpan.FromSeconds(processName.ExecutionTimeSeconds);
            DateTime result2 = default(DateTime);
            DateTime.TryParse(text2, out result2);
            ProcessStartMessage message = new ProcessStartMessage(this, barcode, result2, estimatedDuration, processName.Name, processName.PlateProcessName, processName.AssayName, processName.InstrumentInstanceName);
            MessagingService.SafePublish(message);
        }

        private void SetBarcodeInHolder(object barcodeHolder)
        {
            (barcodeHolder as BarcodeHolder).SetBarcode();
        }

        private bool IsMoveScenario()
        {
            try
            {
                return base.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).Cast<IRobotInstrument>().All((IRobotInstrument r) => r.Robot.PlateTransferStyle == PlateTransferStyle.Move);
            }
            catch (Exception ex)
            {
                if (Application.Current != null && !Application.Current.Dispatcher.CheckAccess())
                {
                    bool isMove = false;
                    UIHelper.RunOnGuiThread(delegate
                    {
                        isMove = IsMoveScenario();
                    });
                    return isMove;
                }
                throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Scheduler could not determine if the arm was a 'move' category arm. Exception:") + ex.Message, ex);
            }
        }

        private string GetMoveProcedureName()
        {
            try
            {
                return base.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).Cast<IRobotInstrument>().First((IRobotInstrument r) => r.Robot.PlateTransferStyle == PlateTransferStyle.Move)
                    .InstanceName + " Move Plate";
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Scheduler could not determine the arm's 'move procedure name'. Exception:") + ex.Message, ex);
            }
        }

        private string GetCleanupMoveProcedureName()
        {
            try
            {
                return base.ProgramManager.CurrentProgram.Instruments.Where((Instrument i) => i is IRobotInstrument).Cast<IRobotInstrument>().First((IRobotInstrument r) => r.Robot.PlateTransferStyle == PlateTransferStyle.Move)
                    .InstanceName + " Finish Move";
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Scheduler could not determine the arm's 'cleanup procedure name'. Exception:") + ex.Message, ex);
            }
        }

        private string GetRobotWithPlateVariableName()
        {
            string empty = string.Empty;
            foreach (string robotVariableName in from i in base.ProgramManager.CurrentProgram.Instruments
                                                 where i is IRobotInstrument
                                                 select "Plate On " + i.InstanceName)
            {
                VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == robotVariableName);
                if (variableBase != null && !string.IsNullOrEmpty(variableBase.BaseValue))
                {
                    return variableBase.Name;
                }
            }
            return empty;
        }

        private void LogPlateEndingProcess(object logPlateData)
        {
            LogPlateData logPlateData2 = logPlateData as LogPlateData;
            if (logPlateData2 == null)
            {
                throw new InvalidOperationException("Scheduler - Log start process received an invalid argument: " + logPlateData.ToString());
            }
            string tableName = logPlateData2.TableName;
            InstrumentProcess processName = logPlateData2.ProcessName;
            string text = processName.InstrumentInstanceName + "_" + processName.Name;
            string variableName = logPlateData2.VariableName;
            bool clearVariable = logPlateData2.ClearVariable;
            if (variableName.Contains("<Robot/>"))
            {
                variableName = GetRobotWithPlateVariableName();
            }
            VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Scheduler - Log end of process - could not find variable named: " + variableName);
            }
            string barcode = variableBase.BaseValue;
            if (clearVariable)
            {
                variableBase.BaseValue = string.Empty;
            }
            string cleanName = ScheduleDataTableAccess.GetCleanName(text + "_End");
            string cleanName2 = ScheduleDataTableAccess.GetCleanName(text);
            string text2 = cleanName;
            List<string> list = new List<string> { "Barcode", cleanName };
            foreach (ColumnInfo item in RuntimeDataManager.GetColumnInfo(tableName).ToList())
            {
                if (item.Name != cleanName && item.Name.Contains(cleanName2 + "_Pass") && item.Name.EndsWith("End"))
                {
                    list.Add(item.Name);
                }
            }
            string[] array = (from r in RuntimeDataManager.GetAllRows(tableName, list.ToArray()).ToList()
                              where r.Length != 0 && r[0] == barcode
                              select r).FirstOrDefault();
            if (array != null)
            {
                int num = 1;
                for (int i = 1; i < array.Length && !string.IsNullOrWhiteSpace(array[i]); i++)
                {
                    num++;
                }
                if (num >= list.Count)
                {
                    string text3 = list[list.Count - 1];
                    string text4 = text3.Replace(cleanName2, "");
                    if (text4.ToLower().Contains("pass"))
                    {
                        int num2 = text4.ToLower().IndexOf("pass") + 5;
                        string s = text4.Substring(num2, text4.Length - num2).TrimEnd("_End".ToCharArray());
                        int result = -1;
                        if (!int.TryParse(s, out result))
                        {
                            throw new InvalidOperationException("Scheduler could not parse the pass number to create a new column. Last column: " + text3);
                        }
                        text2 = cleanName2 + "_Pass_" + (result + 1) + "_End";
                    }
                    else
                    {
                        text2 = cleanName2 + "_Pass_2_End";
                    }
                    RuntimeDataManager.AddColumn(tableName, text2, "TEXT");
                }
                else
                {
                    text2 = list[num];
                }
            }
            if (string.IsNullOrWhiteSpace(barcode))
            {
                string text5 = string.Empty;
                string nestName = GetRobotWithPlateVariableName();
                if (!string.IsNullOrEmpty(nestName))
                {
                    text5 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase x) => x.Name == nestName)?.BaseValue;
                }
                if (!(variableName == "Barcode Of Plate In Process") || string.IsNullOrEmpty(text5))
                {
                    throw new InvalidOperationException("Scheduler - Log Plate Ending Process couldn't execute since barcode was blank. Please verify value of variable " + variableName);
                }
                barcode = text5;
            }
            DateTime time = Clock.Get().Now;
            string text6 = Clock.Get().NowString;
            if (logPlateData2.TimeHolder != null)
            {
                time = logPlateData2.TimeHolder.Time;
                text6 = time.ToString(Clock.Get().DateTimeFormat);
            }
            RuntimeDataManager.InsertOrUpdate(tableName, "Barcode", barcode, new string[1] { text2 }, new string[1] { text6 });
            Log.Trace("Scheduler - Plate " + barcode + " finished process " + text);
            ProcessEndMessage message = new ProcessEndMessage(this, barcode, time, processName.Name, processName.PlateProcessName, processName.AssayName, processName.InstrumentInstanceName);
            MessagingService.SafePublish(message);
        }

        private void SetVariable(object arrayOfNameAndValue)
        {
            if (!(arrayOfNameAndValue is string[]) || (arrayOfNameAndValue as string[]).Length < 2)
            {
                throw new InvalidOperationException("Scheduler - Set Variable received an invalid argument: " + arrayOfNameAndValue.ToString());
            }
            string variableName = (arrayOfNameAndValue as string[])[0];
            string text = (arrayOfNameAndValue as string[])[1];
            (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName)
                .FirstOrDefault()
                ?? throw new InvalidOperationException("Scheduler - Set Variable could not find variable named: " + variableName))
                .BaseValue = Variable.ReplaceVariablesInText(text, base.ProgramManager.CurrentProgram.Variables);
        }

        private void SetVariablesOfAProcess(object instrumentProcess)
        {
            InstrumentProcess instrumentProcess2 = instrumentProcess as InstrumentProcess;
            if (instrumentProcess2 == null)
            {
                throw new InvalidOperationException("Round Robin Scheduler could not set the variables on process " + instrumentProcess.ToString());
            }
            foreach (VariableBase variable in instrumentProcess2.GetVariablesToSet())
            {
                if (base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Strategy." + variable.Name))
                {
                    SetVariable(new string[2]
                    {
                        "Strategy." + variable.Name,
                        Variable.ReplaceVariablesInText(variable.BaseValue, base.ProgramManager.CurrentProgram.Variables)
                    });
                }
                else if (base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == variable.Name))
                {
                    SetVariable(new string[2]
                    {
                        variable.Name,
                        Variable.ReplaceVariablesInText(variable.BaseValue, base.ProgramManager.CurrentProgram.Variables)
                    });
                }
                if (variable.Name == "Input Throttle (min)")
                {
                    TimeSpan timeSpan = TimeSpan.FromMinutes(double.Parse(Variable.ReplaceVariablesInText(variable.BaseValue, base.ProgramManager.CurrentProgram.Variables)));
                    Clock clock = Clock.Get();
                    clock.AddEventTime(clock.Now + timeSpan + TimeSpan.FromSeconds(1.0));
                }
            }
            VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Current Labware");
            if (variableBase == null)
            {
                return;
            }
            PlateProcess plateProcess = ((instrumentProcess2.Parent is PoolProcess) ? (instrumentProcess2.Parent.Parent as PlateProcess) : (instrumentProcess2.Parent as PlateProcess));
            if (plateProcess == null && instrumentProcess2.Parent is PoolProcess)
            {
                plateProcess = instrumentProcess2.Parent.Parent as PlateProcess;
            }
            if (plateProcess != (plateProcess.Parent as WorkcellProcess).StartupProcess && plateProcess != (plateProcess.Parent as WorkcellProcess).ShutdownProcess)
            {
                if (plateProcess.SelectedLabware == null)
                {
                    throw new InvalidOperationException("Scheduler cannot set the Current Labware variable since plate process '" + plateProcess.Name + "' has a null value for selected labware.");
                }
                variableBase.BaseValue = plateProcess.SelectedLabware.Name;
            }
        }

        private void SetVariablesOfNextProcess(object instrumentProcess)
        {
            foreach (VariableBase variable in ((instrumentProcess as InstrumentProcess) ?? throw new InvalidOperationException("Round Robin Scheduler could not set the variables on process " + instrumentProcess.ToString())).GetVariablesToSet())
            {
                if (base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Strategy." + variable.Name))
                {
                    SetVariable(new string[2]
                    {
                        "Strategy." + variable.Name,
                        Variable.ReplaceVariablesInText(variable.BaseValue, base.ProgramManager.CurrentProgram.Variables)
                    });
                }
                else if (base.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == variable.Name))
                {
                    SetVariable(new string[2]
                    {
                        variable.Name,
                        Variable.ReplaceVariablesInText(variable.BaseValue, base.ProgramManager.CurrentProgram.Variables)
                    });
                }
            }
        }

        private void SetLabware(object labwareData)
        {
            SetLabwareData data = labwareData as SetLabwareData;
            if (data == null)
            {
                throw new InvalidOperationException("Scheduler could not set current labware as labware data object was null");
            }
            string tableName = RuntimeDataManager.CleanName(data.Assay.Name + "_" + data.PlateProcess.Name + "_Runtime");
            IEnumerable<string[]> allRows = RuntimeDataManager.GetAllRows(tableName, new string[2] { "Barcode", "Labware_Type" });
            VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == data.VariableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Scheduler could not set Current Labware since the variable '" + data.VariableName + "' could not be found");
            }
            if (string.IsNullOrWhiteSpace(variableBase.BaseValue))
            {
                return;
            }
            foreach (string[] item in allRows)
            {
                if (item.Length == 2 && !string.IsNullOrWhiteSpace(item[0]) && item[0] == variableBase.BaseValue && !string.IsNullOrWhiteSpace(item[1]) && item[1].ToLower() != "null")
                {
                    VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == "Current Labware");
                    if (variableBase2 != null)
                    {
                        variableBase2.BaseValue = item[1];
                    }
                }
            }
        }

        private bool IsPlatePartOfPlateProcess(string barcode, string tableName)
        {
            string value = RuntimeDataManager.GetValue2(tableName, "Barcode", barcode, "Barcode");
            if (string.IsNullOrWhiteSpace(value) || value.ToLower() == "null")
            {
                return false;
            }
            return true;
        }

        private IEnumerable<string> GetAllActiveBarcodesInWorkcell()
        {
            foreach (WorkcellProcess assay in base.ProgramManager.CurrentProgram.Assays)
            {
                foreach (Process subProcess in assay.SubProcesses)
                {
                    string tableName = RuntimeDataManager.CleanName(assay.Name + " " + subProcess.Name + "_Runtime");
                    if (!RuntimeDataManager.ContainsTable(tableName))
                    {
                        continue;
                    }
                    foreach (string[] allRow in RuntimeDataManager.GetAllRows(tableName, new string[1] { "Barcode" }))
                    {
                        yield return allRow[0];
                    }
                }
            }
        }

        public void SetStrategy(object strategy)
        {
            (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == "Strategy").FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Cannot set strategy as no variable named 'Strategy' was found")).BaseValue = strategy.ToString();
        }

        public void SetTransition(object plateTransition)
        {
            base.ProgramManager.CurrentProgram.ActivePlateTransition = plateTransition as PlateTransition;
        }

        public void SetProcessNames(object instrumentOrWorkflowProcess)
        {
            Process process = instrumentOrWorkflowProcess as Process;
            if (process == null)
            {
                throw new InvalidOperationException("Scheduler - could not parse argument '" + instrumentOrWorkflowProcess.ToString() + "' to a Process");
            }
            (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentInstrumentProcessVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Cannot set Current Instrument Process as no variable named '" + VariableNameHelper.CurrentInstrumentProcessVariableName + "' was found")).BaseValue = process.Name;
            PlateProcess plateProcess = (process.Parent is PoolProcess) ? (process.Parent.Parent as PlateProcess) : (process.Parent as PlateProcess);

            if (plateProcess == null)
            {
                throw new InvalidOperationException("Scheduler - could not parse argument '" + process.Parent.ToString() + "' to a pool or PlateProcess");
            }
           
            (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Cannot set Current Plate Process as no variable named '" + VariableNameHelper.CurrentPlateProcessVariableName + "' was found")).BaseValue = plateProcess.Name;
            WorkcellProcess workcellProcess = plateProcess.Parent as WorkcellProcess;
            if (workcellProcess == null)
            {
                throw new InvalidOperationException("Scheduler - could not parse parent of plate proces '" + plateProcess.Parent.ToString() + "' to a PlateProcess");
            }
            VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName).FirstOrDefault();
            if (variableBase == null)
            {
                throw new InvalidOperationException("Scheduler - Cannot set " + VariableNameHelper.CurrentWorkcellProcessVariableName + " as no variable named '" + VariableNameHelper.CurrentWorkcellProcessVariableName + "' was found");
            }
            VariableBase variableBase2 = base.ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == VariableNameHelper.CurrentRunIdVariable);
            if (variableBase2 != null)
            {
                variableBase2.BaseValue = workcellProcess.CurrentRunID;
            }
            if (variableBase.BaseValue != workcellProcess.Name)
            {
                variableBase.BaseValue = workcellProcess.Name;
                base.ProgramManager.SetupUserLog(workcellProcess);
            }
        }

        private string GetPlateOnInstrument(Instrument instrument)
        {
            if (instrument.Nests.Count > 1)
            {
                throw new InvalidOperationException("too many nests to determine if a plate is on one nest.");
            }
            string name = "Plate On " + instrument.InstanceName;
            return base.ProgramManager.CurrentProgram.Parameters.GetValue<string>(name);
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return new WorkFlow[0];
        }

        public override WorkFlow Create()
        {
            return new RoundRobbinScheduler();
        }

        public object GetView(ViewContext context)
        {
            if (context == ViewContext.Properties)
            {
                SchedulerPropertiesView propertiesView = new SchedulerPropertiesView
                {
                    DataContext = this
                };
                AdvancedCommandPropertiesView advancedPropertiesView = new AdvancedCommandPropertiesView
                {
                    DataContext = this
                };
                return new WorkFlowPropertiesTabControlView(propertiesView, advancedPropertiesView, null, this);
            }
            return null;
        }

        private bool IsShutdownFinished(WorkcellProcess assay)
        {
            bool flag = true;
            try
            {
                return assay.ShutdownProcess.Finished();
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "IsShutdownFinished");
                return false;
            }
        }

        private bool IsStartupFinished(WorkcellProcess assay)
        {
            bool flag = true;
            try
            {
                return assay.StartupProcess.Finished(checkForOrphanedPlates: false);
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "IsStartupFinished");
                return false;
            }
        }

        private bool IsPlateProcessPortionFinished(WorkcellProcess assay)
        {
            bool flag = true;
            try
            {
                foreach (Process subProcess in assay.SubProcesses)
                {
                    if (!subProcess.Finished())
                    {
                        flag = false;
                    }
                    else
                    {
                        if (subProcess is PlateProcess)
                        {
                            var p = subProcess.SubProcesses.LastOrDefault() as InstrumentProcess;
                            p.IsFinished = true;
                            p.IsRunning = false;
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "IsPlateProcessPortionFinished");
                flag = false;
            }
            if (flag)
            {
                VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v is StringVariable && v.Name.StartsWith("Plate On ") && !string.IsNullOrWhiteSpace(v.BaseValue)).FirstOrDefault();
                if (variableBase != null)
                {
                    Log.WriteLine("Scheduler found plate processes to be finished, but found that the variable '" + variableBase.Name + "' still contained the value '" + variableBase.BaseValue + "'.");
                }
            }
            return flag;
        }

        private void AddStartOnInstrumentOperation(InstrumentProcess thisInstrumentProcess, string dataTableName, SequentialWorkflow sequenceToAdd)
        {
            string nestVariableName = thisInstrumentProcess.GetNestVariableName();
            if (string.IsNullOrWhiteSpace(nestVariableName))
            {
                return;
            }
            ActionWorkflow workflow = new ActionWorkflow(LogPlateStartingProcess, new LogPlateData(dataTableName, thisInstrumentProcess, nestVariableName, LogPlateStatus.Get))
            {
                DescriptionText = "Logging process start."
            };
            sequenceToAdd.AddToSequence(workflow);
            foreach (string runProcedureName in thisInstrumentProcess.GetRunProcedureNames())
            {
                CallProcedureWorkflow workflow2 = new CallProcedureWorkflow
                {
                    ProcedureName = runProcedureName
                };
                sequenceToAdd.AddToSequence(workflow2);
                sequenceToAdd.AddToSequence(new ActionWorkflow(delegate
                {
                    thisInstrumentProcess.OnRun();
                }, null)
                {
                    DescriptionText = thisInstrumentProcess.Name + ".OnRun()"
                });
            }
            ActionWorkflow workflow3 = new ActionWorkflow(LogPlateEndingProcess, new LogPlateData(dataTableName, thisInstrumentProcess, nestVariableName, LogPlateStatus.Get))
            {
                DescriptionText = "Logging process end."
            };
            sequenceToAdd.AddToSequence(workflow3);
        }

        private ProcessStatus GetStatusOfStartPlateOnInstrumentOperation(InstrumentProcess instrumentProcess)
        {
            switch (instrumentProcess.Instrument.Status)
            {
                case InstrumentStatus.Error:
                    ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.Error, "Instrument in error");
                    return ProcessStatus.Error;
                case InstrumentStatus.Busy:
                    ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.Busy, "Instrument reports busy");
                    return ProcessStatus.Busy;
                case InstrumentStatus.Locked:
                    ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.Locked, "Instrument is locked");
                    return ProcessStatus.Locked;
                case InstrumentStatus.Ready:
                    {
                        WorkcellProcess workcellProcess = instrumentProcess.Parent.Parent as WorkcellProcess;
                        PlateProcess plateProcess = instrumentProcess.Parent as PlateProcess;
                        if (workcellProcess == null || plateProcess == null)
                        {
                            throw new InvalidOperationException("Scheduler could not verify workcell process or plate process for instrument process: " + instrumentProcess.Name);
                        }
                        string nestName = instrumentProcess.GetNestVariableName();
                        if (string.IsNullOrWhiteSpace(nestName))
                        {
                            throw new InvalidOperationException("Scheduler could not find nest name for process: " + instrumentProcess.Name);
                        }
                        VariableBase variableBase = base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == nestName).FirstOrDefault();
                        if (variableBase == null)
                        {
                            throw new InvalidOperationException("Scheduler could not find nest variable for process '" + instrumentProcess.Name + "' by name of '" + nestName + "'");
                        }
                        string baseValue = variableBase.BaseValue;
                        if (string.IsNullOrWhiteSpace(baseValue))
                        {
                            ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.ReadyToTakePlate, "Start Plate On Instrument Operation: Nest variable is empty");
                            return ProcessStatus.ReadyToTakePlate;
                        }
                        if (BarcodeFoundInPlateProcess(workcellProcess.StartupProcess, baseValue))
                        {
                            ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.Busy, "Start Plate On Instrument Operation: Nest variable occupied by '" + baseValue + "' but that barcode is found in plate process '" + workcellProcess.StartupProcess.Name + "'");
                            return ProcessStatus.Busy;
                        }
                        foreach (Process subProcess in workcellProcess.SubProcesses)
                        {
                            if (BarcodeFoundInPlateProcess(subProcess as PlateProcess, baseValue))
                            {
                                ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.Busy, "Start Plate On Instrument Operation: Nest variable occupied by '" + baseValue + "' but that barcode is found in plate process '" + subProcess.Name + "'");
                                return ProcessStatus.Busy;
                            }
                        }
                        if (BarcodeFoundInPlateProcess(workcellProcess.ShutdownProcess, baseValue))
                        {
                            ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.Busy, "Start Plate On Instrument Operation: Nest variable occupied by '" + baseValue + "' but that barcode is found in plate process '" + workcellProcess.ShutdownProcess.Name + "'");
                            return ProcessStatus.Busy;
                        }
                        ProcessStatus? processStatus = instrumentProcess.InitialStatusCheck(baseValue);
                        if (processStatus.HasValue)
                        {
                            return processStatus.Value;
                        }
                        ProcessStatusRecordManager.AddOrSetStatus(instrumentProcess, ProcessStatus.ReadyToGivePlate, "Start Plate On Instrument Operation: unowned barcode '" + baseValue + "' found on nest");
                        return ProcessStatus.ReadyToGivePlate;
                    }
                default:
                    throw new InvalidOperationException(Name + " could not determine instrument status");
            }
        }

        private bool BarcodeFoundInPlateProcess(PlateProcess plateProcess, string barcode)
        {
            string dataTableName = plateProcess.GetDataTableName();
            if (RuntimeDataManager.GetAllRows(dataTableName, new string[1] { "Barcode" }).ToList().Any((string[] row) => row.Length != 0 && row[0] == barcode))
            {
                return true;
            }
            return false;
        }

        public Procedure CreateProcedure(string procedureName)
        {
            Procedure existing = null;
            Application.Current.Dispatcher.Invoke(delegate
            {
                if (base.ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == procedureName))
                {
                    existing = base.ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == procedureName).FirstOrDefault();
                    if (existing == null)
                    {
                        throw new InvalidOperationException("A procedure named " + procedureName + "exists but was not recovered by the necessary InstrumentProcess");
                    }
                }
                else
                {
                    Procedure.Create(procedureName, base.ProgramManager.CurrentProgram, open: false);
                    existing = base.ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == procedureName).FirstOrDefault();
                    if (existing == null)
                    {
                        throw new InvalidOperationException("A procedure named " + procedureName + "was created but was not recovered by the necessary InstrumentProcess");
                    }
                }
            });
            return existing;
        }

        private void WriteToSchedulerLog(string logText)
        {
            LogWorkflowTrace(logText);
        }

        public void SendPlateGetStartMessage(object startMessageProperties)
        {
            StartMessageProperties properties = startMessageProperties as StartMessageProperties;
            string barcode = properties.Barcode;
            if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Nest)
            {
                barcode = (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == properties.NestVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Process start message could not find variable named '" + properties.NestVariableName + "'")).BaseValue;
            }
            else if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Unknown || properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.NoPlateAssociated)
            {
                barcode = string.Empty;
            }
            DateTime now = Clock.Get().Now;
            PlateGetStartMessage message = new PlateGetStartMessage(this, barcode, now, properties.EstimatedDuration, properties.EndingInstrumentProcess, properties.PlateProcess, properties.WorkcellProcess, properties.InstrumentInstanceName);
            MessagingService.SafePublish(message);
            if (properties.TimeHolder != null)
            {
                properties.TimeHolder.Time = now;
            }
        }

        public void SendPlateGetEndMessage(object endMessageProperties)
        {
            EndMessageProperties properties = endMessageProperties as EndMessageProperties;
            string barcode = properties.Barcode;
            if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Nest)
            {
                barcode = (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == properties.NestVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Process start message could not find variable named '" + properties.NestVariableName + "'")).BaseValue;
            }
            else if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Unknown || properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.NoPlateAssociated)
            {
                barcode = string.Empty;
            }
            DateTime now = Clock.Get().Now;
            PlateGetEndMessage message = new PlateGetEndMessage(this, barcode, now, properties.EndingInstrumentProcess, properties.PlateProcess, properties.WorkcellProcess, properties.InstrumentInstanceName);
            MessagingService.SafePublish(message);
        }

        public void SendPlatePutStartMessage(object startMessageProperties)
        {
            StartMessageProperties properties = startMessageProperties as StartMessageProperties;
            string barcode = properties.Barcode;
            if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Nest)
            {
                barcode = (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == properties.NestVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Process start message could not find variable named '" + properties.NestVariableName + "'")).BaseValue;
            }
            else if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Unknown || properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.NoPlateAssociated)
            {
                barcode = string.Empty;
            }
            DateTime now = Clock.Get().Now;
            PlatePutStartMessage message = new PlatePutStartMessage(this, barcode, now, properties.EstimatedDuration, properties.EndingInstrumentProcess, properties.PlateProcess, properties.WorkcellProcess, properties.InstrumentInstanceName);
            MessagingService.SafePublish(message);
        }

        public void SendPlatePutEndMessage(object endMessageProperties)
        {
            EndMessageProperties properties = endMessageProperties as EndMessageProperties;
            string barcode = properties.Barcode;
            if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Nest)
            {
                barcode = (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == properties.NestVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Process start message could not find variable named '" + properties.NestVariableName + "'")).BaseValue;
            }
            else if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Unknown || properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.NoPlateAssociated)
            {
                barcode = string.Empty;
            }
            DateTime now = Clock.Get().Now;
            PlatePutEndMessage message = new PlatePutEndMessage(this, barcode, now, properties.EndingInstrumentProcess, properties.PlateProcess, properties.WorkcellProcess, properties.InstrumentInstanceName);
            MessagingService.SafePublish(message);
        }

        public void SendProcessStartMessage(object startMessageProperties)
        {
            StartMessageProperties properties = startMessageProperties as StartMessageProperties;
            string barcode = properties.Barcode;
            if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Nest)
            {
                barcode = (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == properties.NestVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Process start message could not find variable named '" + properties.NestVariableName + "'")).BaseValue;
            }
            else if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Unknown || properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.NoPlateAssociated)
            {
                barcode = string.Empty;
            }
            DateTime now = Clock.Get().Now;
            ProcessStartMessage message = new ProcessStartMessage(this, barcode, now, properties.EstimatedDuration, properties.EndingInstrumentProcess, properties.PlateProcess, properties.WorkcellProcess, properties.InstrumentInstanceName);
            MessagingService.SafePublish(message);
        }

        public void SendProcessEndMessage(object endMessageProperties)
        {
            EndMessageProperties properties = endMessageProperties as EndMessageProperties;
            _ = properties.Barcode;
            if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Nest)
            {
                _ = (base.ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == properties.NestVariableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Process start message could not find variable named '" + properties.NestVariableName + "'")).BaseValue;
            }
            else if (properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.Unknown || properties.BarcodeSettingScheme == StartAndEndMessageBarcodeScheme.NoPlateAssociated)
            {
                _ = string.Empty;
            }
            _ = Clock.Get().Now;
        }
    }
}
