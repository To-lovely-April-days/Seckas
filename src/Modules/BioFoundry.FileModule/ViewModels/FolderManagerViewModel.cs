using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager;
using BioFoundry.Controls.Common.MessageSentEvent;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;
using Prism.Regions;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BioFoundry.ApplicationManager.CommonModels;
using BioFoundry.Controls.Languages;
using BioFoundry.Base.Common;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.ComponentModel.Composition;
using System.Text.RegularExpressions;

namespace BioFoundry.FileModule.ViewModels
{
    internal class FolderManagerViewModel : BindableBase  
    {
        private const string FileMainViewRegion = "FileMainViewRegion";
        private IDialogService _dialogService;
        private IRegionManager _regionManager;
        private IEventAggregator _ea;
        private ProgramManager ProgramManager = BootStrapper.GetInstance<ProgramManager>();
        private FileManager FileManager = BootStrapper.GetInstance<FileManager>();
        private ConfigurationManager ConfigurationManager = BootStrapper.GetInstance<ConfigurationManager>();
        public List<MenuItemModel> LeftMenus { get; set; } = new List<MenuItemModel>();

        private bool IsProgramRunning
        {
            get
            {
                if (ProgramManager != null)
                {
                    return ProgramManager.IsProgramRunning;
                }
                return false;
            }
        }

        private ObservableCollection<ProgramInformation> ProgramsPrivate=new ObservableCollection<ProgramInformation>(); 
        public ObservableCollection<ProgramInformation> Programs
        {
            get
            {
                return ProgramsPrivate;
            }
            set
            {
               SetProperty(ref ProgramsPrivate, value);
            }
        } 

        private ObservableCollection<ProgramInformation> RecentProgramsPrivate=new ObservableCollection<ProgramInformation>();
        public ObservableCollection<ProgramInformation> RecentPrograms
        {
            get
            {
                return RecentProgramsPrivate;
            }
            set
            {
                SetProperty(ref RecentProgramsPrivate, value);
            }
        }

        public string BioFoundryFolder
        {
            get
            {
                string orDefault = ConfigurationManager.GetOrDefault("BioFoundryProgramsFolder", Program.DefaultBioFoundryFolder);
                if (!Directory.Exists(orDefault))
                {
                    return Program.DefaultBioFoundryFolder;
                }
                return orDefault;
            }
        }


        public XRelayCommand FileBackMainCommand { get; private set; }
        public XRelayCommand FileNewDialogCommand { get; private set; } 
        public XRelayCommand OpenFromDialogCommand { get; private set; } 
        public XRelayCommand<object> OpenCommand { get; private set; }

        public FolderManagerViewModel(IDialogService dialogService, IRegionManager regionManager, IEventAggregator ea)
        {
            _dialogService = dialogService;
            _regionManager = regionManager;
            _ea = ea;

            FileBackMainCommand = new  XRelayCommand(() =>
            {
                if(ProgramManager != null && ProgramManager.CurrentProgram != null)
                {
                    //发布消息 --从File 返回了主界面
                    _ea.GetEvent<ToggleMainFileEvent>().Publish(true); 
                } 
             }, () => ProgramManager != null && ProgramManager.CurrentProgram != null); 

            FileNewDialogCommand = new XRelayCommand(FileNewDialogAction, () => ProgramManager != null); //&& ProgramManager.User != null && ProgramManager.User.AccessLevel != AccessLevel.User);
            OpenFromDialogCommand = new XRelayCommand(OpenFromDialogAction);

            OpenCommand = new XRelayCommand<Object>((o) =>
            {
                ProgramInformation proInfo = o as ProgramInformation;
                if (proInfo != null)
                {
                    if (ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused || ProgramManager.Engine.IsOperating || ProgramManager.Engine.IsPaused))
                    {
                        System.Windows.MessageBox.Show("Please stop the currently running program before loading another.");
                    }
                    else
                    {
                        proInfo.IsCurrentProgram = true;
                        ProgramInformation lastProInfo = Programs.FirstOrDefault((ProgramInformation p) => p.IsCurrentProgram = true);
                        if (lastProInfo != null)
                        {
                            lastProInfo.IsCurrentProgram = false;
                        }
                        ProgramManager.OpenProgram(proInfo.ProgramPath);
                        if (ProgramManager.CurrentProgram != null)
                        {
                            _ea.GetEvent<ToggleMainFileEvent>().Publish(true);
                            _ea.GetEvent<NavTargetViewEvent>().Publish("RunView");
                            GetRecentPrograms();
                        }
                    }
                }
            });

            _ea.GetEvent<FileSaveEvent>().Subscribe((s) =>
            {
                FileSaveAction();
            });


            InitLeftMenus();

