using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Drivers
{
    public class DriverModel
    {
        public string Dll { get; set; }

        public string DllName => Path.GetFileName(Dll);

        public IList<string> Errors { get; set; }

        public bool IsDriver => DllName.ToLower().Contains(".driver.");

        public bool IsInstrument { get; set; }

        public string Manufacturer { get; set; }

        public string Name { get; set; }

        public string Version { get; set; }

        public DriverModel(string name, string dll)
        {
            Name = name;
            Dll = dll;
        }
    }
}
