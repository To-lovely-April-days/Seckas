using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public class ProcessStatusInformation
    {
        public string AssayName { get; set; }

        public string PlateProcessName { get; set; }

        public string ProcessName { get; set; }

        public ProcessStatus Status { get; set; }

        public string Reason { get; set; }

        public ProcessStatusInformation(string assayName, string plateProcessName, string processName, ProcessStatus status, string reason)
        {
            AssayName = assayName;
            PlateProcessName = plateProcessName;
            ProcessName = processName;
            Status = status;
            Reason = reason;
        }
    }
}