            LoadPrograms();
        }
         
        public void LoadPrograms()
        {
            GetProgramsFromFolder();
            GetRecentPrograms();
        }
        private void InitLeftMenus()
        {
            LeftMenus = new List<MenuItemModel>()
            {
                  new MenuItemModel(_regionManager,FileMainViewRegion,"FileNewCreateView"){MenuIcon="\ue677", MenuName=LanguageManager.Instance.GetLangValue("File_NewCreate")},
                  new MenuItemModel(_regionManager,FileMainViewRegion,"FileOpenView"){MenuIcon="\ue670", MenuName=LanguageManager.Instance.GetLangValue("File_Open")},
                  //new MenuItemModel(_regionManager,FileMainViewRegion,"FileCloudDocView"){MenuIcon="\ue675", MenuName=LanguageManager.Instance.GetLangValue("File_CloudDoc")},
                  //new MenuItemModel(_regionManager,FileMainViewRegion,"FileHistoryVersionView"){MenuIcon="\ue676", MenuName=LanguageManager.Instance.GetLangValue("File_HistoryVersion")},
                  //new MenuItemModel(_regionManager,FileMainViewRegion,"FileSaveView"){MenuIcon="\ue67a", MenuName=LanguageManager.Instance.GetLangValue("File_Save"),
                  ////切换导航后、 执行保存事件
                  //                                              Func=()=>{   _ea.GetEvent<FileSaveEvent>().Publish(true); return true; } },
                  //new MenuItemModel(_regionManager,FileMainViewRegion,"FileSaveAsView"){MenuIcon="\ue679", MenuName=LanguageManager.Instance.GetLangValue("File_SaveAs")},
                  //new MenuItemModel(_regionManager,FileMainViewRegion,"FileImportView"){MenuIcon="\ue673", MenuName=LanguageManager.Instance.GetLangValue("File_Import")},
                  //new MenuItemModel(_regionManager,FileMainViewRegion,"FileExportView"){MenuIcon="\ue672", MenuName=LanguageManager.Instance.GetLangValue("File_Export")},
                 // new MenuItemModel(_regionManager,FileMainViewRegion,"FileHelpView"){MenuIcon="\ue678", MenuName=LanguageManager.Instance.GetLangValue("File_Help")},
                  new MenuItemModel(_regionManager,FileMainViewRegion,"FileAboutView"){MenuIcon="\ue671",MenuName=LanguageManager.Instance.GetLangValue("File_About")},
            };    
            //默认打开---打开页面
            var open = LeftMenus.FirstOrDefault(x => x.MenuName == LanguageManager.Instance.GetLangValue("File_Open"));
            open?.OpenNaviGateViewCommand.Execute(open);
        }
        private void FileNewDialogAction()
        {
            if (ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused || ProgramManager.Engine.IsOperating || ProgramManager.Engine.IsPaused))
            {
                MessageBox.Show("Please stop the currently running program before creating another.");
            }
            else
            {
                Program currentProgram = ProgramManager.CurrentProgram;

                ProgramManager.NewProgram(_dialogService);
                if (ProgramManager.CurrentProgram != null) //&& ProgramManager.CurrentProgram != currentProgram)
                {
                    //发布消息 --从File 返回了主界面
                    _ea.GetEvent<ToggleMainFileEvent>().Publish(true);
                    _ea.GetEvent<NavTargetViewEvent>().Publish("LayoutView");
                    LoadPrograms();
                }

                var Programs = FileManager.GetProgramsFromFolder();

                if (ProgramManager.CurrentProgram != null)
                {
                    Programs.First((ProgramInformation e) => e.ProgramPath == ProgramManager.CurrentProgram.FileName).IsCurrentProgram = true;
                }
            }

        }
        private void FileSaveAction()
        {
            string path = default(string);
            if (ProgramManager != null && ProgramManager.CurrentProgram != null)
            {
                if (IsProgramRunning)
                {
                    MessageBox.Show("Please stop the currently running program before saving.");
                }
                else if (ProgramManager.CurrentProgram.CurrentUserHasEditOrGreaterAccessLevel)
                {

                    try
                    {
                        if (ProgramManager.SaveProgram())
                        {
                            path = ProgramManager.CurrentProgram.RootFilePath;
                            var Programs = FileManager.GetProgramsFromFolder();
                            if (!Programs.Any((ProgramInformation p) => p.ProgramPath == path))
                            {
                                ProgramInformation item = new ProgramInformation(Path.GetDirectoryName(path) !);
                                Programs.Add(item);
                            }
                            //ProgramInformation programInformation2 = Programs.Where((ProgramInformation p) => p.ProgramPath == ProgramManager.CurrentProgram.FileName).FirstOrDefault()!;
                            //if (programInformation2 != null)
                            //{
                            //    string fileName2 = programInformation2.ProgramFolderPath + "\\Data\\LayoutImage.png";
                            //    (from e in BootStrapper.GetInstances<IExportService>()
                            //     where e.Name == "Image (.png)"
                            //     select e).FirstOrDefault().Export(fileName2);
                            //}
                            FileManager.GetProgramsFromFolder();
                             GetRecentPrograms();

                        }
                    }
                    catch (Exception ex3)
                    {

                      //  System.Windows.MessageBox.Show("Could not Save current program '" + ProgramManager.CurrentProgram.FileName + "', error: " + ex3.Message, "Could not Save current program", MessageBoxButton.OK, MessageBoxImage.Hand);
                    }
                }


            } 
        }
        private void OpenFromDialogAction()
        {
            if (ProgramManager.CurrentProgram != null && (ProgramManager.CurrentProgram.IsRunning || ProgramManager.CurrentProgram.IsPaused || ProgramManager.Engine.IsOperating || ProgramManager.Engine.IsPaused))
            {
                MessageBox.Show("Please stop the currently running program before loading another.");
            }
            else
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "BioFoundry Files (*.pro)|*.pro|All Files (*.*)|*.*"
                };
                bool? flag = openFileDialog.ShowDialog();
                if (flag.HasValue && flag.Value)
                {
                    ProgramManager.OpenProgram(openFileDialog.FileName);
                    ProgramInformation programInformation3 = Programs.FirstOrDefault((ProgramInformation p) => p.IsCurrentProgram = true);
                    if (programInformation3 != null)
                    {
                        programInformation3.IsCurrentProgram = false;
                    }
                    if (ProgramManager.CurrentProgram != null)
                    {
                        ProgramInformation programInformation4 = Programs.FirstOrDefault((ProgramInformation p) => p.ProgramPath == ProgramManager.CurrentProgram.FileName);
                        if (programInformation4 != null)
                        {
                            programInformation4.IsCurrentProgram = true;
                        }

                        GetRecentPrograms();

                        //发布消息 --从File 返回了主界面
                        _ea.GetEvent<ToggleMainFileEvent>().Publish(true);
                        _ea.GetEvent<NavTargetViewEvent>().Publish("RunView");  //LayoutView
                        LoadPrograms();
                    }
                }
            }
        }

        private void GetProgramsFromFolder()
        {
            Programs.Clear();
            string[] directories = Directory.GetDirectories(BioFoundryFolder);
            foreach (string dirPath in directories)
            {
                if (!Programs.Any((ProgramInformation p) => p.ProgramFolderPath == dirPath) && Directory.GetFiles(dirPath).Any((string f) => f.ToLower().EndsWith(".pro")))
                {
                    ProgramInformation programInformation = new ProgramInformation(dirPath);
                    if (PassesFilter(programInformation.ProgramPath))
                    {
                        programInformation.IsFolderProgram = true;
                        Programs.Add(programInformation);
                    }
                }
            }
            IOrderedEnumerable<ProgramInformation> collection = Programs.OrderBy((ProgramInformation x) => PadNumbers(x.DisplayName));
            Programs = new ObservableCollection<ProgramInformation>(collection);
        }
        private void GetRecentPrograms()
        {
            RecentPrograms.Clear();
            foreach (string path in Filter(ProgramManager.GetRecentPrograms()))
            {
                if (!File.Exists(path))
                {
                    continue;
                }
                if (!Programs.Any((ProgramInformation p) => p.ProgramPath == path))
                {
                    ProgramInformation item = new ProgramInformation(Path.GetDirectoryName(path));
                    Programs.Add(item);
                }
                if (Programs.Any((ProgramInformation p) => p.ProgramPath == path))
                {
                    RecentPrograms.Add(Programs.Where((ProgramInformation p) => p.ProgramPath == path).FirstOrDefault());
                }
            }
            //if (Programs.Count() < 6)
            //{
            //    RecentPrograms.Clear();
            //}
            RaisePropertyChanged("RecentPrograms");
        }

        private IEnumerable<string> Filter(IEnumerable<string> programs)
        {
            IProgramsFilter programsFilter = BootStrapper.GetInstances<IProgramsFilter>().FirstOrDefault();
            if (programsFilter == null)
            {
                return programs;
            }
            return programsFilter.FilterPrograms(programs);
        }

        private bool PassesFilter(string programName)
        {
            return Filter(new string[1] { programName }).Any();
        }

        private string PadNumbers(string input)
        {
            return Regex.Replace(input, "[0-9]+", (Match match) => match.Value.PadLeft(10, '0'));
        }

       
    }
}

