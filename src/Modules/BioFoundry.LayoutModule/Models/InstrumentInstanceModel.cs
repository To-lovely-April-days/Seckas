using Prism.Mvvm;
using System.Windows;

namespace BioFoundry.LayoutModule.Models
{
    public class InstrumentInstanceModel : BindableBase
    {   
        private int _Index;
        public int Index
        {
            get { return _Index; }
            set { SetProperty(ref _Index, value); }
        }


        private string _Name;
        public string Name
        {
            get { return _Name; }
            set { SetProperty(ref _Name, value); }
        } 

        private string _PicturePath;
        public string PicturePath
        {
            get { return _PicturePath; }
            set { SetProperty(ref _PicturePath, value); }
        }

        private bool _DisableStatus;
        public bool DisableStatus
        {
            get { return _DisableStatus; }
            set { SetProperty(ref _DisableStatus, value); }
        }


    }
}
