using BioFoundry.ApplicationManager.Validates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class ValidationMessage : Message
    {
        public IEnumerable<ValidationError> Errors { get; private set; }

        public ValidationMessage(IEnumerable<ValidationError> errors, object sender)
            : base(sender)
        {
            Errors = errors;
        }
    }
}
