using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Commands
{
    public class ExternalInstrumentCommand : InstrumentCommand
    {
        public Type InstrumentType { get; set; }
    }
}
