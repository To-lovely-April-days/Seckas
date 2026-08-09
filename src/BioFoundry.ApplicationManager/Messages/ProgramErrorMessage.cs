using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ProgramErrorMessage : Message
    {
        public string Error { get; private set; }

        public Command Command { get; private set; }

        public Instrument Instrument { get; private set; }

        public Exception Exception { get; private set; }

        public ProgramErrorMessage(object sender, string error, Exception exception, Command command)
            : base(sender)
        {
            Error = error;
            Command = command;
            Exception = exception;
            if (Command is InstrumentCommand)
            {
                Instrument = (Command as InstrumentCommand).Instrument;
            }
        }
    }
}
