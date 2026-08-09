using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class UnhandledExceptionOccurredMessage : Message
    {
        public Exception Exception { get; set; }

        public bool ExceptionReported { get; set; }

        public bool Handled { get; set; }

        public UnhandledExceptionOccurredMessage(object sender, Exception exception)
            : base(sender)
        {
            Exception = exception;
        }
    }
}
