using BioFoundry.Controls.Ctrs;
using BioFoundry.SystemModule.Models;
using BioFoundry.SystemModule.ViewModels.Setting;
using BioFoundry.SystemModule.Views.Setting.GeneralSettings;
using BioFoundry.SystemModule.Views.Setting.ProgramSettings;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.SystemModule.Views.Setting
{
    public class SettingModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            //var regionManager = containerProvider.Resolve<IRegionManager>();
            //regionManager.RegisterViewWithRegion("SettingLeftMenuViewRegion", "SettingLeftView");
            //regionManager.RegisterViewWithRegion("SettingMainViewRegion", "GeneralSettingView");
            //regionManager.RegisterViewWithRegion("SettingMainViewRegion", "ProgramSettingView");
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {


            //containerRegistry.RegisterDialogWindow<DialogWindowBase>("DialogWindowBase");

            containerRegistry.RegisterDialog<SettingPageView, SettingPageViewModel>();

            containerRegistry.Register<MyDialogService, MyDialogService>();

            //常规设置
            containerRegistry.RegisterForNavigation<GeneralSettingView>();
            //程序设置
            containerRegistry.RegisterForNavigation<ProgramSettingView>();

            containerRegistry.RegisterForNavigation<SettingLeftView>();
        }
    }
}
