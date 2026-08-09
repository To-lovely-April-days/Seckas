using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class AdvancedPropertiesChangedMessage : Message
    {
        public string ImageUrl { get; private set; }

        public string Name { get; private set; }

        public AdvancedPropertiesChangedMessage(object sender, string name, string imageUrl)
            : base(sender)
        {
            Name = name;
            ImageUrl = imageUrl;
        }
    }
}
