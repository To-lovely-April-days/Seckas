using BioFoundry.ApplicationManager;
using HandyControl.Tools.Command;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.RunModule.Models
{
    public class RunToolMenuModel : BindableBase
    {
        public string RunToolName { get; set; }
        public string RunDisplayText { get; set; }
        public string RunToolIco { get; set; }
        public string TargetView { get; set; }

        //private readonly string _regionName;

        private ICommand _RunToolCommand;

        private readonly IRegionManager _regionManager;
        public RunToolMenuModel(IRegionManager regionManager)
        {
            _regionManager=regionManager;
        }

        public ICommand RunToolCommand
        { 
            get {
                if (_RunToolCommand == null)
                {
                    _RunToolCommand = new XRelayCommand<RunToolMenuModel>(DoCommand);
                }
                return _RunToolCommand; 
            }
        }

        private void DoCommand(RunToolMenuModel model)
        {
            _regionManager.RequestNavigate("MainViewRegion", model.TargetView);
        }
        
    }
}
