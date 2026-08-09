using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Messages;
using BioFoundry.ApplicationManager.Procedures;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Run;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using BioFoundry.ProcessModule.Models;
using BioFoundry.ProcessModule.Views;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Application = System.Windows.Application;
using ConfigurationManager = BioFoundry.ApplicationManager.Managers.ConfigurationManager;
using MessageBox = System.Windows.MessageBox;
using Process = BioFoundry.ApplicationManager.Processes.Process;

namespace BioFoundry.ProcessModule.ViewModels
{

    public class ProcessViewModel : BindableBase //, IPartImportsSatisfiedNotification
    {
        private SelectionManager SelectionManager = BootStrapper.GetInstance<SelectionManager>();


        private bool _ProcessIsEnabled;

        public bool ProcessIsEnabled
        {
            get { return _ProcessIsEnabled; }
            set
            { 
                SetProperty(ref _ProcessIsEnabled, value); 
            }
        }

        private Visibility _PermisionVisibility=Visibility.Collapsed;

        public Visibility PermisionVisibility
        {
            get { return _PermisionVisibility; }
            set { SetProperty(ref _PermisionVisibility, value); }
        }



        public ProgramManager ProgramManager { get; } = BootStrapper.GetInstance<ProgramManager>();

        private IMessagingService MessagingService = BootStrapCache.MessagingService;
        private RuntimeDataManager RuntimeDataManagerPrivate;
        private ConfigurationManager _configurationManager;


        public RuntimeDataManager RuntimeDataManager
        {
            get
            {
                if (RuntimeDataManagerPrivate == null)
                {
                    RuntimeDataManagerPrivate = BootStrapper.GetInstance<RuntimeDataManager>();
                }
                return RuntimeDataManagerPrivate;
            }
        }

        public ObservableCollection<Process> MiscProcesses { get; set; }

        private Process SelectedItemPrivate;
        public Process SelectedItem
        {
            get
            {
                return SelectedItemPrivate;
            }
            set
            {
                SetProperty(ref SelectedItemPrivate, value);
            }
        }

        private WorkcellProcess SelectedWorkcellProcessPrivate;
        public WorkcellProcess SelectedWorkcellProcess
        {
            get
            {
                return SelectedWorkcellProcessPrivate;
            }
            set
            {
                if (SelectedWorkcellProcessPrivate != value)
                {
                    if (SelectedWorkcellProcessPrivate != null)
                    {
                        SelectedWorkcellProcessPrivate.IsSelected = false;
                    }
                    SelectedWorkcellProcessPrivate = value;
                    if (SelectedWorkcellProcessPrivate != null)
                    {
                        SelectedWorkcellProcessPrivate.IsSelected = true;
                    }
                    RaisePropertyChanged("SelectedWorkcellProcess");
                    Process selectedProcess = SelectionManager.CurrentlySelectedItems.FirstOrDefault((object p) => p is Process) as Process;
                    if (selectedProcess != null && SelectedWorkcellProcessPrivate != null && !SelectedWorkcellProcess.Descendants().Any((Process p) => p == selectedProcess))
                    {
                        SelectionManager.ClearSelecedItems();
                    }
                }
                RefreshOnScheduleScriptsAndScreens();
            }
        }
        public ObservableCollection<WorkcellProcess> WorkcellProcesses => ProgramManager.CurrentProgram.Assays;

        private string _onScheduledScreensToolTip = "Names of Screens that will be presented when the assay is scheduled";
        public string OnScheduledScreensToolTip
        {
            get
            {
                return _onScheduledScreensToolTip;
            }
            set
            {
                SetProperty(ref _onScheduledScreensToolTip, value);
            }
        }
        private string _onScheduledScreensColor = "Black";
        public string OnScheduledScreensColor
        {
            get
            {
                return _onScheduledScreensColor;
            }
            set
            {
                SetProperty(ref _onScheduledScreensColor, value);
            }
        }

