using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.CommonModels;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace BioFoundry.SystemModule.ViewModels.Setting
{
    public class SettingLeftViewModel : BindableBase
    {
        private const string SettingMainViewRegion = "SettingMainViewRegion";
        public List<MenuItemModel> LeftMenus { get; set; } = new List<MenuItemModel>();
        public IRegionManager _regionManager;

        public event Action<IDialogResult> RequestClose;

        private IRegionNavigationService? NavigationService { get; set; }

        //public XRelayCommand OpenNaviGateViewCommand { get; set; }

        private IDialogService DialogService { get; init; }

        public string Title { get; set; }

        public SettingLeftViewModel(IRegionManager regionManager)
        {
            //DialogService = _dialogService;
            _regionManager = regionManager;
            //InitLeftMenus();
            //OpenNaviGateViewCommand = new XRelayCommand(() => DialogService.Show("GeneralSettingView", new DialogParameters { { "ViewName", "GeneralSettingView" } }, _ => { }, "DialogWindowBase"));
            //DialogBCommand = new DelegateCommand(() => DialogService.Show("CustomDialogBView", new DialogParameters(), _ => { }, "CustomDialogBWindow"));
            //OpenNaviGateViewCommand = new XRelayCommand(() => DialogService.Show("ProgramSettingView", new DialogParameters(), _ => { }, "DialogWindowBase"));

            //OpenNaviGateViewCommand = new XRelayCommand(() =>
            //{
            //    NavigationService.RequestNavigate("GeneralSettingView");
            //});

        }

        private void InitLeftMenus()
        {
            LeftMenus = new List<MenuItemModel>()
                {
                      new MenuItemModel(_regionManager,SettingMainViewRegion,"GeneralSettingView"){MenuIcon="", MenuName="常规设置"},
                      new MenuItemModel(_regionManager,SettingMainViewRegion,"ProgramSettingView"){MenuIcon="", MenuName="程序设置"}
                      //new MenuItemModel(_regionManager,SettingMainViewRegion,"OtherSettingsView"){MenuIcon="", MenuName="其他设置"}
                };
        }

        //public bool CanCloseDialog()
        //{
        //    return true;
        //}

        //public void OnDialogClosed()
        //{
        //    if (RequestClose is not null)
        //        RequestClose(new DialogResult());
        //}

        //public void OnDialogOpened(IDialogParameters parameters)
        //{
        //    if (parameters.TryGetValue<IRegionManager>("rm", out IRegionManager rm))
        //        _regionManager = rm;


        //}
    }
}
