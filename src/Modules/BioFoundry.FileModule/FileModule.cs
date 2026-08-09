using BioFoundry.ApplicationManager;
using BioFoundry.Controls.Ctrs; 
using BioFoundry.FileModule.ViewModels;
using BioFoundry.FileModule.ViewModels.Dialog;
using BioFoundry.FileModule.Views;
using BioFoundry.FileModule.Views.Content;
using BioFoundry.FileModule.Views.Dialog;
using Prism.Events;
using Prism.Ioc;
using Prism.Modularity;
using Prism.Regions;
using Prism.Services.Dialogs;
using Prism.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unity;

namespace BioFoundry.FileModule
{
    public class FileModule : IModule
    {
        public IDialogService _dialogService { get; set; }
        public IRegionManager _regionManager { get; set; }

        public IEventAggregator _eventAggregator { get; set; }



        public void RegisterTypes(IContainerRegistry containerRegistry)
        {
            #region 通过IOC进行注入“保存”

            var container = containerRegistry.GetContainer();

            _dialogService = container.Resolve<IDialogService>();
            _regionManager = container.Resolve<IRegionManager>();
            _eventAggregator = container.Resolve<IEventAggregator>();

            #endregion

            #region 注册菜单-导航------文件系统的"菜单"都是导航做法

            //新建
            containerRegistry.RegisterForNavigation<FileNewCreateView>();
            //打开
            containerRegistry.RegisterForNavigation<FileOpenView>();
            //云文档
            containerRegistry.RegisterForNavigation<FileCloudDocView>();
            //历史
            containerRegistry.RegisterForNavigation<FileHistoryVersionView>();
            //保存
            containerRegistry.RegisterForNavigation<FileSaveView>();
            //另存为
            containerRegistry.RegisterForNavigation<FileSaveAsView>();
            //导入
            containerRegistry.RegisterForNavigation<FileImportView>();
            //导出
            containerRegistry.RegisterForNavigation<FileExportView>();
            //帮助
            containerRegistry.RegisterForNavigation<FileHelpView>();
            //关于
            containerRegistry.RegisterForNavigation<FileAboutView>();


            #endregion



            // 注册一个Dialog父窗口
            containerRegistry.RegisterDialogWindow<DialogWindowBase>("DialogWindowBase");


            //新建文档 对话框
            containerRegistry.RegisterDialog<FileNewDialog, FileNewDialogViewModel>();




        }




        public void OnInitialized(IContainerProvider containerProvider)
        {
            var regionManager = containerProvider.Resolve<IRegionManager>();
            regionManager.RegisterViewWithRegion("MainFileRegion", typeof(FolderManagerView));
            regionManager.RegisterViewWithRegion("FileLeftMenuViewRegion", typeof(FileLeftMenuView));

            //_dialogService = containerProvider.Resolve<IDialogService>();
            //_regionManager = containerProvider.Resolve<IRegionManager>();
            //_eventAggregator = containerProvider.Resolve<IEventAggregator>();

            //BootStrapper.AddInstance<FileSaveViewModel>(new FileSaveViewModel(a, b, c));

        }


     
        //

    }
}
