using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Validates;
using System.Windows;
using Prism.Commands;
using BioFoundry.ApplicationManager.Loggers;
using System.IO;
using Microsoft.Win32;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class FileLoopWorkflow : WorkFlow, ISelectable, IViewable, IWorkFlowLoop
    {
        private ObservableCollection<string> FileTypesPrivate;

        internal const string CommaSeparatedFileName = "Comma Separated Values";

        internal const string TabDelimitedFileName = "Tab Delimited Values";

        internal const string ExcelFileName = "Excel Files (*.xls, *.xlsx)";

        private bool SkipHeaderRowPrivate = true;

        private string FileTypePrivate;

        private bool LoopOverSheetsPrivate;

        [XmlAttribute]
        public string SheetVariableName;

        private string Filter;

        private SequentialWorkflow SequencePrivate;

        private string FileNamePrivate;

        private bool IsSelectedPrivate;

        private int LineIndex;

        private List<string> Lines;

        private List<string> SheetNameForLine;

        private bool FileContainsColumnHeadersPrivate;

        private bool ErrorIfFileContainsNoDataPrivate;

        private ObservableCollection<ColumnAssignment> ColumnAssignmentsPrivate;

        private ColumnSeperator ColumnSeperatorPrivate = ColumnSeperator.Comma;

        private int SelectedColumnPrivate = 1;

        private VariableBase SelectedVariablePrivate;

        private ColumnAssignment SelectedAssignmentPrivate;

        private new ProgramManager ProgramManager;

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

        [XmlAttribute]
        public bool SkipHeaderRow
        {
            get
            {
                return SkipHeaderRowPrivate;
            }
            set
            {
                if (SkipHeaderRowPrivate != value)
                {
                    SkipHeaderRowPrivate = value;
                    OnPropertyChanged("SkipHeaderRow");
                }
            }
        }

        [XmlAttribute]
        public string FileType
        {
            get
            {
                return FileTypePrivate;
            }
            set
            {
                if (FileTypePrivate != value)
                {
                    FileTypePrivate = value;
                    if (FileTypePrivate == "Comma Separated Values")
                    {
                        Filter = "CSV Files (*.csv)|*.csv|All Files|*.*";
                        ColumnSeperator = ColumnSeperator.Comma;
                    }
                    else if (FileTypePrivate == "Tab Delimited Values")
                    {
                        Filter = "Text Files (*.txt)|*.txt|All Files|*.*";
                        ColumnSeperator = ColumnSeperator.Tab;
                    }
                    else if (FileTypePrivate == "Excel Files (*.xls, *.xlsx)")
                    {
                        Filter = "Excel Files (*.xls*)|*.xls*";
                        ColumnSeperator = ColumnSeperator.Comma;
                    }
                    OnPropertyChanged("FileType");
                    OnPropertyChanged("IsExcelFile");
                }
            }
        }

        [XmlIgnore]
        public bool IsExcelFile => FileType == "Excel Files (*.xls, *.xlsx)";

        [XmlAttribute]
        public bool LoopOverSheets
        {
            get
            {
                return LoopOverSheetsPrivate;
            }
            set
            {
                if (LoopOverSheetsPrivate != value)
                {
                    LoopOverSheetsPrivate = value;
                    OnPropertyChanged("LoopOverSheets");
                }
            }
        }

        public VariableBase SheetVariable
        {
            get
            {
                if (!string.IsNullOrEmpty(SheetVariableName))
                {
                    return Variables.FirstOrDefault((VariableBase v) => v.Name == SheetVariableName);
                }
                return null;
            }
            set
            {
                if (value == null || SheetVariableName != value.Name)
                {
                    SheetVariableName = value?.Name;
                    OnPropertyChanged("SheetVariable");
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
        public string FileName
        {
            get
            {
                return FileNamePrivate;
            }
            set
            {
                if (FileNamePrivate != value)
                {
                    FileNamePrivate = value;
                    OnPropertyChanged("FileName");
                    OnPropertyChanged("Description");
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
        public bool FileContainsColumnHeaders
        {
            get
            {
                return FileContainsColumnHeadersPrivate;
            }
            set
            {
                if (FileContainsColumnHeadersPrivate != value)
                {
                    FileContainsColumnHeadersPrivate = value;
                    OnPropertyChanged("FileContainsColumnHeaders");
                }
            }
        }

        [XmlAttribute]
        public bool ErrorIfFileContainsNoData
        {
            get
            {
                return ErrorIfFileContainsNoDataPrivate;
            }
            set
            {
                if (ErrorIfFileContainsNoDataPrivate != value)
                {
                    ErrorIfFileContainsNoDataPrivate = value;
                    OnPropertyChanged("ErrorIfFileContainsNoData");
                }
            }
        }

        [XmlArray]
        public ObservableCollection<ColumnAssignment> ColumnAssignments
        {
            get
            {
                return ColumnAssignmentsPrivate;
            }
            set
            {
                if (ColumnAssignmentsPrivate != value)
                {
                    ColumnAssignmentsPrivate = value;
                    OnPropertyChanged("ColumnAssignments");
                }
            }
        }

        [XmlAttribute]
        public ColumnSeperator ColumnSeperator
        {
            get
            {
                return ColumnSeperatorPrivate;
            }
            set
            {
                if (ColumnSeperatorPrivate != value)
                {
                    ColumnSeperatorPrivate = value;
                    OnPropertyChanged("ColumnSeperator");
                }
            }
        }

        [XmlIgnore]
        public List<ColumnSeperator> ColumnSeperators => new List<ColumnSeperator>
        {
            ColumnSeperator.Comma,
            ColumnSeperator.Tab
        };

        [XmlIgnore]
        public int SelectedColumn
        {
            get
            {
                return SelectedColumnPrivate;
            }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("Value must be > 0");
                }
                if (SelectedColumnPrivate != value)
                {
                    SelectedColumnPrivate = value;
                    OnPropertyChanged("SelectedColumn");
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
        public ColumnAssignment SelectedAssignment
        {
            get
            {
                return SelectedAssignmentPrivate;
            }
            set
            {
                if (SelectedAssignmentPrivate != value)
                {
                    SelectedAssignmentPrivate = value;
                    OnPropertyChanged("SelectedAssignment");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<VariableBase> Variables
        {
            get
            {
                if (ProgramManager == null)
                {
                    ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManager.CurrentProgram.Variables;
            }
        }

        [XmlIgnore]
        public new XRelayCommand Delete { get; private set; }

        [XmlIgnore]
        public XRelayCommand Add { get; private set; }

        [XmlIgnore]
        public XRelayCommand Browse { get; private set; }

        public FileLoopWorkflow()
        {
            ImageLocation = "/BioFoundry.ApplicationManager;component/Images/FileLoop64.png";
            Name = "Data File Loop";
            Sequence = new SequentialWorkflow();
            Sequence.Parent = this;
            PaletteIndex = 9.0;
            base.Info = "This command loops once for each line in the selected file. Assign variables to each column of data in the file. During each loop, these variables can be referenced to access all the data from a row of the file. If the first column contains headers instead of data, use the checkbox to exclude it.";
            FileTypes = new ObservableCollection<string> { "Comma Separated Values", "Tab Delimited Values", "Excel Files (*.xls, *.xlsx)" };
            ColumnAssignments = new ObservableCollection<ColumnAssignment>();
            StringVariables = new ObservableCollection<string>();
            Add = new XRelayCommand(delegate
            {
                ColumnAssignments.Add(new ColumnAssignment
                {
                    Column = SelectedColumn,
                    Variable = SelectedVariable.Name
                });
                SelectedColumn++;
            }, () => SelectedVariable != null);

            Delete = new XRelayCommand(delegate
            {
                if (SelectedAssignment != null)
                {
                    ColumnAssignments.Remove(SelectedAssignment);
                }
            }, () => SelectedAssignment != null);

            Browse = new XRelayCommand(delegate
            {
                try
                {
                    OpenFileDialog openFileDialog = new OpenFileDialog
                    {
                        Filter = Filter
                    };
                    bool? flag = openFileDialog.ShowDialog();
                    if (flag.HasValue && flag.Value)
                    {
                        FileName = openFileDialog.FileName;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Error: " + ex.Message);
                }
            });
        }

        private void InitializeSequence()
        {
            OnPropertyChanged("Sequence");
            Sequence.PropertyChanged += delegate (object s, PropertyChangedEventArgs e)
            {
                OnPropertyChanged("Sequence." + e.PropertyName);
            };
            Sequence.Changed += delegate
            {
                OnChanged();
            };
            Sequence.Parent = this;
        }

        public override void Initialize()
        {
            LineIndex = 0;
            base.Initialize();
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            string text = Variable.ReplaceVariablesInText(FileName, engine.Parameters.Variables);
            if (FileType == "Excel Files (*.xls, *.xlsx)")
            {
                if (LineIndex == 0 || Lines == null)
                {
                    Log.WriteLine(EventType.Trace, this, "Executing File Loop. Reading Excel file: " + text);
                    ExcelFileProcessor excelFileProcessor = new ExcelFileProcessor();
                    SheetNameForLine = new List<string>();
                    if (!LoopOverSheets)
                    {
                        Lines = excelFileProcessor.ReadExcelFile(text, ',').ToList();
                        if (SkipHeaderRow)
                        {
                            Lines.RemoveAt(0);
                        }
                    }
                    else
                    {
                        Lines = excelFileProcessor.ReadExcelFileAllSheets(text, ',', SheetNameForLine, SkipHeaderRow).ToList();
                    }
                    Log.WriteLine(EventType.Trace, this, "File contains " + Lines.Count + " rows of data.");
                }
            }
            else
            {
                if (!File.Exists(text))
                {
                    throw new InvalidOperationException("File not found: " + text);
                }
                if (LineIndex == 0 || Lines == null)
                {
                    try
                    {
                        string[] array = File.ReadAllLines(text);
                        int num = (SkipHeaderRow ? 1 : 0);
                        if (array.Length <= num)
                        {
                            num = 0;
                        }
                        Lines = (from l in array.Skip(num)
                                 where !string.IsNullOrWhiteSpace(l)
                                 select l).ToList();
                        Log.WriteLine(EventType.Trace, this, "Reading file: " + text);
                        if (ErrorIfFileContainsNoData && array.Length < 1)
                        {
                            throw new InvalidOperationException("File contains no data: " + text);
                        }
                        Log.WriteLine(EventType.Trace, this, "File contains " + Lines.Count + " rows of data.");
                        LineIndex = 0;
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("Could not read file") + text + LanguageManager.Instance.GetLangValue("because of the follow error:") + ex.Message);
                    }
                }
            }
            bool flag = LineIndex < Lines.Count;
            if (flag)
            {
                if (IsExcelFile && LoopOverSheets)
                {
                    string text2 = SheetNameForLine[LineIndex];
                    if (SheetVariable != null)
                    {
                        SheetVariable.BaseValue = text2;
                        Log.WriteLine(EventType.Operation, this, "File Loop - assigning variables from " + (LineIndex + 1) + " of " + Lines.Count + " data rows. Sheet = " + text2);
                    }
                }
                else
                {
                    Log.WriteLine(EventType.Operation, this, "File Loop - assigning variables from " + (LineIndex + 1) + " of " + Lines.Count + " data rows.");
                }
                AssignColumns(Lines[LineIndex], engine.Parameters);
                LineIndex++;
                Sequence.Initialize();
                engine.Push(Sequence);
            }
            else
            {
                LineIndex = 0;
                Log.WriteLine(EventType.Operation, this, "File Loop - end of data file.");
            }
            return flag;
        }

        public override bool StepBack(WorkFlowEngine engine)
        {
            LineIndex = 0;
            return false;
        }

        private void AssignColumns(string line, Parameters parameters)
        {
            int num = ColumnAssignments.Max((ColumnAssignment c) => c.Column);
            char c2 = ((ColumnSeperator == ColumnSeperator.Tab) ? '\t' : ',');
            string[] array = line.Split(c2);
            if (array.Length < num)
            {
                throw new InvalidOperationException("There are not enough columns in line.");
            }
            string text = string.Empty;
            foreach (ColumnAssignment columnAssignment in ColumnAssignments)
            {
                VariableBase variableBase = parameters.Get(columnAssignment.Variable);
                variableBase.BaseValue = array[columnAssignment.Column - 1];
                if (ProgramManager == null)
                {
                    ProgramManager = BootStrapper.GetInstance<ProgramManager>();
                }
                ObservableCollection<ValidationError> observableCollection = new ObservableCollection<ValidationError>();
                if (!variableBase.IsValid(ProgramManager.CurrentProgram, observableCollection, null))
                {
                    text = text + "Invalid assignment to " + columnAssignment.Variable + " from column " + columnAssignment.Column + ". " + string.Join(", ", observableCollection.Select((ValidationError e) => e.Message)) + Environment.NewLine;
                }
            }
            if (!string.IsNullOrEmpty(text))
            {
                throw new InvalidOperationException(text);
            }
        }

        public override string ToString()
        {
            return "File = " + FileName;
        }

        public object GetView(ViewContext context)
        {
            if (context == ViewContext.Properties)
            {
                UpdateStringVariables();
                Variables.CollectionChanged -= Variables_CollectionChanged;
                Variables.CollectionChanged += Variables_CollectionChanged;
                FileEvaluationPropertiesView propertiesView = new FileEvaluationPropertiesView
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
            Application.Current.Dispatcher.BeginInvoke((Action)delegate
            {
                UpdateStringVariables();
            });
        }

        private void UpdateStringVariables()
        {
            string fileName = FileName;
            StringVariables.Clear();
            foreach (string item in from v in Variables
                                    where v is StringVariable
                                    orderby v.Name
                                    select "{" + v.Name + "}")
            {
                StringVariables.Add(item);
            }
            FileName = fileName;
        }

        public override WorkFlow Create()
        {
            return new FileLoopWorkflow();
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (IsDisabled)
            {
                return true;
            }
            bool flag = true;
            if (ColumnAssignments.Count < 1)
            {
                errors.Add(new ValidationError("At least one Column Assignment is required. Set the column number and the variable the data will be assigned to and click 'Add'.", this));
                flag = false;
            }
            foreach (ColumnAssignment c in ColumnAssignments)
            {
                if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == c.Variable))
                {
                    errors.Add(new ValidationError("Column " + c.Column + " is assigned to a non-existent variable. Name: " + c.Variable, this));
                    flag = false;
                }
            }
            if (string.IsNullOrWhiteSpace(FileName))
            {
                errors.Add(new ValidationError("The File parameter must be set to the path of a file (ex: c:\\somefolder\\somefile.txt) or to a text variable containing a file path.", this));
                flag = false;
            }
            if (string.IsNullOrWhiteSpace(FileType))
            {
                errors.Add(new ValidationError("The file seperator/type must be selected. It need not necessarily match the type, but must match the seperator.", this));
                flag = false;
            }
            return flag & Sequence.IsValid(program, errors);
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return Sequence.Sequence;
        }

        public override void RenameVariableReferences(string oldName, string newName)
        {
            base.RenameVariableReferences(oldName, newName);
            FileName = FileName.Replace("{" + oldName + "}", "{" + newName + "}");
            foreach (ColumnAssignment columnAssignment in ColumnAssignments)
            {
                columnAssignment.Variable = columnAssignment.Variable.Replace(oldName, newName);
            }
        }

        protected override void OnPropertyChanged(string propertyName)
        {
            base.OnPropertyChanged(propertyName);
            if (Add != null)
            {
                Action action = delegate
                {
                    Add.RaiseCanExecuteChanged();
                    Delete.RaiseCanExecuteChanged();
                    Browse.RaiseCanExecuteChanged();
                };
                if (Application.Current.Dispatcher.CheckAccess())
                {
                    action();
                }
                else
                {
                    Application.Current.Dispatcher.Invoke(action);
                }
            }
        }

        public override bool ContainsText(string text)
        {
            if (!base.ContainsText(text) && !ColumnAssignments.Any((ColumnAssignment c) => c.Variable.ContainsAnyCase(text)))
            {
                return FileName.ContainsAnyCase(text);
            }
            return true;
        }
    }
}