        private string _scriptsAndScreensString;
        public string ScriptsAndScreensString
        {
            get
            {
                return _scriptsAndScreensString;
            }
            set
            {
                if (_scriptsAndScreensString != value)
                {
                    _scriptsAndScreensString = value;
                    List<string> allScreensAndScripts = new List<string>();
                    if (ProgramManager.CurrentProgram != null)
                    {
                        //if (ProgramManager.CurrentProgram.Screens != null)
                        //{
                        //    allScreensAndScripts.AddRange(ProgramManager.CurrentProgram.Screens.Select((Screen s) => s.DisplayName.Trim()));
                        //}
                        if (ProgramManager.CurrentProgram.Scripts != null)
                        {
                            allScreensAndScripts.AddRange(ProgramManager.CurrentProgram.Scripts.Select((Script s) => s.FileName).ToList());
                        }
                    }
                    IEnumerable<string> source = from s in _scriptsAndScreensString.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                 select s.Trim() into s
                                                 where !string.IsNullOrEmpty(s)
                                                 select s;
                    SelectedWorkcellProcess.OnScheduledScriptsAndScreens = new ObservableCollection<string>(source.Where((string e) => allScreensAndScripts.Contains(e)));
                    IEnumerable<string> source2 = source.Where((string e) => !allScreensAndScripts.Contains(e));
                    if (source2.Any())
                    {
                        OnScheduledScreensToolTip = "Unrecognized Screen name(s): " + string.Join(",", source2.ToArray());
                        OnScheduledScreensColor = "Red";
                    }
                    else
                    {
                        OnScheduledScreensToolTip = "Names of Screens that will be presented when the assay is scheduled:\n   " + string.Join("\n   ", allScreensAndScripts.ToArray());
                        OnScheduledScreensColor = "Black";
                    }
                }
                RaisePropertyChanged("ScriptsAndScreensString");
            }
        }

        private StartupVariableSetting SelectedStartupVariableSettingPrivate;
        public StartupVariableSetting SelectedStartupVariableSetting
        {
            get
            {
                return SelectedStartupVariableSettingPrivate;
            }
            set
            {
                SetProperty(ref SelectedStartupVariableSettingPrivate, value);
            }
        }


        private double ScalePrivate = 1.0;
        public double Scale
        {
            get
            {
                return ScalePrivate;
            }
            set
            {
                if (ScalePrivate != value)
                {
                    ScalePrivate = value;
                    RaisePropertyChanged("Scale");
                    if (_configurationManager != null)
                    {
                        _configurationManager.Set("ProcessDesignerScale", ScalePrivate);
                    }
                    Trace.WriteLine("Scale = " + ScalePrivate.ToString("F2"));
                }
            }
        }

        public XRelayCommand CompileCommand { get; private set; }
        public XRelayCommand AddPlateProcessCommand { get; private set; }
        public XRelayCommand AddWorkcellProcessCommand { get; private set; }
        public XRelayCommand DeleteWorkcellProcessCommand { get; private set; }
        public XRelayCommand EditWorkcellProcessCommand { get; private set; }
        public XRelayCommand EditWorkcellProcessPropertiesCommand { get; private set; }
        public XRelayCommand DeleteProcess { get; private set; }
        public XRelayCommand WorkcellTimingDataPromptCommand { get; private set; }
        public XRelayCommand AddVariableCommand { get; private set; }
        public XRelayCommand DeleteVariableCommand { get; private set; }
        public XRelayCommand MoveVariableUpCommand { get; private set; }
        public XRelayCommand MoveVariableDownCommand { get; private set; }
        public XRelayCommand CloneWorkcellProcessCommand { get; private set; }
        public XRelayCommand CalculateRunDurationCommand { get; private set; }

        #region ProcessPalette显示切换
        public ICommand SearchCommand { get; set; }
        public ICommand CollapseCommand { get; set; }

