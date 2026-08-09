using Prism.Mvvm;
using System.Collections.Generic;

namespace BioFoundry.ProcessModule.Models
{
    /// <summary>
    /// 确定的仪器
    /// 在工作区被选择完成的仪器
    /// </summary>
    public class EstablishedInstrumentModel : BindableBase
    {

        public string Name { get; set; }

        public string Manufacturer { get; set; }

        public string PaletteImage { get; set; }
    }
    public class EstablishedInstrumentGroup : BindableBase
    {
        private string _CategoryName;
        public string CategoryName
        {
            get { return _CategoryName; }
            set { SetProperty(ref _CategoryName, value); }
        }


        public List<EstablishedInstrumentModel> EstablishedInstrumentModels { get; set; } = new List<EstablishedInstrumentModel>();

    }

}
