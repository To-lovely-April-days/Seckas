using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.LayoutModule.Models
{
    public class InstrumentGroup : BindableBase
    {
        private string _CategoryName;
        public string CategoryName
        {
            get { return _CategoryName; }
            set { SetProperty(ref _CategoryName, value); }
        }

    
        public List<InstrumentModel> InstrumentModels { get; set; }=new List<InstrumentModel>();

    }

    public class InstrumentModel : BindableBase
    {
        
        public string Name { get; set; }
        
        public string Manufacturer { get; set; }
         
        public string PaletteImage { get; set; }


    }

}
