using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class AppRunTabSelectionMessage : Message
    {
        public bool IsSelected { get; set; }

        public AppRunTabSelectionMessage(object sender, bool isSelected)
            : base(sender)
        {
            IsSelected = isSelected;
        }
    }
}