        private Visibility _PaletteVisibility;
        public Visibility PaletteVisibility
        {
            get { return _PaletteVisibility; }
            set { SetProperty(ref _PaletteVisibility, value); }
        }

        private Visibility _ExpanderVisibility = Visibility.Hidden;
        public Visibility ExpanderVisibility
        {
            get { return _ExpanderVisibility; }
            set { SetProperty(ref _ExpanderVisibility, value); }
        }
        private double _SelfWidth = 208;
        public double SelfWidth
        {
            get { return _SelfWidth; }
            set { SetProperty(ref _SelfWidth, value); }
        }

        private InstrumentInstructionModel _SelectedInstance;
        public InstrumentInstructionModel SelectedInstance
        {
            get { return _SelectedInstance; }
            set { SetProperty(ref _SelectedInstance, value); }
        }

        public ObservableCollection<InstrumentInstructionModel> InstrumentInstances { get; set; } = new ObservableCollection<InstrumentInstructionModel>();
        public ObservableCollection<EstablishedInstrumentGroup> Instruments { get; set; } = new ObservableCollection<EstablishedInstrumentGroup>();


        private void InitInstrumentInstances()
        {
            //for (int i = 1; i < 6; i++)
            //{
            //    InstrumentInstances.Add(new InstrumentInstructionModel
            //    {
            //        Index = i,
            //        Name = $"通用命令{i}",
            //        DisableStatus = i % 2 == 0 ? true : false,

            //        PicturePath = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentIcos/{i}.png"
            //    });
            //}

            EstablishedInstrumentGroup group1 = new EstablishedInstrumentGroup() { CategoryName = LangProvider.Localize(InstrumentCategory.Robots.ToString()) };
            group1.EstablishedInstrumentModels?.Add(new EstablishedInstrumentModel
            {
                Name = "KX2",
                Manufacturer = "ABB",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/1.png"
            });
            group1.EstablishedInstrumentModels?.Add(new EstablishedInstrumentModel
            {
                Name = "KX3",
                Manufacturer = "SIEMENS",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/2.png"
            });
            group1.EstablishedInstrumentModels?.Add(new EstablishedInstrumentModel
            {
                Name = "KX4",
                Manufacturer = "BioHandler",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/3.png"
            });
            group1.EstablishedInstrumentModels?.Add(new EstablishedInstrumentModel
            {
                Name = "KX3",
                Manufacturer = "SIEMENS",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/2.png"
            });
            group1.EstablishedInstrumentModels?.Add(new EstablishedInstrumentModel
            {
                Name = "KX4",
                Manufacturer = "BioHandler",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/3.png"
            });

            EstablishedInstrumentGroup group2 = new EstablishedInstrumentGroup() { CategoryName = LangProvider.Localize(InstrumentCategory.Storage.ToString()) };
            group2.EstablishedInstrumentModels?.Add(new EstablishedInstrumentModel
            {
                Name = "KX2",
                Manufacturer = "ABB",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/1.png"
            });
            group2.EstablishedInstrumentModels?.Add(new EstablishedInstrumentModel
            {
                Name = "KX3",
                Manufacturer = "SIEMENS",
                PaletteImage = $"pack://application:,,,/BioFoundry.Controls;component/Images/InstrumentImages/PCR.png"
            });
            Instruments.Add(group1);
            Instruments.Add(group2);

        }

        #endregion

