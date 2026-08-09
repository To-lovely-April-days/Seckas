using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class Schedule
    {
        public ObservableCollection<InstrumentOccupationEvent> Events { get; set; }

        public Schedule()
        {
            Events = new ObservableCollection<InstrumentOccupationEvent>();
        }
    }
}
