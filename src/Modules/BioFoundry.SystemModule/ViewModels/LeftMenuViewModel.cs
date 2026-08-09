
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.ViewModels;
using BioFoundry.ApplicationManager.Views;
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
using System.Windows;
using System.Windows.Input;

namespace BioFoundry.SystemModule.ViewModels
{
    public class LeftMenuViewModel : BindableBase
    {

        public LogEventViewModel LogEventViewModel { get; } = BootStrapper.GetInstance<LogEventViewModel>();

        private RunLogWindow RunLogWindow;
        private ProgramManager _ProgramManager;
        public ProgramManager ProgramManager
        {
            get
            {
                if (_ProgramManager == null)
                {
                    _ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                return _ProgramManager;
            }
        }

        public List<MenuItemModel> LeftMenus { get; set; }
         
         
        private IRegionManager _regionManager = null;
        public LeftMenuViewModel(IRegionManager regionManager)
        {
            _regionManager = regionManager;  
            InitLeftMenus();
        }

        private void InitLeftMenus()
        {
            XRelayCommand<MenuItemModel> robotCommand = new XRelayCommand<MenuItemModel>((o) =>
            {
                //todo: 后续需加入权限控制
                //if (!ProgramManager.User.HasPermission(new TeachRobotPermission()))
                //{
                //    MessageBox.Show("Current user does not have permission to teach the robot.");
                //}
                //else
                {
                    IRobotInstrument robotInstrument = ProgramManager.CurrentProgram.Instruments.FirstOrDefault((Instrument i) => i is IRobotInstrument) as IRobotInstrument;
                    if (robotInstrument != null)
                    {
                        robotInstrument.LoadTeachPendant.Execute();
                    }
                    else
                    {
                        MessageBox.Show("No robot found.  Please add a robot to the Workcell.");
                    }
                    ProgramManager.BringBioFoundryToFront();
                }
            } , (o) => ProgramManager != null && ProgramManager.CurrentProgram != null && (!ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused));

            XRelayCommand<MenuItemModel> EditLabwareCommand = new XRelayCommand<MenuItemModel>((o) =>
            {
                BootStrapper.GetInstance<LabwareManager>().EditLabware();
            }, (o) => ProgramManager != null && ProgramManager.CurrentProgram != null && (!ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused));

            XRelayCommand ShowRunLogCommand = new XRelayCommand(() =>
            {
                bool flag = false;
                foreach (object window2 in Application.Current.Windows)
                {
                    if (window2 == RunLogWindow)
                    {
                        flag = true;
                        break;
                    }
                }
                if (flag)
                {
                    RunLogWindow.Activate();
                }
                else
                {
                    RunLogWindow = new RunLogWindow();
                  //  RunLogWindow.Owner = Application.Current.MainWindow;
                    RunLogWindow.DataContext = LogEventViewModel;
                    RunLogWindow.Show();
                }
            });

          

            LeftMenus = new List<MenuItemModel>()
            {
                //new MenuItemModel(_regionManager){MenuIcon="\ue633", Name=LangProvider.Variable,TargetView=""},
                new MenuItemModel(_regionManager){MenuIcon="\ue659", Name=LanguageManager.Instance.GetLangValue("RunLog"), OpenViewCommand=ShowRunLogCommand},
                //new MenuItemModel(_regionManager){MenuIcon="\ue653", Name=LangProvider.DataDash},
               // new MenuItemModel(_regionManager){MenuIcon="\ue64a", Name=LangProvider.DataRecordTable,TargetView=""},
               // new MenuItemModel(_regionManager){MenuIcon="\ue63a", Name=LangProvider.Clipboard,TargetView=""},
                new MenuItemModel(_regionManager){MenuIcon="\ue64e", Name=LanguageManager.Instance.GetLangValue("LabwareEdit"),OpenViewCommand=EditLabwareCommand},
              //  new MenuItemModel(_regionManager){MenuIcon="\ue649", Name=LangProvider.ErrorLibrary,TargetView=""},
             //   new MenuItemModel(_regionManager){MenuIcon="\ue64d", Name=LangProvider.OperationalReport,TargetView=""},
                new MenuItemModel(_regionManager){MenuIcon="\ue640", Name=LanguageManager.Instance.GetLangValue("Robot"),OpenViewCommand=robotCommand},
              //  new MenuItemModel(_regionManager){MenuIcon="\ue64b", Name=LangProvider.Simulation,TargetView=""},
               // new MenuItemModel(_regionManager){MenuIcon="\ue646", Name=LangProvider.Camera,TargetView=""},
            };
        }

    }

} 