        #region ProcessSuface
        public List<ProcessToolMenuModel> ProcessToolMenus { get; set; } = new List<ProcessToolMenuModel>();
        private void InitProcessToolMenus()
        {
            ProcessToolMenus = new List<ProcessToolMenuModel>()
            {
                //剪切
                new ProcessToolMenuModel(){ProcessToolIco="\ue639",  ProcessToolName="Shear", ProcessDisplayText=LangProvider.Localize("Shear")},
                //复制
                new ProcessToolMenuModel(){ProcessToolIco="\ue62e",  ProcessToolName="Copy", ProcessDisplayText=LangProvider.Localize("Copy")},
                //粘贴
                new ProcessToolMenuModel(){ProcessToolIco="\ue65a",  ProcessToolName="Paste", ProcessDisplayText=LangProvider.Localize("Paste")},
                //删除
                new ProcessToolMenuModel(){ProcessToolIco="\ue63e",  ProcessToolName="Delete", ProcessDisplayText=LangProvider.Localize("Delete")},
                //撤销
                new ProcessToolMenuModel(){ProcessToolIco="\ue632",  ProcessToolName="Cancel", ProcessDisplayText=LangProvider.Localize("Cancel")},
                //恢复
                new ProcessToolMenuModel(){ProcessToolIco="\ue63b",  ProcessToolName="Recover", ProcessDisplayText=LangProvider.Localize("Recover")},
                //禁用
                new ProcessToolMenuModel(){ProcessToolIco="\ue636",  ProcessToolName="Disable", ProcessDisplayText=LangProvider.Localize("Disable")},
                //启用
                new ProcessToolMenuModel(){ProcessToolIco="\ue654",  ProcessToolName="IsDisable", ProcessDisplayText=LangProvider.Localize("IsDisable")},
                //程序检查
                new ProcessToolMenuModel(){ProcessToolIco="\ue658",  ProcessToolName="CheckingRoutine", ProcessDisplayText=LangProvider.Localize("CheckingRoutine")},
                //模拟结果
                new ProcessToolMenuModel(){ProcessToolIco="\ue643",  ProcessToolName="SimulatedResult", ProcessDisplayText=LangProvider.Localize("SimulatedResult")},
                //属性
                new ProcessToolMenuModel(){ProcessToolIco="\ue645",  ProcessToolName="Attribute", ProcessDisplayText=LangProvider.Localize("Attribute")},
                //组数量
                new ProcessToolMenuModel(){ProcessToolIco="\ue660",  ProcessToolName="Memory", ProcessDisplayText=LangProvider.Localize("Memory")},

            };
        }

        #endregion

