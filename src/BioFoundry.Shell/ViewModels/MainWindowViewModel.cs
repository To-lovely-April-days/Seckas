using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Commands;
using BioFoundry.ApplicationManager.Drivers;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Common;
using BioFoundry.Controls.Common.MessageSentEvent;
using Prism.Events;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace BioFoundry.Shell.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        #region 属性
        private IMessagingService MessagingService;
        private bool ClosingEventRaisedThroughExitCommand;
        private List<IDisposable> OnCloseDisposables = new List<IDisposable>(); 
        private  DriverCatalog _driverCatalog;

        private Visibility mainPanelVisiable = Visibility.Hidden; 
        public Visibility MainPanelVisiable
        {
            get { return mainPanelVisiable; }
            set
            {
                SetProperty(ref mainPanelVisiable, value);
            }
        }

        private Visibility filePanelVisiable = Visibility.Visible;
        private readonly IEventAggregator _eventAggregator;

        public Visibility FilePanelVisiable
        {
            get { return filePanelVisiable; }
            set
            {
                SetProperty(ref filePanelVisiable, value);
            }
        }


        private WindowState _WindowState = WindowState.Normal;
        public WindowState WindowState
        {
            get { return _WindowState; }
            set
            {
                SetProperty(ref _WindowState, value);
            }
        }
        #endregion

        
        public MainWindowViewModel(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;

            _eventAggregator.GetEvent<ToggleMainFileEvent>().Subscribe((s) =>
            { 
                if (s)
                {
                    //切换main
                    FilePanelVisiable = Visibility.Hidden;
                    MainPanelVisiable = Visibility.Visible; 
                }
                else 
                {
                    //切换file
                    MainPanelVisiable = Visibility.Hidden; 
                    FilePanelVisiable = Visibility.Visible;
                } 
            });
            _eventAggregator.GetEvent<WindowStatusEvent>().Subscribe((action) =>
            {
                switch (action)
                {
                    case "Close":
                        {
                            MainWindow_Closing(); //1
                            break;
                        }

                    case "Max":
                        if (this.WindowState == WindowState.Maximized)
                        {
                            this.WindowState = WindowState.Normal;
                        }
                        else
                        {
                            this.WindowState = WindowState.Maximized;
                        }
                        break;

                    case "Min":
                        this.WindowState = WindowState.Minimized;
                        break;
                }
            }, ThreadOption.UIThread);

            if (BootStrapper.HasBeenInitialized)
            {
                MessagingService = BootStrapper.GetInstance<IMessagingService>();
            }
           InitializeExitCommandAndCancelization();

            //todo:创建系统已经安装的驱动列表
           new DriverManager().CreateDriverListFile();

           MainInit();
        } 

        private void InitializeExitCommandAndCancelization()
        {
            CommandBinding commandBinding = new CommandBinding(ProgramCommands.Exit);
            commandBinding.Executed += delegate
            {
                BeforeApplicationCloseMessage beforeApplicationCloseMessage = new BeforeApplicationCloseMessage(this);
                ProgramLog.LogOperation("Program Close Requested.");
                MessagingService.SafePublish(beforeApplicationCloseMessage);  //5
                if (!beforeApplicationCloseMessage.Canceled)
                {
                    ProgramLog.LogOperation("Program Closing.");
                    MessagingService.SafePublish(new ApplicationClosingMessage(this));  //6
                }
            };
            Application.Current.MainWindow.CommandBindings.Add(commandBinding);


            //保存
            CommandBinding fileSaveCommandBinding = new CommandBinding(FileOperCommands.Save);
            fileSaveCommandBinding.Executed += delegate
            {
                BeforeApplicationCloseMessage beforeApplicationCloseMessage = new BeforeApplicationCloseMessage(this);
                ProgramLog.LogOperation("Program Close Requested.");
                MessagingService.SafePublish(beforeApplicationCloseMessage);  //5
                if (!beforeApplicationCloseMessage.Canceled)
                {
                    ProgramLog.LogOperation("Program Closing.");
                    MessagingService.SafePublish(new ApplicationClosingMessage(this));  //6
                }
            };
            Application.Current.MainWindow.CommandBindings.Add(fileSaveCommandBinding);
             
            IDisposable item = MessagingService.Subscribe(delegate (ApplicationClosingMessage m)
            {
                foreach (IDisposable onCloseDisposable in OnCloseDisposables)
                {
                    onCloseDisposable.Dispose();  //7
                }
                OnCloseDisposables.Clear();
                ClosingEventRaisedThroughExitCommand = true;
                Application.Current.MainWindow.Close(); //8
            });

            OnCloseDisposables = new List<IDisposable>
            {
                item
            };
        }

        private void MainWindow_Closing()
        {
            if (ClosingEventRaisedThroughExitCommand) //2
            {
                //System.Environment.Exit(0);
                return;
            } 
            Action method = delegate
            {
                if (ProgramCommands.Exit.CanExecute(null, null))
                {
                    ProgramCommands.Exit.Execute(null, null); //4
                }
            };
            Application.Current.Dispatcher.BeginInvoke(method);  //3
        }

        private void MainInit()
        {
            _driverCatalog = new DriverCatalog();
            _driverCatalog.LoadDrivers();

            //todo: 关联系统模块，需挪到系统模块
            //Settings = new XRelayCommand(delegate
            //{
            //    try
            //    {
            //        if (ProgramManager != null && ProgramManager.User != null && (ProgramManager.User.AccessLevel == AccessLevel.Editor || ProgramManager.User.AccessLevel == AccessLevel.Administrator))
            //        {
            //            ConfigurationManager localConfigurationManager = null;
            //            if (ProgramManager.CurrentProgram != null)
            //            {
            //                localConfigurationManager = ProgramManager.CurrentProgram.LocalConfigurationManager;
            //            }
            //            SettingsWindow settingsWindow = new SettingsWindow(ProgramManager.GlobalConfigurationManager, localConfigurationManager);
            //            settingsWindow.Owner = Application.Current.MainWindow;
            //            settingsWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            //            settingsWindow.ShowDialog();
            //        }
            //        else
            //        {
            //            MessageBox.Show("Please login with Editor or Administrator credentials to access settings.");
            //        }
            //    }
            //    catch (Exception ex3)
            //    {
            //        MessageBox.Show("Error displaying settings - please restart BioFoundry. Exception = " + ex3.Message, "Error - Restart BioFoundry");
            //    }
            //}); 

            //BasicOrFull = new XRelayCommand(delegate
            //{
            //    if (ProgramManager.CurrentProgram != null)
            //    {
            //        if (ShowBasic && !ProgramManager.User.HasPermission(new FullGUIPermission()))
            //        {
            //            MessageBox.Show("Current User does not have Full GUI permissions.");
            //        }
            //        else
            //        {
            //            ShowBasic = !ShowBasic;
            //            ChangeToOrFromBasic();
            //        }
            //    }
            //});
            
            //Close = new XRelayCommand(delegate
            //{
            //    if (ProgramManager.CurrentProgram != null)
            //    {
            //        if (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused)
            //        {
            //            MessageBox.Show("Please stop current run before closing.");
            //        }
            //        else if (MessageBox.Show("Close the program?", "Close", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            //        {
            //            ProgramManager.CloseProgram();
            //            CurrentTab = 0;
            //            ShowBasic = false;
            //            ChangeToOrFromBasic();
            //            RunViewModel.SimulationMode = false;
            //        }
            //    }
            //});
      
        
        }

        #region todo:暂时注释
        //private void ChangeToOrFromBasic()
        //{
        //    RunViewModel.ShowRunToolbarButtons = !ShowBasic;
        //    BootStrapCache.MessagingService.SafePublish(new ChangedBetweenBasicAndFullViewMessage(this, (!ShowBasic) ? BioHanlder.GreenButtonGo.Messages.BasicOrFull.Full : BioHanlder.GreenButtonGo.Messages.BasicOrFull.Basic));
        //}

        //private void VerifyPermissionsForFullGui()
        //{
        //    if (ProgramManager.User == null || !ProgramManager.User.HasPermission(new FullGUIPermission()))
        //    {
        //        ShowBasic = true;
        //        ChangeToOrFromBasic();
        //    }
        //}

        //public void OnImportsSatisfied()
        //{
        //    ShowHelp = HelpFileFound();
        //    MessagingService.Subscribe(delegate (ProgramLoadedMessage m)
        //    {
        //        Title = "BioFoundry - " + m.Program.DisplayName;
        //        ShowScheduleTab = ProgramManager.GlobalConfigurationManager.GetOrDefault("Show Schedule Tab", defaultValue: true);
        //        ShowProcessTab = ProgramManager.GlobalConfigurationManager.GetOrDefault("Show Process Tab", defaultValue: true);
        //        if (IsReadySetGo)
        //        {
        //            ShowScheduleTab = false;
        //        }
        //        OnPropertyChanged("ShowLayoutTab");
        //        OnPropertyChanged("ShowProcessTab");
        //        OnPropertyChanged("ShowAdvancedTab");
        //        StatusMessage = "Opened " + m.Program.DisplayName;
        //        RunProgramLoadedScript();
        //        VerifyPermissionsForFullGui();
        //        IsProgramValidated = ProgramManager.LoadedProgramIsValidated;
        //        if (ProgramManager.CurrentProgram != null)
        //        {
        //            _schedulePlusViewModel.MarshalScheduleMenuItems(ProgramManager.CurrentProgram.UseJobDataTable);
        //        }
        //    });
        //    MessagingService.Subscribe<ScheduleTableNameChangedMessage>(delegate
        //    {
        //        if (ProgramManager.CurrentProgram != null)
        //        {
        //            _schedulePlusViewModel.MarshalScheduleMenuItems(ProgramManager.CurrentProgram.UseJobDataTable);
        //        }
        //    });
        //    MessagingService.Subscribe(delegate (UserChangedMessage m)
        //    {
        //        if ((m.NewUser == null || m.NewUser.AccessLevel == AccessLevel.User) && IsAdvancedTabSelected)
        //        {
        //            IsRunTabSelected = true;
        //        }
        //        OnPropertyChanged("ShowProcessTab");
        //        OnPropertyChanged("ShowLayoutTab");
        //        OnPropertyChanged("ShowProcessTab");
        //        OnPropertyChanged("ShowAdvancedTab");
        //        if (m.OldUser != null && m.NewUser == null)
        //        {
        //            StatusMessage = m.OldUser.Name + " logged out";
        //        }
        //        else if (m.OldUser != null && !string.IsNullOrEmpty(m.OldUser.Name))
        //        {
        //            StatusMessage = "User changed from " + m.OldUser.Name + " to " + m.NewUser.Name;
        //        }
        //        else if (m.NewUser != null && !string.IsNullOrEmpty(m.NewUser.Name))
        //        {
        //            StatusMessage = "User changed to " + m.NewUser.Name;
        //        }
        //        if (ProgramManager.CurrentProgram != null)
        //        {
        //            VerifyPermissionsForFullGui();
        //        }
        //    });
        //    MessagingService.Subscribe<ViewSettingsChangedMessage>(delegate
        //    {
        //        ShowScheduleTab = ProgramManager.GlobalConfigurationManager.GetOrDefault("Show Schedule Tab", defaultValue: true) && ProgramManager.CurrentProgram != null && !IsReadySetGo;
        //        ShowProcessTab = ProgramManager.GlobalConfigurationManager.GetOrDefault("Show Process Tab", defaultValue: true) && ProgramManager.CurrentProgram != null;
        //        if (ProgramManager.CurrentProgram != null)
        //        {
        //            ProgramManager.CurrentProgram.ShowSchedulerTrace = ProgramManager.GlobalConfigurationManager.GetOrDefault("Show Scheduler Trace", defaultValue: false);
        //        }
        //    });
        //    MessagingService.Subscribe<ProgramClosedMessage>(delegate
        //    {
        //        Title = "BioFoundry";
        //        ShowScheduleTab = false;
        //        ShowProcessTab = false;
        //        OnPropertyChanged("ShowAdvancedTab");
        //        OnPropertyChanged("ShowLayoutTab");
        //        IsProgramValidated = false;
        //    });
        //    MessagingService.Subscribe<ProgramRunMessage>(delegate
        //    {
        //        if ((!IsScheduleTabSelected || !ProgramManager.Engine.IsOperating) && !IsAdvancedTabSelected)
        //        {
        //            IsRunTabSelected = true;
        //        }
        //        StatusMessage = "Running";
        //    });
        //    MessagingService.Subscribe(delegate (NotificationMessage m)
        //    {
        //        StatusMessage = m.Text;
        //    });
        //    MessagingService.Subscribe<ProgramStopMessage>(delegate
        //    {
        //        StatusMessage = "Run Stopped";
        //    });
        //    ProgramManager.GetCurrentTab = () => CurrentTab;
        //    ProgramManager.SetCurrentTab = delegate (int t)
        //    {
        //        CurrentTab = t;
        //    };
        //    AssayData.EstimedRunDurationInMinutesProvider = delegate (IAssayData a)
        //    {
        //        RunDurationCalculator runDurationCalculator2 = new RunDurationCalculator();
        //        runDurationCalculator2.Start(a.Assay, modal: true);
        //        return Math.Round(runDurationCalculator2.EstimatedDuration.TotalMinutes, 2);
        //    };
        //    JobData.EstimedRunDurationInMinutesProvider = delegate (IAssayData a)
        //    {
        //        RunDurationCalculator runDurationCalculator = new RunDurationCalculator();
        //        runDurationCalculator.Start(a.Assay, modal: true);
        //        return Math.Round(runDurationCalculator.EstimatedDuration.TotalMinutes, 2);
        //    };
        //    _schedulePlusViewModel = BootStrapper.GetInstance<SchedulePlusViewModel>();
        //    if (_schedulePlusViewModel != null)
        //    {
        //        _schedulePlusViewModel.Initialize();
        //    }
        //}
        //private void RunProgramLoadedScript()
        //{
        //    if (string.IsNullOrEmpty(ProgramManager.CurrentProgram.ScriptToRunOnProgramLoad))
        //    {
        //        return;
        //    }
        //    Script script = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Title == ProgramManager.CurrentProgram.ScriptToRunOnProgramLoad);
        //    if (script == null)
        //    {
        //        MessageBox.Show("Could not find script to run on program load titled: " + ProgramManager.CurrentProgram.ScriptToRunOnProgramLoad);
        //        return;
        //    }
        //    try
        //    {
        //        script.Run(ProgramManager.CurrentProgram.Parameters, ProgramManager.CurrentProgram.RuntimeInfo);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error while trying to execute script to run on program load: " + ProgramManager.CurrentProgram.ScriptToRunOnProgramLoad + " - " + ex.Message);
        //    }
        //} 
        #endregion


    }
}
