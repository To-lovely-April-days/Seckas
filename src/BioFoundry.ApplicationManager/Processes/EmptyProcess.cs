using BioFoundry.Controls.Languages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class EmptyProcess : InstrumentProcess
    {
        [XmlIgnore]
        public override ObservableCollection<Process> SubProcesses
        {
            get
            {
                return base.SubProcesses;
            }
            set
            {
                base.SubProcesses = value;
            }
        }

        public EmptyProcess()
        {
            base.Name = LanguageManager.Instance.GetLangValue("Drag Process Here");
        }

        public override bool Finished()
        {
            return true;
        }
    }
}
