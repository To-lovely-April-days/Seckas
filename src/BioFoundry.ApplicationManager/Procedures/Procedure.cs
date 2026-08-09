using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Engine;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using BioFoundry.Controls.Languages;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Serialization;
using ValidationError = BioFoundry.ApplicationManager.Validates.ValidationError;

namespace BioFoundry.ApplicationManager.Procedures
{
    [Serializable]
    public class Procedure : BindableBase, IDocument, IViewable, IValidatable, IDisposable
    {
        #region 属性字段
        private Dictionary<object, WorkFlowView> CachedViews = new Dictionary<object, WorkFlowView>();

        private bool _IsBookmarked;
        public bool IsBookmarked
        {
            get
            {
                return _IsBookmarked;
            }
            set
            {
                if (_IsBookmarked != value)
                {
                    _IsBookmarked = value; OnPropertyChanged();
                } 
            }
        }

        [XmlIgnore]
        public XRelayCommand Bookmark { get; private set; }

        private bool _PromptForSaveAfterRun;
        [XmlIgnore]
        public bool PromptForSaveAfterRun
        {
            get
            {
                return _PromptForSaveAfterRun;
            }
            set
            {
                if (_PromptForSaveAfterRun != value)
                {
                    _PromptForSaveAfterRun = value; OnPropertyChanged();
                }
            }
        }

        private ProgramManager _ProgramManager;
        [XmlIgnore]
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

        private bool _IsStartupProcedure;
        [XmlAttribute]
        public bool IsStartupProcedure
        {
            get
            {
                return _IsStartupProcedure;
            }
            set
            {
                if (_IsStartupProcedure != value)
                {
                    _IsStartupProcedure = value; OnPropertyChanged();
                }
            }
        }

        private string _FileName;
        [XmlAttribute]
        public string FileName
        {
            get
            {
                return _FileName;
            }
            set
            {
                if (_FileName != value)
                {
                   _FileName = value; OnPropertyChanged();
                    OnPropertyChanged("Title");
                    OnPropertyChanged("TreeView");
                    HasBeenModified = true;
                }
            }
        }

        private string _OldFileName;
        [XmlIgnore]
        public string OldFileName
        {
            get
            {
                return _OldFileName;
            }
            set
            {
                if (_OldFileName != value)
                {
                    _OldFileName = value; OnPropertyChanged();
                }
            }
        }

        private WorkFlow _WorkFlow;
        [XmlElement]
        public WorkFlow WorkFlow
        {
            get
            {
                return _WorkFlow;
            }
            set
            {
                if (_WorkFlow != value)
                {
                    if (_WorkFlow != null)
                    {
                        _WorkFlow.Changed -= WorkFlowPrivate_Changed;
                    }
                    _WorkFlow = value;
                    _WorkFlow.Changed += WorkFlowPrivate_Changed;
                }
            }
        }

        private ClipboardService _Clipboard;
        [XmlIgnore]
        public ClipboardService Clipboard
        {
            get
            {
                if (_Clipboard == null)
                {
                    _Clipboard = BootStrapper.GetInstance<ClipboardService>();
                }

                return _Clipboard;
            }
            set
            {
                if (_Clipboard != value)
                {
                    _Clipboard = value; OnPropertyChanged();
                }
            }
        }

        public string Title
        {
            get
            {
                if (!string.IsNullOrEmpty(FileName))
                {
                    return Path.GetFileNameWithoutExtension(FileName);
                }

                return "Untitled";
            }
        }

