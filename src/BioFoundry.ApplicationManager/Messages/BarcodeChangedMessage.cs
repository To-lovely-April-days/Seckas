using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class BarcodeChangedMessage : Message
    {
        public string OldBarcode { get; private set; }

        public string NewBarcode { get; private set; }

        public string ChangedBy { get; private set; }

        public BarcodeChangedMessage(object sender, string oldBarcode, string newBarcode, string changedBy)
            : base(sender)
        {
            OldBarcode = oldBarcode;
            NewBarcode = newBarcode;
            ChangedBy = changedBy;
        }
    }
}