        public ProcessViewModel()
        {
            ProcessIsEnabled = ProgramManager.User.HasPermission("LayOutIsEnabled");
         
            MiscProcesses = new ObservableCollection<Process>
            {
                new PoolProcess(),
                new StoragePoolProcess(),
                new WorkflowProcess
                {
                    Name = "Run Procedure",
                    Type = WorkflowProcessType.Procedure,
                     ImageSource ="pack://application:,,,/BioFoundry.ProcessModule;component/Images/v2procedure.png"  // "/Images/v2Procedure.png"
                },
                new WorkflowProcess
                {
                    Name = "Run Script",
                    Type = WorkflowProcessType.Script,
                  ImageSource ="pack://application:,,,/BioFoundry.ProcessModule;component/Images/v2script64.png"  // "/Images/v2script64.png"
                },
                //new WorkflowProcess
                //{
                //    Name = "Show Screen",
                //    Type = WorkflowProcessType.Screen,
                //    ImageSource = "/Images/monitor.png"
                //},  
                new WorkflowProcess
                {
                    Name = "Trigger",
                    Type = WorkflowProcessType.Trigger,
                  ImageSource ="pack://application:,,,/BioFoundry.ProcessModule;component/Images/trigger.png" // "/Images/trigger.png"
                }
            };

            SearchCommand = new XRelayCommand<object>(t =>
            {
                var obj = t;
            });

            CollapseCommand = new XRelayCommand<string>(t =>
            {
                switch (t)
                {
                    case "Expand":
                        {
                            ExpanderVisibility = Visibility.Hidden;
                            PaletteVisibility = Visibility.Visible;
                            SelfWidth = 208;
                            break;
                        }
                    case "Collapse":
                        {
                            ExpanderVisibility = Visibility.Visible;
                            PaletteVisibility = Visibility.Hidden;
                            SelfWidth = 22;
                            break;
                        }
                }
            });

            InitInstrumentInstances();
            InitProcessToolMenus();

            AddPlateProcessCommand = new XRelayCommand(delegate
            {
                if (SelectedWorkcellProcess != null)
                {
                    SelectedWorkcellProcess.NewPlateProcess();
                }
            },()=> ProcessIsEnabled);

            AddWorkcellProcessCommand = new XRelayCommand(delegate
            {
                int no = 2;
                string name = "Workcell Process 1";
                while (WorkcellProcesses.Any((WorkcellProcess w) => RuntimeDataManager.CleanName(w.Name) == RuntimeDataManager.CleanName(name)))
                {
                    name = "Workcell Process " + no;
                    no++;
                }
                WorkcellProcess selectedWorkcellProcess = WorkcellProcess.Create(name, ProgramManager.CurrentProgram);
                Log.LogProgramChange("Added Workcell Process: " + name);
                SelectedWorkcellProcess = selectedWorkcellProcess;
            });

            EditWorkcellProcessCommand = new XRelayCommand(delegate
            {
                string newName = default(string);
                while (true)
                {
                    RenameWorkcellProcessWindow renameWorkcellProcessWindow = new RenameWorkcellProcessWindow(SelectedWorkcellProcess.Name)
                    {
                        Text = SelectedWorkcellProcess.Name,
                        Owner = Application.Current.MainWindow,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner
                    };
                    bool? flag = renameWorkcellProcessWindow.ShowDialog();
                    if (flag.HasValue && flag.Value)
                    {
                        string name = SelectedWorkcellProcess.Name;
                        newName = renameWorkcellProcessWindow.Text;
                        if (SelectedWorkcellProcess.Name == newName)
                        {
                            break;
                        }
                        if (!WorkcellProcesses.Any((WorkcellProcess p) => p.Name == newName))
                        {
                            DeletionHelper.DeleteWorkcellProcessTables(SelectedWorkcellProcess);
                            DeletionHelper.DeleteWorkcellProcessFile(SelectedWorkcellProcess);
                            SelectedWorkcellProcess.Name = newName;
                            WorkcellProcess selectedWorkcellProcess = SelectedWorkcellProcess;
                            SelectedWorkcellProcess = null;
                            SelectedWorkcellProcess = selectedWorkcellProcess;
                            ProgramManager.CurrentProgram.OnPropertyChanged("Assays");
                            MessagingService.SafePublish(new WorkcellProcessRenamedMessage(this));
                            Log.LogProgramChange("Rename Workcell Process " + name + " to " + newName);
                            break;
                        }
                        MessageBox.Show("A Workcell Process with the specified name already exists.  Please select a unique name.");
                    }
                    else if (flag.HasValue && !flag.Value)
                    {
                        break;
                    }
                }
            }, () => SelectedWorkcellProcess != null);

            CloneWorkcellProcessCommand = new XRelayCommand(delegate
            {
                string text = SelectedWorkcellProcess?.Name;
                WorkcellProcess workcellProcess3 = (WorkcellProcess)SelectedWorkcellProcess.Clone(isMove: true);
                int index = 2;
                while (ProgramManager.CurrentProgram.Assays.Any((WorkcellProcess w) => w.Name == SelectedWorkcellProcess.Name + " " + index))
                {
                    index++;
                }
                workcellProcess3.Name = SelectedWorkcellProcess.Name + " " + index;
                workcellProcess3.Index = ProgramManager.CurrentProgram.Assays.Max((WorkcellProcess p) => p.Index) + 1;
                ProgramManager.CurrentProgram.Assays.Add(workcellProcess3);
                Log.LogProgramChange("Clone Workcell Process " + text + " to " + workcellProcess3.Name);
                SelectedWorkcellProcess = workcellProcess3;
            }, () => SelectedWorkcellProcess != null);

            DeleteProcess = new XRelayCommand(delegate
            {
                Log.LogProgramChange("Delete Process " + SelectedItem.Name);
                SelectedItem.Delete(confirm: true);
                SelectionManager.ClearSelecedItems();
                UpdateSelection();
            }, () => ProcessIsEnabled);

            DeleteWorkcellProcessCommand = new XRelayCommand(delegate
            {
                if (SelectedWorkcellProcess != null && WorkcellProcesses.Contains(SelectedWorkcellProcess))
                {
                    Log.LogProgramChange("Delete Workcell Process: " + SelectedWorkcellProcess.Name);
                    SelectedWorkcellProcess.Delete(confirm: true);
                    SelectedWorkcellProcess = WorkcellProcesses.LastOrDefault();
                }
                UpdateSelection();
            });

            EditWorkcellProcessPropertiesCommand = new XRelayCommand(delegate
            {
                SelectionManager.Select(this, SelectedWorkcellProcess);
            }, () => SelectedWorkcellProcess != null);

            WorkcellTimingDataPromptCommand = new XRelayCommand(delegate
            {
                bool? flag = new PlateProcessTimingView
                {
                    DataContext = new PlateProcessTimingVM(SelectedWorkcellProcess),
                    Owner = Application.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                }.ShowDialog();
                if (flag.HasValue)
                {
                    _ = flag.Value;
                }
            }, () => SelectedWorkcellProcess != null);

            CalculateRunDurationCommand = new XRelayCommand(delegate
            {
                new RunDurationCalculator().Start(SelectedWorkcellProcess);
            });

            CompileCommand = new XRelayCommand(delegate
            {
                foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
                {
                    try
                    {
                        assay.UpdateProgram(ProgramManager.CurrentProgram);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error while compiling process: " + assay.Name + " - " + ex.Message);
                    }
                }
                CreateDefaultVariables();
                CreateSchedulerWorkflow();
                if (!ProgramManager.CurrentProgram.Procedures.Any((Procedure p) => p.Title == "Scheduler Trace") && ProgramManager.CurrentProgram.ShowSchedulerTrace)
                {
                    ProgramManager.CreateProcedure("Scheduler Trace");
                }
                BootStrapper.GetInstance<ProcessValidationManager>().ValidateRecursive(SelectedWorkcellProcess);
            });



            AddVariableCommand = new XRelayCommand(delegate
            {
                StartupVariableSetting startupVariableSetting = new StartupVariableSetting
                {
                    VariableName = ProgramManager.CurrentProgram.Variables.Select((VariableBase v) => v.Name).FirstOrDefault()
                };
                SelectedWorkcellProcess.StartupVariableSettings.Add(startupVariableSetting);
                SelectedStartupVariableSetting = startupVariableSetting;
            });
            DeleteVariableCommand = new XRelayCommand(delegate
            {
                SelectedWorkcellProcess.StartupVariableSettings.Remove(SelectedStartupVariableSetting);
            }, () => SelectedStartupVariableSetting != null);

            MoveVariableUpCommand = new XRelayCommand(delegate
            {
                int num2 = SelectedWorkcellProcess.StartupVariableSettings.IndexOf(SelectedStartupVariableSetting);
                num2--;
                if (num2 < 0)
                {
                    num2 = 0;
                }
                StartupVariableSetting selectedStartupVariableSetting2 = SelectedStartupVariableSetting;
                SelectedWorkcellProcess.StartupVariableSettings.Remove(SelectedStartupVariableSetting);
                SelectedWorkcellProcess.StartupVariableSettings.Insert(num2, selectedStartupVariableSetting2);
                SelectedStartupVariableSetting = selectedStartupVariableSetting2;
                ProgramManager.CurrentProgram.HasBeenModified = true;
            }, () => SelectedStartupVariableSetting != null);

            MoveVariableDownCommand = new XRelayCommand(delegate
            {
                int num = SelectedWorkcellProcess.StartupVariableSettings.IndexOf(SelectedStartupVariableSetting);
                num++;
                if (num >= SelectedWorkcellProcess.StartupVariableSettings.Count)
                {
                    num = SelectedWorkcellProcess.StartupVariableSettings.Count - 1;
                }
                StartupVariableSetting selectedStartupVariableSetting = SelectedStartupVariableSetting;
                SelectedWorkcellProcess.StartupVariableSettings.Remove(SelectedStartupVariableSetting);
                SelectedWorkcellProcess.StartupVariableSettings.Insert(num, selectedStartupVariableSetting);
                SelectedStartupVariableSetting = selectedStartupVariableSetting;
                ProgramManager.CurrentProgram.HasBeenModified = true;
            }, () => SelectedStartupVariableSetting != null);

            CalculateRunDurationCommand = new XRelayCommand(delegate
            {
                new RunDurationCalculator().Start(SelectedWorkcellProcess);
            });

            _configurationManager = BootStrapper.GetInstance<ConfigurationManager>();
            if (_configurationManager != null)
            {
                Scale = _configurationManager.GetOrDefault("ProcessDesignerScale", 1.0);
            }

            IMessagingService instance = BootStrapper.GetInstance<IMessagingService>();
            instance.Subscribe(delegate (WorkcellProcessSelectionChangedMessage m)
            {
                if (ProgramManager.CurrentProgram != null)
                {
                    WorkcellProcess workcellProcess2 = m.WorkcellProcess;
                    if (workcellProcess2 == null && WorkcellProcesses.Count != 0)
                    {
                        workcellProcess2 = WorkcellProcesses[0];
                    }
                    SelectedWorkcellProcess = workcellProcess2;
                    RefreshOnScheduleScriptsAndScreens();
                }
            });

            instance.Subscribe(delegate (AppProcessTabSelectionMessage m)
            {
                if (m.IsSelected)
                {
                    WorkcellProcess workcellProcess = WorkcellProcesses.FirstOrDefault((WorkcellProcess p) => p.IsSelected);
                    if (workcellProcess == null && WorkcellProcesses.Count != 0)
                    {
                        workcellProcess = WorkcellProcesses[0];
                    }
                    SelectedWorkcellProcess = workcellProcess;
                }
            });
            instance.Subscribe(delegate (OnMainViewTabChanged m)
            {
                OnMainViewTabChangedMessage(m);
            });

            OnImportsSatisfied();
        }

