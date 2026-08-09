using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class CancelPlateMessage : Message
    {
        public string Barcode { get; set; }

        public CancelPlateMessage(object sender, string barcode)
            : base(sender)
        {
            Barcode = barcode;
        }
    }
}
