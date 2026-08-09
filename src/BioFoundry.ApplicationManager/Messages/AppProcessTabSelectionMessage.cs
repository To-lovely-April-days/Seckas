using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class AppProcessTabSelectionMessage : Message
    {
        public bool IsSelected { get; set; }

        public AppProcessTabSelectionMessage(object sender, bool isSelected)
            : base(sender)
        {
            IsSelected = isSelected;
        }
    }
}