        private void OnMainViewTabChangedMessage(OnMainViewTabChanged m)
        {
            if (m.TabHeader == "Process")
            {
                RefreshOnScheduleScriptsAndScreens();
            }
        }

        public void OnImportsSatisfied()
        {
            MessagingService.Subscribe<SelectedItemChangedMessage>(delegate
            {
                UpdateSelection();
            });
            MessagingService.Subscribe<ProgramLoadedMessage>(delegate
            {
                SelectedWorkcellProcess = WorkcellProcesses.FirstOrDefault();
                RaisePropertyChanged("Scripts");
                RaisePropertyChanged("ScriptsComboSelection");
                ProgramManager.CurrentProgram.Scripts.CollectionChanged += delegate
                {
                    RaisePropertyChanged("Scripts");
                };
                ProgramManager.CurrentProgram.Scripts.CollectionChanged += delegate
                {
                    RaisePropertyChanged("ScriptsComboSelection");
                };
            });
        }

        private void RefreshOnScheduleScriptsAndScreens()
        {
            List<string> allScreensAndScripts = new List<string>();
            if (ProgramManager.CurrentProgram == null || SelectedWorkcellProcess == null)
            {
                return;
            }
            //if (ProgramManager.CurrentProgram.Screens != null)
            //{
            //    allScreensAndScripts.AddRange(ProgramManager.CurrentProgram.Screens.Select((Screen s) => s.DisplayName.Trim()));
            //}
            if (ProgramManager.CurrentProgram.Scripts != null)
            {
                allScreensAndScripts.AddRange(ProgramManager.CurrentProgram.Scripts.Select((Script s) => s.FileName.Trim()));
            }
            ScriptsAndScreensString = string.Join(", ", from s in SelectedWorkcellProcess.OnScheduledScriptsAndScreens
                                                        where !string.IsNullOrEmpty(s)
                                                        select s.Trim() into s
                                                        where allScreensAndScripts.Contains(s)
                                                        select s);
        }

