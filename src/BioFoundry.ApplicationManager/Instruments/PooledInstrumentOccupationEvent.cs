using BioFoundry.ApplicationManager.Processes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Instruments
{
    public class PooledInstrumentOccupationEvent : InstrumentOccupationEvent
    {
        [XmlIgnore]
        [JsonIgnore]
        public PoolProcess Pool { get; set; }
    }
}
