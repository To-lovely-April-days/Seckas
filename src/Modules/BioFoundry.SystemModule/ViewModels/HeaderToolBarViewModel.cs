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
using System.Windows.Documents;
using BioFoundry.ApplicationManager.Security;
using Unity;
using BioFoundry.SystemModule.Views;
using BioFoundry.SystemModule.Views.Setting;
using Prism.Ioc;
using System.Windows.Controls;

namespace BioFoundry.SystemModule.ViewModels
{
    public class HeaderToolBarViewModel : BindableBase
    {
        private ProgramManager ProgramManager = BootStrapper.GetInstance<ProgramManager>();

        private string _currentUserName;
        public string CurrentUserName
        {
            get { return _currentUserName; }
            set { SetProperty(ref _currentUserName, value); }
        }

        private bool _isSimulationModel;
        public bool IsSimulationModel
        {
            get { return _isSimulationModel; }
            set { SetProperty(ref _isSimulationModel, value); }
        }


        public List<MenuItemModel> RunBarMenus { get; set; } = new List<MenuItemModel>();
        public List<MenuItemModel> ModuleMenus { get; set; } = new List<MenuItemModel>();
        public XRelayCommand GoFileCommand { get; private set; }
        public ICommand RunTypeCommand { get; set; }
        public XRelayCommand CreateFileCommand { get; set; }
        public XRelayCommand SaveFileCommand { get; set; }
        public XRelayCommand SaveAsFileCommand { get; set; }

        public XRelayCommand RunCommand { get; set; }
        public XRelayCommand PauseCommand { get; set; }
        public XRelayCommand StopCommand { get; set; }

        public XRelayCommand AdminCommand { get; set; }
         

        public XRelayCommand SettingCommand { get; set; }

        private Object runVM;

        /// <summary>
        /// 用户名
        /// </summary>
        private string _realName;

        public string RealName { get => _realName;  set { SetProperty(ref _realName, value); } }


        private readonly IEventAggregator _ea;
        private readonly IRegionManager _regionManager = null;
        private readonly IDialogService _dialogService;
        private readonly MyDialogService _mydialogService;
        private readonly IUnityContainer _unityContainer; 

