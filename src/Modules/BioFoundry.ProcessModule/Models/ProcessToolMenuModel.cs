using BioFoundry.ApplicationManager;
using Prism.Mvvm;
using System.Windows.Input;

namespace BioFoundry.ProcessModule.Models
{

    public class ProcessToolMenuModel : BindableBase
    {
        public string ProcessToolName { get; set; }
        public string ProcessDisplayText { get; set; }

        public string ProcessToolIco { get; set; }

        //IRegionManager _regionManager = null;

        //public ProcessToolMenuModel(IRegionManager regionManager)
        //{
        //    _regionManager = regionManager;
        //}

        private ICommand _ProcessToolCommand;

        public ICommand ProcessToolCommand
        {
            get
            {
                if (_ProcessToolCommand == null)
                    _ProcessToolCommand = new XRelayCommand<string>(DoCommand);
                return _ProcessToolCommand;
            }
        }
        private void DoCommand(string toolName)
        {
            // _regionManager.RequestNavigate("MainViewRegion", model.TargetView);
        }
    }

}
