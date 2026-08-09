using BioFoundry.Controls.Ctrs;
using BioFoundry.SystemModule.ViewModels;
using BioFoundry.SystemModule.ViewModels.UserManger;
using BioFoundry.SystemModule.Views;
using BioFoundry.SystemModule.Views.UserManger;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.SystemModule
{
    public class SysModule : IModule
    {
        public void OnInitialized(IContainerProvider containerProvider)
        {
            // 把默认显示

            // RegionManager
            var regionManager = containerProvider.Resolve<IRegionManager>();
            //regionManager.RegisterViewWithRegion("MainHeaderRegion", "MainHeaderView");

            regionManager.RegisterViewWithRegion("HeaderTitleBarRegion", "HeaderTitleBarView");
            regionManager.RegisterViewWithRegion("HeaderToolBarRegion", "HeaderToolBarView");
            regionManager.RegisterViewWithRegion("LeftMenuTreeRegion", "LeftMenuView");

          
 
        }

        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            // 注册一个Dialog父窗口
            containerRegistry.RegisterDialogWindow<DialogWindowBase>("DialogWindowBase");


            //containerRegistry.Register<MainHeaderView>();
            containerRegistry.Register<HeaderTitleBarView>();
            containerRegistry.Register<HeaderToolBarView>();
            containerRegistry.Register<LeftMenuView>();

            //containerRegistry.RegisterForNavigation<FileUploadView>("fuv");
            //containerRegistry.RegisterForNavigation<UserManagementView>();
            //containerRegistry.RegisterForNavigation<MenuManagementView>();
            //containerRegistry.RegisterForNavigation<RoleManagementView>();

            //containerRegistry.RegisterDialog<AddFileDialog>();
            //containerRegistry.RegisterDialog<AddUserDialog>();
            //containerRegistry.RegisterDialog<AddMenuDialog>();
            //containerRegistry.RegisterDialog<AddRoleDialog>();
            //containerRegistry.RegisterDialog<SelectUserDialog>();
            //containerRegistry.RegisterDialog<ModifyRolesDialog>(); 
             
       
        }
    }
}
