using BioFoundry.ApplicationManager.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class DocumentBookmarkChangedMessage : Message
    {
        public IDocument Document { get; private set; }

        public DocumentBookmarkChangedMessage(object sender, IDocument docuement)
            : base(sender)
        {
            Document = docuement;
        }
    }
}
