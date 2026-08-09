//using BioFoundry.Base.Globals;
using BioFoundry.Controls.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.SystemModule.Models;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using HandyControl.Controls;
using Prism.Services.Dialogs;
using BioFoundry.Controls.Common.MessageSentEvent;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager;

namespace BioFoundry.SystemModule.ViewModels
{
    public class HeaderTitleBarViewModel : BindableBase
    {
        private string _currentUserName;
        public string CurrentUserName
        {
            get { return _currentUserName; }
            set { SetProperty(ref _currentUserName, value); }
        }

        private string _currentProgramName;
        public string CurrentProgramName
        {
            get { return _currentProgramName; }
            set { SetProperty(ref _currentProgramName, value); }
        }

        public ICommand WindowStatusCommand { get; set; }
    
        private readonly IRegionManager _regionManager = null;
        private readonly IDialogService _dialogService;

        public HeaderTitleBarViewModel(IEventAggregator ea, IRegionManager regionManager, IDialogService dialogService)
        {
            _regionManager = regionManager;
            _dialogService = dialogService; 
            WindowStatusCommand = new XRelayCommand<string>((action) =>
            {
                ea.GetEvent<WindowStatusEvent>().Publish(action);
            });

            ea.GetEvent<NavTargetViewEvent>().Subscribe(S =>
            {
                CurrentProgramName = BootStrapper.GetInstance<ProgramManager>()?.CurrentProgram?.DisplayName !;
            });

        }



    }
}
