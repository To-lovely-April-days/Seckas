using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class SelectedItemChangedMessage : Message
    {
        public object Item { get; private set; }

        public bool IsMultiSelect { get; private set; }

        public SelectedItemChangedMessage(object sender, object item, bool isMultiSelect) : base(sender)
        {
            this.Item = item;
            this.IsMultiSelect = isMultiSelect;
        }
    }
}