        private bool _IsActive;
        [XmlIgnore]
        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                if (_IsActive != value)
                {
                     _IsActive=value;OnPropertyChanged();
                    RaisePropertyChanged("TreeView");
                }
            }
        }

        [XmlAttribute]
        public string Id { get; set; }

        [XmlIgnore]
        public object TreeView => GetView(ViewContext.TreeView);

        private bool _HasBeenModified;
        public bool HasBeenModified
        {
            get
            {
                if (ProgramManager != null && ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsRunning)
                {
                    return PromptForSaveAfterRun;
                }

                return _HasBeenModified;
            }
            set
            {
                if (_HasBeenModified == value)
                {
                    return;
                }

                SetProperty(ref _HasBeenModified, value);
                Application.Current.Dispatcher.BeginInvoke((Action)delegate
                {
                    if (Application.Current.MainWindow != null)
                    {
                        Application.Current.MainWindow.Focus();
                        CommandManager.InvalidateRequerySuggested();
                    }
                });
            }
        }

        #endregion
       
        private void WorkFlowPrivate_Changed(object sender, EventArgs e)
        {
            HasBeenModified = true;
        }

        public IEnumerable<WorkFlowView> GetCachedViews()
        {
            return CachedViews.Values;
        }

        public object GetView(ViewContext viewContext)
        {
            return GetView(viewContext, null);
        }

        public object GetView(ViewContext viewContext, object cacheContext)
        {
            switch (viewContext)
            {
                case ViewContext.Control:
                    if (cacheContext == null)
                    {
                        return new WorkFlowView
                        {
                            DataContext = this
                        };
                    }

                    if (!CachedViews.ContainsKey(cacheContext))
                    {
                        WorkFlowView workFlowView = new WorkFlowView();
                        workFlowView.DataContext = this;
                        CachedViews.Add(cacheContext, workFlowView);
                    }

                    return CachedViews[cacheContext];
                case ViewContext.TreeView:
                    {
                        TextBlock textBlock3 = new TextBlock();
                        textBlock3.Text = Title;
                        if (IsStartupProcedure)
                        {
                            textBlock3.FontWeight = FontWeights.Bold;
                        }

                        if (IsActive)
                        {
                            textBlock3.Foreground = new SolidColorBrush(Colors.Green);
                        }

                        return textBlock3;
                    }
                case ViewContext.Icon:
                    return new Image
                    {
                        Margin = new Thickness(3.0),
                        Source = new BitmapImage(new Uri("../Images/procedure64.png"))
                    };
                case ViewContext.Title:
                    {
                        StackPanel obj = new StackPanel
                        {
                            Orientation = Orientation.Horizontal
                        };
                        Image element = new Image
                        {
                            Width = 16.0,
                            Height = 16.0,
                            Margin = new Thickness(3.0),
                            Source = new BitmapImage(new Uri("../Images/procedure24.png", UriKind.Relative))
                        };
                        obj.Children.Add(element);
                        TextBlock textBlock = new TextBlock
                        {
                            Text = Title,
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(0.0, 0.0, 3.0, 0.0)
                        };
                        textBlock.FontWeight = FontWeights.ExtraLight;
                        obj.Children.Add(textBlock);
                        TextBlock textBlock2 = new TextBlock
                        {
                            Text = " * ",
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                            Foreground = Brushes.White
                        };
                        textBlock2.SetBinding(binding: new Binding
                        {
                            Source = this,
                            Path = new PropertyPath("HasBeenModified"),
                            Converter = new BooleanToVisibilityConverter()
                        }, dp: UIElement.VisibilityProperty);
                        obj.Children.Add(textBlock2);
                        return obj;
                    }
                case ViewContext.Properties:
                    return "Procedure: " + Title + Environment.NewLine + Environment.NewLine + "Double click a procedure in the program explorer window to open it. To add commands, drag them onto the command palette.";
                default:
                    throw new ArgumentOutOfRangeException("viewContext");
            }
        }

        public Procedure()
        {
            Bookmark = new XRelayCommand(delegate
            {
                BootStrapper.GetInstance<DocumentManager>().Bookmark(this);
            });
            WorkFlow = new SequentialWorkflow();
            Id = Guid.NewGuid().ToString();
        }

        public static Procedure Create(string fileName, Program program, bool open = true)
        {
            fileName = program.RootFilePath + program.ProceduresFolder + fileName;
            if (!fileName.ToLower().EndsWith(".procedure"))
            {
                fileName += ".procedure";
            }

            Procedure procedure = new Procedure();
            procedure.FileName = Path.GetFileName(fileName);
            program.Procedures.Add(procedure);
            procedure.Save(program);
            if (open)
            {
                BootStrapper.GetInstance<DocumentManager>().OpenDocument(procedure);
                BootStrapper.GetInstance<SelectionManager>().Select(procedure, procedure);
            }

            program.HasBeenModified = true;
            Log.LogProgramChange("Created Procedure " + procedure.Title);
            procedure.OnLoaded();
            return procedure;
        }

        public void OnLoaded()
        {
            WorkFlow.GetChildrenRecursive().ForEach(delegate (WorkFlow c)
            {
                c.OnLoaded();
            });
        }

        public static Procedure Load(string fileName)
        {
            try
            {
                ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
                Procedure procedure = Serializer.DeserializeFromXmlFile<Procedure>(fileName, instance.CurrentProgram.KnownTypes);
                procedure.FileName = Path.GetFileName(fileName);
                procedure.OnLoaded();
                procedure.HasBeenModified = false;
                return procedure;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(LanguageManager.Instance.GetLangValue("Exception loading procedure") + fileName + "' Message: " + ex.Message);
                throw;
            }
        }

        public void Close(bool save)
        {
            if (save)
            {
                Save();
                return;
            }

            int index = ProgramManager.CurrentProgram.Procedures.IndexOf(this);
            ProgramManager.CurrentProgram.Procedures.Remove(this);
            string empty = string.Empty;
            empty = ((!string.IsNullOrEmpty(OldFileName)) ? (ProgramManager.CurrentProgram.RootFilePath + ProgramManager.CurrentProgram.ProceduresFolder + OldFileName) : (ProgramManager.CurrentProgram.RootFilePath + ProgramManager.CurrentProgram.ProceduresFolder + FileName));
            Procedure procedure = Load(empty);
            ProgramManager.CurrentProgram.Procedures.Insert(index, procedure);
            procedure.HasBeenModified = false;
        }

        public void Save()
        {
            Save(ProgramManager.CurrentProgram);
        }

        public void Save(Program program)
        {
            Serializer.SerializeToXmlFile(program.RootFilePath + program.ProceduresFolder + FileName, this, program.KnownTypes);
            OldFileName = null;
            HasBeenModified = false;
        }

        public void Rename(string newName)
        {
            string title = Title;
            _ = ProgramManager.CurrentProgram.RootFilePath + ProgramManager.CurrentProgram.ProceduresFolder + FileName;
            OldFileName = FileName;
            FileName = newName + ".procedure";
            _ = ProgramManager.CurrentProgram.RootFilePath + ProgramManager.CurrentProgram.ProceduresFolder + FileName;
            HasBeenModified = true;
            DocumentManager instance = BootStrapper.GetInstance<DocumentManager>();
            IDocument document = null;
            foreach (IDocument allOpenDocument in instance.AllOpenDocuments)
            {
                if (allOpenDocument is Procedure && allOpenDocument.Title == Title)
                {
                    document = allOpenDocument;
                }
            }

            if (document != null)
            {
                instance.CloseDocument(document);
                instance.OpenDocument(document);
            }

            foreach (Procedure procedure in ProgramManager.CurrentProgram.Procedures)
            {
                foreach (CallProcedureWorkflow item in (from w in procedure.WorkFlow.GetChildrenRecursive()
                                                        where w is CallProcedureWorkflow
                                                        select w).Cast<CallProcedureWorkflow>())
                {
                    if (item.ProcedureName == title)
                    {
                        item.ProcedureName = newName;
                    }
                }
            }

            foreach (WorkcellProcess assay in ProgramManager.CurrentProgram.Assays)
            {
                RenameWorkcellProcessesProcedureNames(assay.SubProcesses, newName);
            }
        }

        protected  void OnPropertyChanged([CallerMemberName]string propertyName="")
        {
            base.RaisePropertyChanged(propertyName);
            if (propertyName != "HasBeenModified" && propertyName != "IsActive" && propertyName != "TreeView")
            {
                HasBeenModified = true;
            }
        }


        public bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (Title == "Scheduler Trace")
            {
                return true;
            }

            SequentialWorkflow sequentialWorkflow = WorkFlow as SequentialWorkflow;
            if (sequentialWorkflow != null)
            {
                List<CallProcedureWorkflow> list = new List<CallProcedureWorkflow>();
                foreach (WorkFlow item in sequentialWorkflow.Sequence)
                {
                    if (item is CallProcedureWorkflow)
                    {
                        list.Add(item as CallProcedureWorkflow);
                    }
                }

                foreach (CallProcedureWorkflow wf in list)
                {
                    if (wf.ProcedureName == Title)
                    {
                        errors.Add(new ValidationError("A procedure cannot call itself.", this));
                        return false;
                    }

                    Procedure procedure = ProgramManager.CurrentProgram.Procedures.Where((Procedure p) => p.Title == wf.ProcedureName).FirstOrDefault();
                    if (procedure != null && procedure.IsStartupProcedure)
                    {
                        errors.Add(new ValidationError("A procedure cannot call the start procedure.", this));
                        return false;
                    }
                }
            }

            return WorkFlow.IsValid(program, errors);
        }

        public void RenameVariableReferences(string oldName, string newName)
        {
            WorkFlow.RenameVariableReferences(oldName, newName);
            foreach (WorkFlow item in WorkFlow.GetChildrenRecursive())
            {
                item.RenameVariableReferences(oldName, newName);
            }
        }

        public void SetPromptForSaveAfteRunToHasBeenModifiedPrivate()
        {
            PromptForSaveAfterRun = _HasBeenModified;
        }

        public void AddWorkflow(WorkFlow workflow)
        {
            (WorkFlow as SequentialWorkflow).Sequence.Add(workflow);
        }

        public void InsertWorkflow(int index, WorkFlow workflow)
        {
            (WorkFlow as SequentialWorkflow).Sequence.Insert(index, workflow);
        }

        public override string ToString()
        {
            return Title;
        }

        public void Dispose()
        {
            _WorkFlow.Changed -= WorkFlowPrivate_Changed;
        }

        private void RenameWorkcellProcessesProcedureNames(ObservableCollection<Process> process, string newName)
        {
            process?.ForEach(delegate (Process p)
            {
                if (p is WorkflowProcess)
                {
                    WorkflowProcess proc = p as WorkflowProcess;
                    if (proc.Type == WorkflowProcessType.Procedure && !string.IsNullOrEmpty(proc.ItemName) && !ProgramManager.CurrentProgram.Procedures.Any((Procedure x) => x.Title == proc.ItemName))
                    {
                        proc.ItemName = newName;
                    }
                }

                RenameWorkcellProcessesProcedureNames(p.SubProcesses, newName);
            });
        }
    }
}
