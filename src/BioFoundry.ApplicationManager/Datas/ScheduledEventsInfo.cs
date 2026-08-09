using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public class ScheduledEventsInfo
    {
        private List<InstrumentOccupationEvent> _events;

        public string PrimaryPlateProcessName { get; set; }

        public List<InstrumentOccupationEvent> Events
        {
            get
            {
                return _events;
            }
            set
            {
                _events = value;
                InstrumentOccupationEvent.NullUnusedObjects(_events);
            }
        }

        public string EventData { get; set; }

        public Dictionary<string, string> CycleSpecificData { get; set; }
    }
}
