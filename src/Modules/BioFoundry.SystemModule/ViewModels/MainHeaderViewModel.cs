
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
using BioFoundry.ApplicationManager;

namespace BioFoundry.SystemModule.ViewModels
{
    public class MainHeaderViewModel : BindableBase
    {
        private string _currentUserName;
        public string CurrentUserName
        {
            get { return _currentUserName; }
            set { SetProperty(ref _currentUserName, value); }
        }


        public List<MenuItemModel> RunBarMenus { get; set; } = new List<MenuItemModel>();
        public List<MenuItemModel> ModuleMenus { get; set; } = new List<MenuItemModel>();
        public ICommand WindowStatusCommand { get; set; }
        public ICommand RunTypeCommand { get; set; }
        public XRelayCommand OpenFolderManagerCommand { get; set; }

        private readonly IEventAggregator _ea;
        private readonly IRegionManager _regionManager = null;
        private readonly IDialogService _dialogService;

        public MainHeaderViewModel(IEventAggregator ea, IRegionManager regionManager, IDialogService dialogService)
        {
            _regionManager = regionManager;
            _dialogService = dialogService;
            _ea = ea;
            InitRunBarMenus();
            WindowStatusCommand = new XRelayCommand<string>((action) =>
            {
                _ea.GetEvent<WindowStatusEvent>().Publish(action);
            });

            RunTypeCommand = new XRelayCommand<object>(t =>
            {

            });
            OpenFolderManagerCommand = new XRelayCommand(() =>
            {

                _dialogService.ShowDialog("FolderManagerView");


            });
        }

        private void InitRunBarMenus()
        {
            RunBarMenus = new List<MenuItemModel>()
            {
                new MenuItemModel(_regionManager){MenuIcon="\ue63c",  TargetView="",FrontColor="LimeGreen"},
                new MenuItemModel(_regionManager){MenuIcon="\ue663",  TargetView="",FrontColor="Orange"},
                new MenuItemModel(_regionManager){MenuIcon="\ue66a",  TargetView="",FrontColor="Red"}
            };

            ModuleMenus = new List<MenuItemModel>()
            {
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("WorkArea"), TargetView="LayoutView"},
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Process"), TargetView="ProcessView"},
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Run"), TargetView="RunView"},
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Schedule"), TargetView=""},
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Advanced"), TargetView=""},
            };
        }

    }
}
