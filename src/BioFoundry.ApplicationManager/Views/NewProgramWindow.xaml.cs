using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace BioFoundry.ApplicationManager.Views
{
    public partial class NewProgramWindow : Window, INotifyPropertyChanged, IProgramWindow 
    {
        private string ProgramNamePrivate;

        private string MessagePrivate;

        private string WindowTitlePrivate;

        private string LocationPrivate;

        private ConfigurationManager ConfigurationManagerPrivate;

        public string ProgramName
        {
            get
            {
                return ProgramNamePrivate;
            }
            set
            {
                if (ProgramNamePrivate != value)
                {
                    ProgramNamePrivate = value;
                    OnPropertyChanged("ProgramName");
                }
            }
        }

        public string Message
        {
            get
            {
                return MessagePrivate;
            }
            set
            {
                if (MessagePrivate != value)
                {
                    MessagePrivate = value;
                    OnPropertyChanged("Message");
                }
            }
        }

        public string WindowTitle
        {
            get
            {
                return WindowTitlePrivate;
            }
            set
            {
                if (WindowTitlePrivate != value)
                {
                    WindowTitlePrivate = value;
                    OnPropertyChanged("WindowTitle");
                }
            }
        }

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
                if (LocationPrivate != value)
                {
                    LocationPrivate = value;
                    OnPropertyChanged("Location");
                }
            }
        }

        public ConfigurationManager ConfigurationManager
        {
            get
            {
                if (ConfigurationManagerPrivate != null)
                {
                    return ConfigurationManagerPrivate;
                }
                ConfigurationManager configurationManager = (ConfigurationManagerPrivate = BootStrapper.GetInstance<ProgramManager>().GlobalConfigurationManager);
                return ConfigurationManagerPrivate;
            }
            set
            {
                if (ConfigurationManagerPrivate != value)
                {
                    ConfigurationManagerPrivate = value;
                    OnPropertyChanged("ConfigurationManager");
                }
            }
        }

        public FileInfo ProgramFileInfo { get; private set; }

        public XRelayCommand Okay { get; private set; }

        public XRelayCommand Cancel { get; private set; }

        public XRelayCommand Browse { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public NewProgramWindow()
            : this("New Program", "Create a new Program...")
        {
        }

        public NewProgramWindow(string title, string message)
        {
            WindowTitle = title;
            Message = message;
            InitializeComponent();
            base.DataContext = this;
            base.Loaded += delegate
            {
                NameBox.Focus();
                Keyboard.Focus(NameBox);
                NameBox.SelectAll();
            };
            FindDefaultName();
            Okay = new XRelayCommand(delegate
            {
                try
                {
                    ProgramName = ProgramName.Replace(".pro", string.Empty, StringComparison.InvariantCultureIgnoreCase);
                    string text = ProgramName;
                    if (!text.ToLower().EndsWith(".pro"))
                    {
                        text += ".pro";
                    }
                    text = Path.Combine(Path.Combine(Location, ProgramName), text);
                    ProgramFileInfo = new FileInfo(text);
                    if (ProgramFileInfo.Exists)
                    {
                        System.Windows.MessageBox.Show("A program with the specified name already exists. Please select a unique name, or delete the existing program.", "Program already exists!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                        return;
                    }
                }
                catch
                {
                    System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Could not create the program as named. Check to make sure the name and location are valid."), "Error Creating Program.", MessageBoxButton.OK, MessageBoxImage.Hand);
                    return;
                }
                base.DialogResult = true;
                Close();
            }, () => !string.IsNullOrEmpty(ProgramName) && !string.IsNullOrEmpty(Location));
            Cancel = new XRelayCommand(delegate
            {
                base.DialogResult = false;
                Close();
            });
            Browse = new XRelayCommand(delegate
            {
                FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
                {
                    SelectedPath = Location
                };
                if (!string.IsNullOrEmpty(folderBrowserDialog.ShowDialog().ToString()))
                {
                    Location = folderBrowserDialog.SelectedPath;
                }
            });
        }

        private void FindDefaultName()
        {
            int num = 1;
            while (Directory.Exists(Path.Combine(Location, "Program " + num)))
            {
                num++;
            }
            ProgramName = "Program " + num;
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }


    }
}
