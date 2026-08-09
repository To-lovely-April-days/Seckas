using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Variables
{
    public class PropertiesButton
    {
        public string Name { get; set; }

        public string ToolTip { get; set; }

        public XRelayCommand<object> Command { get; set; }
    }
}
