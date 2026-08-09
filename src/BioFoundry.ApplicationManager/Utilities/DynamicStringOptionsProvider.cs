using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class DynamicStringOptionsProvider
    {
        public Dictionary<string, Func<IEnumerable<string>>> OptionsLookup = new Dictionary<string, Func<IEnumerable<string>>>();

        public void RegisterOptions(string key, Func<IEnumerable<string>> provider)
        {
            if (key.StartsWith("[") && key.EndsWith("]"))
            {
                key = key.Substring(1, key.Length - 2);
            }
            if (OptionsLookup.ContainsKey(key))
            {
                OptionsLookup[key] = provider;
            }
            else
            {
                OptionsLookup.Add(key, provider);
            }
        }

        public IEnumerable<string> GetOptions(string key)
        {
            if (key.StartsWith("[") && key.EndsWith("]"))
            {
                key = key.Substring(1, key.Length - 2);
            }
            if (OptionsLookup.ContainsKey(key))
            {
                return OptionsLookup[key]();
            }
            return new string[0];
        }
    }
}
