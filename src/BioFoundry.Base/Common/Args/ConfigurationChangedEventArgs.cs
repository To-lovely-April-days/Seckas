using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public class ConfigurationChangedEventArgs : EventArgs
    {
        public string Key { get; private set; }

        public ConfigurationChangedEventArgs(string key)
        {
            Key = key;
        }
    }
}
