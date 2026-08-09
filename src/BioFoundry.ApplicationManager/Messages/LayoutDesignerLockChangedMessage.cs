using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class LayoutDesignerLockChangedMessage : Message
    {
        public bool IsLocked { get; private set; }

        public LayoutDesignerLockChangedMessage(object sender, bool isLocked)
            : base(sender)
        {
            IsLocked = isLocked;
        }
    }
}
