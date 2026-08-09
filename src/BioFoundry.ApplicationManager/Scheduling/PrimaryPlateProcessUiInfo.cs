using BioFoundry.ApplicationManager.Instruments;
using ScheduleLib.GanttChart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class PrimaryPlateProcessUiInfo
    {
        public string WorkcellProcessName { get; set; }

        public string PlateProcessName { get; set; }

        public string WorklistTableName { get; set; } = "";


        public string SinglePlateTimeMin { get; set; } = "";


        public GanttRow TemplateGanttRow { get; set; }

        public List<string> Barcodes { get; set; }

        public List<GanttRow> ScheduleGanttRows { get; set; }

        public List<InstrumentOccupationEvent> ScheduleEvents { get; set; }
    }
}
