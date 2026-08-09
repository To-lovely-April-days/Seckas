using BioFoundry.SystemModule.Models;
using BioFoundry.SystemModule.ViewModels.Setting;
using BioFoundry.SystemModule.Views.Setting.GeneralSettings;
using BioFoundry.SystemModule.Views.Setting.ProgramSettings;
using BioFoundry.SystemModule.Views.Setting;
using Prism.Ioc;
using Prism.Modularity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prism.Regions;
using BioFoundry.SystemModule.ViewModels.UserManger;

namespace BioFoundry.SystemModule.Views.UserManger
{
    public class UserManagerModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
          
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {

            containerRegistry.RegisterDialog<UserMangerDialog, UserMangerDialogViewModel>();
           
            containerRegistry.RegisterForNavigation<UserMangerLeftMenuView>(); 

            //3个子集页面--所使用的vm 是同一个公共的VM
            containerRegistry.RegisterForNavigation<UserBasicSettingView>();
            containerRegistry.RegisterForNavigation<UserSafeSettingView>();
       
        }
    }
} 
