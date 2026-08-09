using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class NotificationMessage : Message
    {
        private string TextPrivate;

        public string Text
        {
            get
            {
                return TextPrivate;
            }
            set
            {
                if (TextPrivate != value)
                {
                    TextPrivate = value;
                }
            }
        }

        public NotificationMessage(object sender, string text)
            : base(sender)
        {
            Text = text;
        }
    }
}
