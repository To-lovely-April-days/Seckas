using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class BeforeApplicationCloseMessage : Message
    {
        public bool Canceled { get; set; }

        public BeforeApplicationCloseMessage(object sender)
            : base(sender)
        {
        }
    }
}
