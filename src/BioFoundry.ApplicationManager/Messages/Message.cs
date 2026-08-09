using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class Message : IMessage
    {
        public object Sender { get; set; }

        private Message()
        {
        }

        public Message(object sender)
        {
            Sender = sender;
        }
    }
}
