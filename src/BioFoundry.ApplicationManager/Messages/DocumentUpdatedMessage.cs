using BioFoundry.ApplicationManager.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class DocumentUpdatedMessage : Message
    {
        public IDocument Document { get; set; }

        public DocumentUpdatedMessage(object sender, IDocument document)
            : base(sender)
        {
            Document = document;
        }
    }
}
