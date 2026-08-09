using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Prism.Commands;
using System.Windows.Forms;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class FolderLoopWorkflow : WorkFlow, ISelectable, IViewable, IWorkFlowLoop
    {
        private ObservableCollection<string> FileTypesPrivate;

        private bool WatcherIsInitialized;

        internal const string CommaSeparatedFileName = "CSV Files (*.csv)";

        internal const string TabDelimitedFileName = "Tab Delimited Files (*.txt)";

        internal const string ExcelFileName = "Excel Files (*.xls, *.xlsx)";

        internal const string AllFilesName = "All Files (*.*)";

        internal const string UseCurrentFiles = "Loop Through Curent Files";

        internal const string WaitForFiles = "Process New Files";

        private ObservableCollection<string> OperationOptionsPrivate;

        private string SelectedOperationPrivate;

        private string FilterPrivate;

        private SequentialWorkflow SequencePrivate;

        private string FolderPrivate;

        private bool IncludeSubDirectoriesPrivate;

        private bool IsSelectedPrivate;

        private int FileIndex;

        private ConcurrentQueue<FileInfo> Files;

        private string SelectedVariableNamePrivate;

        private VariableBase SelectedVariablePrivate;

        [XmlIgnore]
        public ObservableCollection<string> FileTypes
        {
            get
            {
                return FileTypesPrivate;
            }
            set
            {
                if (FileTypesPrivate != value)
                {
                    FileTypesPrivate = value;
                    OnPropertyChanged("FileTypes");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> OperationOptions
        {
            get
            {
                return OperationOptionsPrivate;
            }
            set
            {
                if (OperationOptionsPrivate != value)
                {
                    OperationOptionsPrivate = value;
                    OnPropertyChanged("OperationOptions");
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlAttribute]
        public string SelectedOperation
        {
            get
            {
                return SelectedOperationPrivate;
            }
            set
            {
                if (SelectedOperationPrivate != value)
                {
                    SelectedOperationPrivate = value;
                    OnPropertyChanged("SelectedOperation");
                    if (SelectedOperation == "Loop Through Curent Files")
                    {
                        base.Info = "This loops through each file in the selected folder. The file's path will be loaded into the selected variable so that operations can be performed on the files. You can specify whether or not files in the sub-folders (Sub-Directories) are included. An End Loop command can be used to leave the loop before all the files are processed.";
                    }
                    else if (SelectedOperation == "Process New Files")
                    {
                        base.Info = "This waits for new files to be added to the selected folder, and will process each new file until an End Loop command is encountered or the program is ended. The file's path will be loaded into the selected variable so that operations can be performed on the files.";
                    }
                    else
                    {
                        base.Info = string.Empty;
                    }
                }
            }
        }

        [XmlIgnore]
        public FileSystemWatcher FolderWatcher { get; set; }

        [XmlAttribute]
        public string Filter
        {
            get
            {
                return FilterPrivate;
            }
            set
            {
                if (FilterPrivate != value)
                {
                    FilterPrivate = value;
                    OnPropertyChanged("Filter");
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlElement]
        public SequentialWorkflow Sequence
        {
            get
            {
                return SequencePrivate;
            }
            set
            {
                SequencePrivate = value;
                InitializeSequence();
            }
        }

        [XmlIgnore]
        public ObservableCollection<string> StringVariables { get; private set; }

        [XmlAttribute]
        public string Folder
        {
            get
            {
                return FolderPrivate;
            }
            set
            {
                if (FolderPrivate != value)
                {
                    FolderPrivate = value;
                    OnPropertyChanged("Folder");
                    OnPropertyChanged("Description");
                }
            }
        }

        [XmlAttribute]
        public SearchOption DirectorySearchOption { get; set; }

        [XmlAttribute]
        public bool IncludeSubDirectories
        {
            get
            {
                return IncludeSubDirectoriesPrivate;
            }
            set
            {
                if (IncludeSubDirectoriesPrivate != value)
                {
                    IncludeSubDirectoriesPrivate = value;
                    OnPropertyChanged("IncludeSubDirectories");
                    OnPropertyChanged("Description");
                    if (IncludeSubDirectories)
                    {
                        DirectorySearchOption = SearchOption.AllDirectories;
                    }
                    else
                    {
                        DirectorySearchOption = SearchOption.TopDirectoryOnly;
                    }
                }
            }
        }

        [XmlIgnore]
        public bool IsSelected
        {
            get
            {
                return IsSelectedPrivate;
            }
            set
            {
                if (IsSelectedPrivate != value)
                {
                    IsSelectedPrivate = value;
                    OnPropertyChanged("IsSelected");
                }
            }
        }

        [XmlAttribute]
        public string SelectedVariableName
        {
            get
            {
                return SelectedVariableNamePrivate;
            }
            set
            {
                if (SelectedVariableNamePrivate != value)
                {
                    SelectedVariableNamePrivate = value;
                    OnPropertyChanged("SelectedVariableName");
                    OnPropertyChanged("Description");
                    SelectedVariable = Variables.FirstOrDefault((VariableBase v) => v.InsertionName == SelectedVariableName);
                }
            }
        }

        [XmlIgnore]
        public VariableBase SelectedVariable
        {
            get
            {
                return SelectedVariablePrivate;
            }
            set
            {
                if (SelectedVariablePrivate != value)
                {
                    SelectedVariablePrivate = value;
                    OnPropertyChanged("SelectedVariable");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<VariableBase> Variables => base.ProgramManager.CurrentProgram.Variables;

        [XmlIgnore]
        public XRelayCommand BrowseFolder { get; private set; }

        public FolderLoopWorkflow()
        {
            ImageLocation = "/BioFoundry.ApplicationManager;component/Images/FolderLoop.png";
            Name = "Folder Loop";
            Sequence = new SequentialWorkflow();
            Sequence.Parent = this;
            PaletteIndex = 9.1;
            SelectedOperation = "Loop Through Curent Files";
            OperationOptions = new ObservableCollection<string> { "Loop Through Curent Files", "Process New Files" };
            FileTypes = new ObservableCollection<string> { "*.*", "*.csv", "*.xls*", "*.txt" };
            StringVariables = new ObservableCollection<string>();
            BrowseFolder = new XRelayCommand(delegate
            {
                FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    Folder = folderBrowserDialog.SelectedPath;
                }
            });
        }

        private void InitializeSequence()
        {
            OnPropertyChanged("Sequence");
            Sequence.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
            {
                OnPropertyChanged("Sequence." + e.PropertyName);
            } !;
            Sequence.Changed += delegate
            {
                OnChanged();
            };
            Sequence.Parent = this;
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            string text = Variable.ReplaceVariablesInText(Folder, engine.Parameters.Variables);
            if (!Directory.Exists(text))
            {
                throw new InvalidOperationException("Folder not found: " + text);
            }
            if (SelectedOperation == "Process New Files")
            {
                if (!WatcherIsInitialized || Files == null)
                {
                    try
                    {
                        new DirectoryInfo(text);
                        Files = new ConcurrentQueue<FileInfo>();
                        FolderWatcher = new FileSystemWatcher(text, Filter);
                        FolderWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.LastAccess;
                        FolderWatcher.Created += OnCreated;
                        FolderWatcher.EnableRaisingEvents = true;
                        WatcherIsInitialized = true;
                        Log.WriteLine(EventType.Trace, this, "File Loop: Watching folder for files added in " + text);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Could not read contents of folder") + text + LanguageManager.Instance.GetLangValue("because of the follow error:") + ex.Message);
                    }
                }
                if (Files.Count > 0 && Files.TryDequeue(out var result))
                {
                    Log.WriteLine(EventType.Trace, this, "Processing new file: " + result.FullName);
                    SelectedVariable.BaseValue = result.FullName;
                    Sequence.Initialize();
                    engine.Push(Sequence);
                }
                Thread.Sleep(100);
                return true;
            }
            if (Files == null)
            {
                try
                {
                    Files = new ConcurrentQueue<FileInfo>();
                    FileInfo[] files = new DirectoryInfo(text).GetFiles(Filter, DirectorySearchOption);
                    foreach (FileInfo item in files)
                    {
                        Files.Enqueue(item);
                    }
                    Log.WriteLine(EventType.Trace, this, "Folder Scanned: " + text);
                    Log.WriteLine(EventType.Trace, this, "Folder contains " + Files.Count + " files of the specified type.");
                    FileIndex = 1;
                }
                catch (Exception ex2)
                {
                    throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Could not read contents of folder") + text + LanguageManager.Instance.GetLangValue("because of the follow error:") + ex2.Message);
                }
            }
            if (Files.Count > 0)
            {
                if (Files.TryDequeue(out var result2))
                {
                    SelectedVariable.BaseValue = result2.FullName;
                    Log.WriteLine(EventType.Trace, this, "File " + FileIndex + " of " + (FileIndex + Files.Count) + " = : " + result2.Name + " -> " + SelectedVariable.Name);
                    FileIndex++;
                    Sequence.Initialize();
                    engine.Push(Sequence);
                }
                return true;
            }
            if (Files.Count <= 0)
            {
                FileIndex = 0;
                Log.WriteLine(EventType.Operation, this, "Folder Loop - end of file list.");
                return false;
            }
            return true;
        }

        public override bool StepBack(WorkFlowEngine engine)
        {
            while (Files.Count > 0)
            {
                Files.TryDequeue(out var _);
            }
            FileIndex = 0;
            return false;
        }

        private void OnCreated(object source, FileSystemEventArgs e)
        {
            Files.Enqueue(new FileInfo(e.FullPath));
        }

        private void AddFiles(string path)
        {
            Files.Enqueue(new FileInfo(path));
        }

        public override void RenameVariableReferences(string oldName, string newName)
        {
            base.RenameVariableReferences(oldName, newName);
            Folder = Folder.Replace("{" + oldName + "}", "{" + newName + "}");
        }

        public override string ToString()
        {
            return "Folder = " + Folder + ", Variable = " + SelectedVariableName;
        }

        public object GetView(ViewContext context)
        {
            if (context == ViewContext.Properties)
            {
                UpdateStringVariables();
                Variables.CollectionChanged -= Variables_CollectionChanged !;
                Variables.CollectionChanged += Variables_CollectionChanged !;
                FolderLoopPropertiesView propertiesView = new FolderLoopPropertiesView
                {
                    DataContext = this
                };
                AdvancedCommandPropertiesView advancedPropertiesView = new AdvancedCommandPropertiesView
                {
                    DataContext = this
                };
                return new WorkFlowPropertiesTabControlView(propertiesView, advancedPropertiesView, null, this);
            }
            return ToString();
        }

        private void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            System.Windows.Application.Current.Dispatcher.BeginInvoke((Action)delegate
            {
                UpdateStringVariables();
            });
        }

        private void UpdateStringVariables()
        {
            string folder = Folder;
            string selectedVariableName = SelectedVariableName;
            StringVariables.Clear();
            foreach (string item in from v in Variables
                                    where v is StringVariable
                                    orderby v.Name
                                    select "{" + v.Name + "}")
            {
                StringVariables.Add(item);
            }
            Folder = folder;
            if (StringVariables.Contains(selectedVariableName))
            {
                SelectedVariableName = selectedVariableName;
            }
            else
            {
                SelectedVariableName = string.Empty;
            }
        }

        public override WorkFlow Create()
        {
            return new FolderLoopWorkflow();
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (IsDisabled)
            {
                return true;
            }
            bool flag = true;
            if (string.IsNullOrWhiteSpace(Folder))
            {
                errors.Add(new ValidationError("The Folder parameter must be set to the path of a folder (ex: c:\\somefolder\\) or to a text variable containing a folder path.", this));
                flag = false;
            }
            else
            {
                string errorMessage = string.Empty;
                if (!program.Parameters.IfTextIsVariableIsItValid(Folder, typeof(StringVariable), out errorMessage))
                {
                    errors.Add(new ValidationError("Format is invalid - a variable by the name of " + Folder + " could not be found. " + errorMessage, this));
                    flag = false;
                }
            }
            if (SelectedVariable == null)
            {
                flag = false;
                errors.Add(new ValidationError("A variable must be selected to hold file names.", this));
            }
            if (Filter == null)
            {
                flag = false;
                errors.Add(new ValidationError("A filter must be selected or input to apply to file names.", this));
            }
            return flag & Sequence.IsValid(program, errors);
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return Sequence.Sequence;
        }

        protected override void OnPropertyChanged(string propertyName)
        {
            base.OnPropertyChanged(propertyName);
        }

        public override void Initialize()
        {
            base.Initialize();
            Files = null;
            if (FolderWatcher != null)
            {
                FolderWatcher.EnableRaisingEvents = false;
                FolderWatcher.Created -= OnCreated;
                FolderWatcher = null;
            }
            WatcherIsInitialized = false;
        }

        public override bool ContainsText(string text)
        {
            if (!base.ContainsText(text))
            {
                return Folder.ContainsAnyCase(text);
            }
            return true;
        }
    }
}
