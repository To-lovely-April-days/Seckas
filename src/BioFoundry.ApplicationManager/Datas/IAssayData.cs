using BioFoundry.ApplicationManager.Processes;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public interface IAssayData
    {
        WorkcellProcess Assay { get; set; }

        DateTime? StartTime { get; set; }

        TimeSpan Duration { get; set; }

        DateTime? EndTime { get; set; }

        string AssayName { get; }

        string Notes { get; set; }

        string Output { get; set; }

        AssayStatus Status { get; set; }

        string RunId { get; set; }

        IEnumerable<StartupVariableSetting> Parameters { get; set; }

        double Priority { get; set; }

        string RunAfter { get; set; }

        WorkcellProcessRunMode RunMode { get; set; }

        string ScheduledBy { get; set; }

        XRelayCommand ShowRunDurationCalculator { get; }

        bool IsChanged { get; set; }

        Dictionary<string, string> Changed { get; }

        Dictionary<string, string> GetCurrentValues();

        string GetParametersAsString();
    }
}
