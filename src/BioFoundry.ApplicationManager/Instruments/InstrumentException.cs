using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Instruments
{
    public class InstrumentException : ApplicationException
    {
        public Instrument Instrument { get; private set; }

        public InstrumentException(Instrument instrument, string message, Exception innerException)
            : base(message, innerException)
        {
            Instrument = instrument;
        }

        public InstrumentException(Instrument instrument, string message)
            : this(instrument, message, null)
        {
        }

        public InstrumentException(string message)
            : this(null, message, null)
        {
        }
    }
}
