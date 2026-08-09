using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioHandlerControl.Modle
{
    public class DeviceInfo
    {
        public Mode Mode { get; set; }
        public Status Status { get; set; }
        public List<Event> Events { get; set; } = new List<Event>();
    }
}
