using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    internal class ProgramDateTimeFormatSettingChangedMessage : Message
    {
        public string CurrentDateTimeFormat { get; private set; }

        public string NewDateTimeFormat { get; private set; }

        public ProgramDateTimeFormatSettingChangedMessage(object sender, string currentDateTimeFormat, string newDateTimeFormat)
            : base(sender)
        {
            CurrentDateTimeFormat = currentDateTimeFormat;
            NewDateTimeFormat = newDateTimeFormat;
        }
    }
}
