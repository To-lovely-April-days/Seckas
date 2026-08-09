using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.LayoutModule.Models
{
    public class InstrumentGroup  
    { 
        public InstrumentCategory CategoryName { get; set; }

        public string CategoryNameStr { get; set; }

        public List<Instrument> InstrumentModels { get; set; }=new List<Instrument>();

    }
 

}