        public HeaderToolBarViewModel(IEventAggregator ea, IRegionManager regionManager, IDialogService dialogService, IUnityContainer unityContainer, MyDialogService mydialogService)
        {
            //用户名
            RealName = ProgramManager.User.RealName; 
            _regionManager = regionManager;
            _dialogService = dialogService;
            _unityContainer = unityContainer; 
            _ea = ea;
            _mydialogService = mydialogService;
            InitRunBarMenus();

            GoFileCommand = new XRelayCommand(GoFileAction);

            RunTypeCommand = new XRelayCommand<object>(t =>
            {

            });
            CreateFileCommand = new XRelayCommand(() =>
            {
                DialogParameters dialogParameters = new DialogParameters();
                _dialogService.ShowDialog("FolderDialogView", dialogParameters, DoDialogResult, "DialogWindowBase");

            });
            //保存功能
            SaveFileCommand = new XRelayCommand(() =>
            {
                //需先导航至台面模块，因为保存台面布局图片时在Canvas里查找仪器页面需要在台面模块
                if (ProgramManager != null && ProgramManager.IsSaveAllowed)
                {
                    var layout = ModuleMenus.FirstOrDefault(t => t.TargetView == "LayoutView");
                    layout?.OpenViewCommand.Execute(layout);
                    layout.NavState = true;

                    _ea.GetEvent<FileSaveEvent>().Publish(true);

                    // ProgramManager.SaveProgram();
                }

            }, () => ProgramManager != null && ProgramManager.IsSaveAllowed&& ProgramManager.User.HasPermission("SaveFile"));

            SaveAsFileCommand = new XRelayCommand(() =>
            {
                DialogParameters dialogParameters = new DialogParameters();
                _dialogService.ShowDialog("FolderDialogView", dialogParameters, DoDialogResult, "DialogWindowBase");

            });

            RunCommand = new XRelayCommand(() =>
            {
                _ea.GetEvent<RunEvent>().Publish("Run");

            }, () => ProgramManager.CurrentProgram != null && (!ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && ProgramManager.CurrentProgram.Assays.Count > 0);

            PauseCommand = new XRelayCommand(() =>
            {
                _ea.GetEvent<RunEvent>().Publish("Pause");

            }, () => ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsRunning && !ProgramManager.CurrentProgram.IsPaused && ProgramManager.CurrentProgram.Assays.Count > 0);

            StopCommand = new XRelayCommand(() =>
            {
                _ea.GetEvent<RunEvent>().Publish("Stop");

            }, () => ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused) && ProgramManager.CurrentProgram.Assays.Count > 0);

            AdminCommand = new XRelayCommand(() =>
            {
               
                DialogParameters dialogParameters = new DialogParameters();
                _mydialogService.Show("UserMangerDialog", dialogParameters, DoDialogResult, "DialogWindowBase");
            });
             

            _ea.GetEvent<NavTargetViewEvent>().Subscribe((s) =>
            {
                var index = ModuleMenus.Select(m => m.TargetView).ToList().IndexOf(s);
                if (index >= 0)
                {
                    var item = ModuleMenus[index];
                    item.NavState = true;
                    item.OpenViewCommand.Execute(item);
                }
            });
            _ea.GetEvent<RunModelSwitchEvent>().Subscribe((isSim) =>
            {
                IsSimulationModel = isSim;
            });

            SettingCommand = new XRelayCommand(() =>
            {
                DialogParameters dialogParameters = new DialogParameters();
                //var provider = ContainerLocator.Container.Resolve<IContainerProvider>();
                //var regionManager = ContainerLocator.Container.Resolve<IRegionManager>();
                //var win = provider.Resolve<object>("SettingPageView");
                //if (win is UserControl view)
                //{
                //    RegionManager.SetRegionManager(view, regionManager);
                //    RegionManager.UpdateRegions();

                //    //view.ShowDialog();
                //}
                //DialogService.Show("GeneralSettingView", new DialogParameters { { "ViewName", "GeneralSettingView" } }, _ => { }, "DialogWindowBase"));
                _mydialogService.Show("SettingPageView", new DialogParameters(), DoDialogResult, "DialogWindowBase");
            });

        }

        private void GoFileAction()
        {
            //发布消息 --选中了File
            _ea.GetEvent<ToggleMainFileEvent>().Publish(false);
        }

        private void DoDialogResult(IDialogResult dialogResult)
        {
            // 委托   被动执行     被子窗口执行
            // dialogResult  第一方面可以拿到任意参数   第二方面   可判断关闭状态
        }

        private void InitRunBarMenus()
        {
            RunBarMenus = new List<MenuItemModel>()
            {
                new MenuItemModel(_regionManager){MenuIcon="\ue63c",  TargetView="",FrontColor="LimeGreen",
                    OpenViewCommand=new XRelayCommand<object>(
                        (o)=>{ 
                            //选中
                              _ea.GetEvent<RunEvent>().Publish(o);
                        },o=>false) },
                new MenuItemModel(_regionManager){MenuIcon="\ue663",  TargetView="",FrontColor="Orange"},
                new MenuItemModel(_regionManager){MenuIcon="\ue66a",  TargetView="",FrontColor="Red"},
            };

            ModuleMenus = new List<MenuItemModel>()
            {
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("WorkArea"), TargetView="LayoutView",NavState=true},
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Process"), TargetView="ProcessView"},
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Run"), TargetView="RunView"},
                new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Schedule"), TargetView="PrescheduleView"},
             //  new MenuItemModel(_regionManager){Name=LanguageManager.Instance.GetLangValue("Advanced"), TargetView="AdvanceView"},
            };

            foreach (var curModule in ModuleMenus)
            {
                var mod = _unityContainer.Registrations.Select(t => t.RegisteredType).Where(s => s.Name == curModule.Name).FirstOrDefault();
                if (mod != null) continue;
                curModule.OpenViewCommand.Execute(curModule);
            }



        }

    }
}
