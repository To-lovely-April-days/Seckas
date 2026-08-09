using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public class ScheduledEventsAndWorklistInfo : ScheduledEventsInfo
    {
        public string PlateProcessWorklistName { get; set; }

        public string EventDataProvider_InstrumentName { get; set; }

        public string EventDataProvider_InstrumentProcessName { get; set; }

        public string EventDataProvider_DefaultLabware { get; set; }

        public string EventDataProvider_BatchOwner { get; set; }

        public string EventDataProvider_Command { get; set; }

        public bool ClearWorklist { get; set; } = true;

    }
}
