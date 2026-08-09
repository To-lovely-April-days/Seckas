using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class OnMainViewTabChanged : Message
    {
        public string TabHeader { get; set; }

        public OnMainViewTabChanged(object sender, string tabHeader)
            : base(sender)
        {
            TabHeader = tabHeader;
        }
    }
}
