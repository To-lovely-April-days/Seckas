using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class InsturmentAddOrRemoveMessage : Message
    {
        public InsturmentAddOrRemoveMessage(object sender)
            : base(sender)
        {
        }
    }
}
