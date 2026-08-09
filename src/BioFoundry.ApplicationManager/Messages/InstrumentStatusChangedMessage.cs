using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class InstrumentStatusChangedMessage : Message
    {
        public Instrument Instrument { get; private set; }

        public InstrumentStatusChangedMessage(object sender, Instrument instrument)
            : base(sender)
        {
            Instrument = instrument;
        }
    }
}