        private void UpdateSelection()
        {
            SelectedItem = SelectionManager.CurrentlySelectedItems.Where((object i) => i is Process).Cast<Process>().FirstOrDefault((Process i) => !(i is EmptyProcess));
        }

        private void CreateDefaultVariables()
        {
            VariableNameHelper.Reset();
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Result"))
            {
                ProgramManager.CurrentProgram.Variables.Add(new BooleanVariable("Result"));
            }
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Current Labware"))
            {
                ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Current Labware"));
            }
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == VariableNameHelper.BarcodeOfPlateInProcess))
            {
                ProgramManager.CurrentProgram.Variables.Add(new StringVariable(VariableNameHelper.BarcodeOfPlateInProcess));
            }
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "Strategy"))
            {
                ProgramManager.CurrentProgram.Variables.Add(new StringVariable("Strategy"));
            }
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "All Workcell Processes Complete"))
            {
                ProgramManager.CurrentProgram.Variables.Add(new BooleanVariable("All Workcell Processes Complete", initialValue: false));
            }
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == VariableNameHelper.CurrentWorkcellProcessVariableName))
            {
                ProgramManager.CurrentProgram.Variables.Add(new StringVariable(VariableNameHelper.CurrentWorkcellProcessVariableName));
            }
            if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == VariableNameHelper.CurrentPlateProcessVariableName))
            {
                ProgramManager.CurrentProgram.Variables.Add(new StringVariable(VariableNameHelper.CurrentPlateProcessVariableName));
            }
            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                foreach (Process subProcess in assay.SubProcesses)
                {
                    _ = subProcess;
                    if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == assay.Name + ".Complete"))
                    {
                        ProgramManager.CurrentProgram.Variables.Add(new BooleanVariable(assay.Name + ".Complete", initialValue: false));
                    }
                }
            }
        }

        public void CreateSchedulerWorkflow()
        {
            if (!ProgramManager.CurrentProgram.Procedures.SelectMany((Procedure p) => p.WorkFlow.GetChildrenRecursive()).Any((WorkFlow wf) => wf.Name == "Run Scheduler"))
            {
                WhileLoopWorkflow whileLoopWorkflow = new WhileLoopWorkflow();
                whileLoopWorkflow.LoopType = TypeOfLoop.While;
                string left = string.Empty;
                string right = string.Empty;
                if (ProgramManager.CurrentProgram.Assays.Count > 0 && ProgramManager.CurrentProgram.Assays[0].SubProcesses.Count > 0)
                {
                    left = "All Workcell Processes Complete";
                    right = "False";
                }
                whileLoopWorkflow.Evaluation = new VariableEvaluation
                {
                    LeftType = Identifier.Variable,
                    Left = left,
                    RightType = Identifier.Value,
                    Right = right,
                    Evaluator = Evaluator.Equal
                };
                whileLoopWorkflow.Sequence.Sequence.Add(new RoundRobbinScheduler());
                Procedure procedure = ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == "Start").FirstOrDefault();
                if (procedure != null)
                {
                    procedure.AddWorkflow(whileLoopWorkflow);
                }
                else
                {
                    MessageBox.Show("Could not add Scheduler to Start Procedure. Please ensure Start Procedure exists");
                }
            }
        }
    }
}
