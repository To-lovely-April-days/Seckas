using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public interface ITimingMessage
    {
        DateTime Time { get; set; }

        string InstrumentProcess { get; set; }

        string PlateProcess { get; set; }

        string WorkcellProcess { get; set; }

        string InstrumentInstanceName { get; set; }
    }
}
