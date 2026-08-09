using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class IgnoreErrorMessage : Message
    {
        public IgnoreErrorMessage(object sender)
            : base(sender)
        {
        }
    }
}
