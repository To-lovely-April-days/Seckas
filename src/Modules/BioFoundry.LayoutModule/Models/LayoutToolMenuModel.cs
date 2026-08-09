using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BioFoundry.ApplicationManager;
using System.Windows.Input;

namespace BioFoundry.LayoutModule.Models
{
    
    public class LayoutToolMenuModel : BindableBase
    {
        public string LayoutToolName { get; set; }
        public string LayoutDisplayText { get; set; }

        public string LayoutToolIco { get; set; }

        //IRegionManager _regionManager = null;
         
        //public LayoutToolMenuModel(IRegionManager regionManager)
        //{
        //    _regionManager = regionManager;
        //}

        private ICommand _LayoutToolCommand;

        public ICommand LayoutToolCommand
        {
            get
            {
                if (_LayoutToolCommand == null)
                    _LayoutToolCommand = new XRelayCommand<object>(DoCommand);
                return _LayoutToolCommand;
            }
            set
            {
                _LayoutToolCommand = value;
            }
        }
        private void DoCommand(object toolName)
        {
           // _regionManager.RequestNavigate("MainViewRegion", model.TargetView);
        }
    }

}
