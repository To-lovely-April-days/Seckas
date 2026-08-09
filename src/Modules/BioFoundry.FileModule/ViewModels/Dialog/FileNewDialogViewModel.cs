using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Services;
using HandyControl.Interactivity;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Services.Dialogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DialogResult = Prism.Services.Dialogs.DialogResult;
using BioFoundry.ApplicationManager.Services;

namespace BioFoundry.FileModule.ViewModels.Dialog
{
    public class FileNewDialogViewModel : BindableBase, IDialogAware
    {
        #region 属性
        private string ProgramNamePrivate;
        public string ProgramName
        {
            get
            {
                return ProgramNamePrivate;
            }
            set
            {
                SetProperty(ref ProgramNamePrivate, value);
            }
        }

        private string MessagePrivate;
        public string Message
        {
            get
            {
                return MessagePrivate;
            }
            set
            {
                SetProperty(ref MessagePrivate, value);
            }
        }

        private string WindowTitlePrivate;
        public new string WindowTitle
        {
            get
            {
                return WindowTitlePrivate;
            }
            set
            {
                SetProperty(ref WindowTitlePrivate, value);
            }
        }

        private string LocationPrivate;
        public string Location
        {
            get
            {
                if (LocationPrivate != null)
                {
                    return LocationPrivate;
                }
                LocationPrivate = ConfigurationManager.GetOrDefault("BioFoundryProgramsFolder", Program.DefaultBioFoundryFolder);
                return LocationPrivate;
            }
            set
            {
                SetProperty(ref LocationPrivate, value);
            }
        }

        private ConfigurationManager ConfigurationManagerPrivate;
        public ConfigurationManager ConfigurationManager
        {
            get
            {
                if (ConfigurationManagerPrivate != null)
                {
                    return ConfigurationManagerPrivate;
                }
                ConfigurationManagerPrivate = BootStrapper.GetInstance<ProgramManager>().GlobalConfigurationManager;
                return ConfigurationManagerPrivate;
            }
            set
            {
                SetProperty(ref ConfigurationManagerPrivate, value);
            }
        }

        public FileInfo ProgramFileInfo { get; private set; }
         
        public string Title => ""; 
        #endregion


        public event Action<IDialogResult> RequestClose;
        /// <summary>
        /// 允许关闭
        /// </summary>
        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            //窗口关闭
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {  //打开之前传递的参数过来，这里接收

        }

        public XRelayCommand CloseWindowCommand { get; private set; }
        public XRelayCommand OpenChoosePathCommand { get; private set; }
        public XRelayCommand OkPathCommand { get; private set; }
 
        public FileNewDialogViewModel()
        {
            CloseWindowCommand = new XRelayCommand( () =>
            {
                // 关闭当前窗口--取消
                DialogResult result = new DialogResult(ButtonResult.Cancel);
                RequestClose?.Invoke(result);
            });

            OpenChoosePathCommand = new XRelayCommand( () =>
            {
                FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
                {
                    SelectedPath = LocationPrivate
                };
                if (!string.IsNullOrEmpty(folderBrowserDialog.ShowDialog().ToString()))
                {
                    Location = folderBrowserDialog.SelectedPath;
                }
            });

            OkPathCommand = new XRelayCommand ( () =>
            {
                try
                {
                    ProgramName = ProgramName.Replace(".pro", string.Empty, StringComparison.InvariantCultureIgnoreCase);
                    string text = ProgramName;
                    if (!ProgramName.ToLower().EndsWith(".pro"))
                    {
                        text += ".pro";
                    }
                    text = Path.Combine(Path.Combine(Location, ProgramName), text);
                    ProgramFileInfo = new FileInfo(text);
                    if (ProgramFileInfo.Exists)
                    {
                        UserInteraction.ShowWarning("A program with the specified name already exists. Please select a unique name, or delete the existing program.", "Program already exists!");
                        return;
                    }

                    //传参：
                    DialogParameters pairs = new DialogParameters
                    {
                        { "location", Location },
                        { "programname", text },
                        { "ProgramFileInfo", ProgramFileInfo }
                    };

                    // 关闭当前窗口--确定
                    DialogResult result = new DialogResult(ButtonResult.OK, pairs);
                    RequestClose?.Invoke(result);
                }
                catch
                {
                    UserInteraction.ShowError("Could not create the program as named. Check to make sure the name and location are valid.", "Error Creating Program.");
                    return;
                }  
            });

            FindDefaultName();

        }
        /// <summary>
        /// 目录递增
        /// </summary>
        private void FindDefaultName()
        {
            int num = 1;
            while (Directory.Exists(Path.Combine(Location, "BioFoundryProgram" + num)))
            {
                num++;
            }
            ProgramName = "BioFoundryProgram" + num;
        }

    }
}
