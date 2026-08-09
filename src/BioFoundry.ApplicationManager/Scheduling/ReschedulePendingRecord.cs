using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class ReschedulePendingRecord
    {
        public string WorkcellProcessName { get; set; }

        public string PlateProcessName { get; set; }

        public List<string> Barcodes { get; set; } = new List<string>();

    }
}
