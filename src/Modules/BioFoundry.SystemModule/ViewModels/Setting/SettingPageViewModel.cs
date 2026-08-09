using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.CommonModels;
using BioFoundry.Controls.Languages;
using BioFoundry.SystemModule.Views;
using Prism.Ioc;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.SystemModule.ViewModels.Setting
{
    public class SettingPageViewModel : BindableBase,IDialogAware
    {
        private IRegionNavigationService? NavigationService { get; set; }
        //private IDialogService DialogService { get; init; }

        private const string SettingLeftMenuViewRegion = "SettingLeftMenuViewRegion";
        private const string SettingMainViewRegion = "SettingMainViewRegion";
        public List<MenuItemModel> LeftMenus { get; set; } = new List<MenuItemModel>();

        public string Title { get; set; }

        public IRegionManager _regionManager;

        public event Action<IDialogResult> RequestClose;

        public XRelayCommand CloseWindowCommand { get; private set; }

        

        public SettingPageViewModel(IRegionManager regionManager)
        {
            _regionManager=regionManager;

           

            CloseWindowCommand = new XRelayCommand(() =>
            {
                // 关闭当前窗口--取消
                _regionManager.Regions.Remove("SettingLeftMenuViewRegion");
                _regionManager.Regions.Remove("SettingMainViewRegion");
                DialogResult result = new DialogResult(ButtonResult.Cancel);
                RequestClose?.Invoke(result);
            });
        }

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            if (RequestClose is not null)
                RequestClose(new DialogResult());
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
            if (parameters.TryGetValue<IRegionManager>("rm", out IRegionManager rm))
                _regionManager = rm;

            InitLeftMenus();

            _regionManager.RegisterViewWithRegion("SettingLeftMenuViewRegion", "SettingLeftView");

            //if (parameters.TryGetValue<string>("ViewName", out string v))
            //    _regionManager.RequestNavigate("SettingMainViewRegion", v);
            //else
            _regionManager.RegisterViewWithRegion("SettingMainViewRegion", "GeneralSettingView");
        }

        private void InitLeftMenus()
        {
            LeftMenus = new List<MenuItemModel>()
            {
                  new MenuItemModel(_regionManager,SettingMainViewRegion,"GeneralSettingView"){MenuIcon="", MenuName="常规设置"},
                  new MenuItemModel(_regionManager,SettingMainViewRegion,"ProgramSettingView"){MenuIcon="", MenuName="程序设置"}
                  //new MenuItemModel(_regionManager,SettingMainViewRegion,"OtherSettingsView"){MenuIcon="", MenuName="其他设置"}
            };

            ////默认打开---打开页面
            //var open = LeftMenus.FirstOrDefault(x => x.MenuName == "常规设置");
            //open?.OpenNaviGateViewCommand.Execute(open);
        }
    }
}
