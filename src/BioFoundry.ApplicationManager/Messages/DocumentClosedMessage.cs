using BioFoundry.ApplicationManager.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class DocumentClosedMessage : Message
    {
        public IDocument Document;

        public DocumentClosedMessage(object sender, IDocument document)
            : base(sender)
        {
            Document = document;
        }
    }
}
