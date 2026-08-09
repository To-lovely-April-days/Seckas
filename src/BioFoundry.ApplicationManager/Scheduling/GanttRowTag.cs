using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class GanttRowTag
    {
        public const string ROW_ID_SEPARATOR = "/";

        public string PlateProcess { get; set; }

        public string WorkcellProcess { get; set; }

        public bool Started { get; set; }

        public DateTime StartedTime { get; set; }

        public string RunId { get; set; }

        public string Barcode { get; set; }

        public GanttRowTag(string barcode, string workcellProcess, string plateProcess)
        {
            Barcode = barcode;
            WorkcellProcess = workcellProcess;
            PlateProcess = plateProcess;
            Started = false;
            StartedTime = DateTime.MinValue;
        }

        public GanttRowTag(string barcode, string workcellProcess, string plateProcess, string runId)
            : this(barcode, workcellProcess, plateProcess)
        {
            RunId = runId;
        }

        public override string ToString()
        {
            return Barcode + "/" + PlateProcess + "/" + WorkcellProcess + (string.IsNullOrEmpty(RunId) ? "" : ("/" + RunId));
        }

        public bool Equals(GanttRowTag tag)
        {
            if (tag != null && RunId == tag.RunId && Barcode == tag.Barcode && WorkcellProcess == tag.WorkcellProcess)
            {
                return PlateProcess == tag.PlateProcess;
            }
            return false;
        }

        public bool MatchesPlateProcess(string tag)
        {
            string[] array = tag.Split(new string[1] { "/" + WorkcellProcess }, StringSplitOptions.RemoveEmptyEntries);
            if (array.Length >= 3 && WorkcellProcess == array[1])
            {
                return PlateProcess == array[2];
            }
            return false;
        }

        public bool MatchesPlate(string tag)
        {
            string[] array = tag.Split(new string[1] { "/" + WorkcellProcess }, StringSplitOptions.RemoveEmptyEntries);
            if (array.Length >= 4 && Barcode == array[0] && WorkcellProcess == array[1] && PlateProcess == array[2])
            {
                return RunId == array[3];
            }
            return false;
        }
    }
}
