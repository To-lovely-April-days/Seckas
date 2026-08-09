using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Scheduling;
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
    public class DeadlockResolutionManager
    {
        private ProgramManager ProgramManagerPrivate;

        private IMessagingService MessagingServicePrivate;

        private DateTime LastActiveTimePrivate = Clock.Get().Now;

        private int SchedulerPassesPrivate;

        private readonly Dictionary<DeadlockResolution, List<InstrumentProcess>> FrozenProcessesDictionary = new();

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

        public DateTime LastActiveTime
        {
            get
            {
                return LastActiveTimePrivate;
            }
            set
            {
                if (LastActiveTimePrivate != value)
                {
                    LastActiveTimePrivate = value;
                }
            }
        }

        public int SchedulerPasses
        {
            get
            {
                return SchedulerPassesPrivate;
            }
            set
            {
                if (SchedulerPassesPrivate != value)
                {
                    SchedulerPassesPrivate = value;
                }
            }
        }

        public DeadlockResolution CurrentResolution { get; set; }

        public DeadlockResolutionManager()
        {
            MessagingService.Subscribe<ProgramRunMessage>(delegate
            {
                Reset();
            });
        }

        public void Reset()
        {
            LastActiveTime = Clock.Get().Now;
            SchedulerPasses = 0;
        }

        public IEnumerable<DeadlockResolution> GetResolutions()
        {
            List<DeadlockResolution> list = new();
            if (CurrentResolution != null)
            {
                list.Add(CurrentResolution);
            }
            return list;
        }

        public bool IsThisADeadlock(Process currentProcess, Process nextProcess)
        {
            return false;
        }

        public void RegisterDeadlock(InstrumentProcess currentProcess, Process nextProcess, WorkcellProcess assay)
        {
            Instrument resolutionInstrument = null;
            foreach (Instrument instrument in BootStrapCache.ProgramManager.CurrentProgram.Instruments)
            {
                if (instrument is IDeadlockResolutionInstrument && (instrument as IDeadlockResolutionInstrument).IsAvailableForRecovery)
                {
                    resolutionInstrument = instrument;
                }
            }
            if (resolutionInstrument == null)
            {
                throw new InvalidOperationException("'IsDisable Deadlock Resolution' is checked, but no resolution instrument could be found");
            }
            InstrumentProcess instrumentProcess = resolutionInstrument.Processes.Where((InstrumentProcess p) => p.Name == (resolutionInstrument as IDeadlockResolutionInstrument).ResolutionProcessName).FirstOrDefault();
            if (instrumentProcess == null)
            {
                throw new InvalidOperationException("Deadlock Resolution could not be created as a recovery process could not be obtained from instrument '" + resolutionInstrument.Name + "'");
            }
            DeadlockResolution deadlockResolution = new(currentProcess, instrumentProcess, nextProcess, assay);
            List<InstrumentProcess> frozenList = GetFrozenList(currentProcess);
            FrozenProcessesDictionary.Add(deadlockResolution, frozenList);
            foreach (InstrumentProcess item in frozenList)
            {
                item.BlockingDeadlockResolution = deadlockResolution;
            }
            CurrentResolution = deadlockResolution;
        }

        private List<InstrumentProcess> GetFrozenList(InstrumentProcess currentProcess)
        {
            PlateProcess plateProcess = currentProcess.Parent as PlateProcess;
            if (plateProcess == null && currentProcess.Parent != null)
            {
                plateProcess = currentProcess.Parent.Parent as PlateProcess;
            }
            if (plateProcess == null)
            {
                throw new InvalidOperationException("DeadlockResolutionManager could not find the plate process parent for process '" + currentProcess.Name + "'");
            }
            List<InstrumentProcess> allInstrumentProcesses = plateProcess.GetAllInstrumentProcesses();
            if (!allInstrumentProcesses.Contains(currentProcess))
            {
                throw new InvalidOperationException("DeadlockResolutionManager could not find currentProcess in list of instrument processes");
            }
            int num = allInstrumentProcesses.IndexOf(currentProcess);
            List<InstrumentProcess> list = new();
            for (int i = 0; i < num; i++)
            {
                list.Add(allInstrumentProcesses[i]);
            }
            return list;
        }

        public void Unfreeze(DeadlockResolution resolution)
        {
            if (resolution != CurrentResolution)
            {
                return;
            }
            foreach (InstrumentProcess item in FrozenProcessesDictionary[CurrentResolution])
            {
                item.BlockingDeadlockResolution = null;
            }
            CurrentResolution = null;
        }

        public void CheckForDeadlock(WorkcellProcess assay)
        {
            if (CheckForDeadlockByTimeout(assay.DeadlockInactivityTimeoutInSeconds * 0.7))
            {
                InstrumentProcess ifMultiplateProcessCulprit = GetIfMultiplateProcessCulprit(assay);
                if (ifMultiplateProcessCulprit == null)
                {
                    ifMultiplateProcessCulprit = GetIfSinglePlateProcess(assay);
                }
            }
        }

        public bool CheckForDeadlockByTimeout(double assayDeadlockTimeoutInSeconds)
        {
            bool flag = false;
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                if (instrument.Status == InstrumentStatus.Busy)
                {
                    Reset();
                    flag = true;
                }
            }
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                foreach (InstrumentProcess allInstrumentSubProcess in assay.GetAllInstrumentSubProcesses())
                {
                    if (allInstrumentSubProcess.Category == ProcessCategory.Incubate && !allInstrumentSubProcess.Finished())
                    {
                        flag = true;
                    }
                }
            }
            if (!flag && SchedulerPasses >= 10 && LastActiveTime + TimeSpan.FromSeconds(assayDeadlockTimeoutInSeconds) < Clock.Get().Now)
            {
                return true;
            }
            return false;
        }

        public bool WillInduceDeadlock(InstrumentProcess currentProcess, InstrumentProcess nextProcess, WorkcellProcess assay, out string reason)
        {
            if (!assay.EnableDeadlockPrevention)
            {
                reason = string.Empty;
                return false;
            }
            reason = string.Empty;
            if (currentProcess == null || nextProcess == null)
            {
                return false;
            }
            bool result = false;
            foreach (DeadlockBase deadlockType in assay.DeadlockTypes)
            {
                if (deadlockType.PreventThisDeadlock && deadlockType.DeadlockWillOccur(currentProcess, nextProcess, assay))
                {
                    deadlockType.DeadlockWillOccur(currentProcess, nextProcess, assay);
                    result = true;
                    reason = deadlockType.Description;
                }
            }
            return result;
        }

        private InstrumentProcess GetIfMultiplateProcessCulprit(WorkcellProcess assay)
        {
            InstrumentProcess result = null;
            foreach (Process subProcess in assay.SubProcesses)
            {
                List<InstrumentProcess>? instrumentProcesses = (subProcess as PlateProcess)?.GetAllInstrumentProcesses();
                MultiPlateInstrumentProcess? multiPlateInstrumentProcess = instrumentProcesses?.Where((InstrumentProcess p) => p is MultiPlateInstrumentProcess).FirstOrDefault() as MultiPlateInstrumentProcess;
                if (multiPlateInstrumentProcess == null)
                {
                    continue;
                }
                int index = instrumentProcesses.IndexOf(multiPlateInstrumentProcess);
                instrumentProcesses = instrumentProcesses.Where((InstrumentProcess p) => instrumentProcesses.IndexOf(p) < index).ToList();
                foreach (MultiPlateInstrumentProcess sisterProcess in multiPlateInstrumentProcess.GetSisterProcesses())
                {
                    PlateProcess plateProcess = sisterProcess.Parent as PlateProcess;
                    if (plateProcess == null)
                    {
                        plateProcess = sisterProcess.Parent.Parent as PlateProcess;
                    }
                    List<InstrumentProcess> allInstrumentProcesses = plateProcess.GetAllInstrumentProcesses();
                    foreach (InstrumentProcess partnerInstrumentProcedure in allInstrumentProcesses)
                    {
                        if (allInstrumentProcesses.IndexOf(partnerInstrumentProcedure) < allInstrumentProcesses.IndexOf(sisterProcess) && instrumentProcesses.Any((InstrumentProcess p) => p == partnerInstrumentProcedure && partnerInstrumentProcedure.GetStatus() == ProcessStatus.ReadyToGivePlate))
                        {
                            result = partnerInstrumentProcedure;
                        }
                    }
                }
            }
            return result;
        }

        private InstrumentProcess GetIfSinglePlateProcess(WorkcellProcess assay)
        {
            IEnumerable<InstrumentProcess> lastBusyProcesses = from s in assay.SubProcesses
                                                               where s.SubProcesses.Count >= 4
                                                               select s into plateProcess
                                                               select (from p in (plateProcess as PlateProcess).GetAllInstrumentProcesses().Skip(1).Reverse()
                                                                       .Skip(1)
                                                                       where p.GetStatus() == ProcessStatus.Busy
                                                                       select p).FirstOrDefault() into p
                                                               where p != null
                                                               select p;
            lastBusyProcesses.Where((InstrumentProcess bp) => assay.SubProcesses.Any((Process plateProcess) => (plateProcess as PlateProcess).GetAllInstrumentProcesses().Any((InstrumentProcess ip) => ip.Instrument == bp.Instrument && ip.GetStatus() == ProcessStatus.ReadyToGivePlate))).FirstOrDefault();
            (from s in assay.SubProcesses
             where s.SubProcesses.Count >= 4
             select s into plateProcess
             select (from p in (plateProcess as PlateProcess).GetAllInstrumentProcesses()
                     where p.GetStatus() == ProcessStatus.Busy && !lastBusyProcesses.Any((InstrumentProcess busyProcess) => busyProcess == p) && lastBusyProcesses.Any((InstrumentProcess busyProcess) => busyProcess.Instrument == p.Instrument)
                     select p).FirstOrDefault() into p
             where p != null
             select p).ToList();
            return (from ip in (from ip in assay.SubProcesses.Where((Process s) => s.SubProcesses.Count >= 4).SelectMany((Process plateProcess) => (plateProcess as PlateProcess).GetAllInstrumentProcesses()).ToList()
                                where lastBusyProcesses.Any((InstrumentProcess lbp) => lbp.InstrumentInstanceName == ip.InstrumentInstanceName && lbp != ip)
                                select ip).ToList()
                    where ip.GetStatus() == ProcessStatus.ReadyToGivePlate
                    select ip).FirstOrDefault();
        }
    }
}
