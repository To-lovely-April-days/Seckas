using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Instruments
{
    public class InstrumentConfiguration
    {
        public string Name { get; set; }

        public double HeightInMilliMeters { get; set; }

        public double WidthInMilliMeters { get; set; }

        public string ImageUrl { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
