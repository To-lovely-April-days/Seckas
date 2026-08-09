using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class ProcessStatusRecordManager : BindableBase
    {
        private ProgramManager ProgramManagerPrivate; 
        private WorkcellProcess SelectedWorkcellProcessPrivate; 
        private DataTable DataTablePrivate; 
        private ObservableCollection<ProcessStatusInformation> ProcessStatusesPrivate = new ObservableCollection<ProcessStatusInformation>();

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

        public ObservableCollection<WorkcellProcess> WorkcellProcesses => ProgramManager.CurrentProgram.Assays;

        public WorkcellProcess SelectedWorkcellProcess
        {
            get
            {
                if (!WorkcellProcesses.Contains(SelectedWorkcellProcessPrivate))
                {
                    SelectedWorkcellProcessPrivate = WorkcellProcesses.FirstOrDefault();
                }
                return SelectedWorkcellProcessPrivate;
            }
            set
            {
              SetProperty(ref SelectedWorkcellProcessPrivate, value);
            }
        }

        public DataTable DataTable
        {
            get
            {
                return DataTablePrivate;
            }
            set
            {
                SetProperty(ref DataTablePrivate, value);
            }
        }

        public ObservableCollection<ProcessStatusInformation> ProcessStatuses
        {
            get
            {
                return ProcessStatusesPrivate;
            }
            set
            {
                SetProperty(ref ProcessStatusesPrivate, value);
            }
        }

        public void AddOrSetStatus(Process process, ProcessStatus status, string reason)
        {
            process.LastStatus = status;
            process.StatusReason = reason;
        }
    }
}
