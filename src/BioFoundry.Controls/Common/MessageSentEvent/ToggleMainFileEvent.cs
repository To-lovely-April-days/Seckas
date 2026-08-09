using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Controls.Common.MessageSentEvent
{
    /// <summary>
    /// true 为选中了Main，false为选中了File
    /// </summary>
    public class ToggleMainFileEvent : PubSubEvent<bool>
    {  }

}
