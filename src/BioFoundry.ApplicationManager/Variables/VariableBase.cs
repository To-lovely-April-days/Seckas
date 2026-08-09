using BioFoundry.ApplicationManager.Collections;
using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Loggers;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Programes;
using BioFoundry.ApplicationManager.Services;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Base.Common;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Variables
{
    [XmlRoot]
    [XmlInclude(typeof(NumberVariable))]
    [XmlInclude(typeof(StringVariable))]
    [XmlInclude(typeof(BooleanVariable))]
    public class VariableBase : INotifyPropertyChanged, IValidatable, IDataErrorInfo, IDisposable
    {
        public class CreatedAndContextOverride
        {
            public string ContextInfo { get; set; }

            public CreatedByEnum CreatedBy { get; set; }
        }

        public enum CreatedByEnum
        {
            Unknown,
            Instrument,
            Process,
            Script,
            BioFoundry,
            User
        }
        
        #region 属性字段
        public static bool _deserializationInProgress = false;
        private static bool _applyCreatedByReflectionBestGuess = true;
        public const string GlobalVariablePersistTableName = "Sync_Variables";
        private const string BioFoundry_CONTEXT = "BioFoundry";
        private const bool TRACE_REFLECTION = false;
        private const bool _backgroundIsColored = false;
        public const string TAG_COLOR_CODE = "#";
        protected string BackupBaseValue;

        private static readonly Dictionary<string, CreatedByEnum> _createdByNameMatch = new Dictionary<string, CreatedByEnum>
        {
            {
                "ImportSatisfied",
                CreatedByEnum.Unknown
            },
            {
                "CreateInstance/ReflectionComposablePart",
                CreatedByEnum.Unknown
            },
            {
                "NewProgram",
                CreatedByEnum.BioFoundry
            },
            {
                "Read",
                CreatedByEnum.Unknown
            },
            {
                "OnInstrumentAddedToProgram",
                CreatedByEnum.Instrument
            },
            {
                "OnBeginProgramUpdate",
                CreatedByEnum.Process
            },
            {
                "CreateDefaultVariables",
                CreatedByEnum.BioFoundry
            },
            {
                "BuildVariables",
                CreatedByEnum.Instrument
            },
            {
                "CreateVariable",
                CreatedByEnum.User
            },
            {
                "CreateNewInstance/Instrument",
                CreatedByEnum.Instrument
            },
            {
                "OnAddOrRemoveInstrument",
                CreatedByEnum.BioFoundry
            },
            {
                "CreateNewInstance/InstrumentProcess",
                CreatedByEnum.Process
            },
            {
                "CreateNewInstance/InstrumentCommand",
                CreatedByEnum.Instrument
            },
            {
                "CreateNewInstance/Command",
                CreatedByEnum.Process
            },
            {
                "Clone",
                CreatedByEnum.Unknown
            },
            {
                "Operate",
                CreatedByEnum.Unknown
            },
            {
                "Current Run ID",
                CreatedByEnum.BioFoundry
            }
        };
        public static readonly Dictionary<CreatedByEnum, string> BackgroundColors = new Dictionary<CreatedByEnum, string>
        {
            {
                CreatedByEnum.Unknown,
                "Gray"
            },
            {
                CreatedByEnum.Instrument,
                "White"
            },
            {
                CreatedByEnum.Process,
                "SlateGray"
            },
            {
                CreatedByEnum.Script,
                "DimGray"
            },
            {
                CreatedByEnum.BioFoundry,
                "LightGray"
            },
            {
                CreatedByEnum.User,
                "DarkGray"
            }
        };
        public static readonly Dictionary<CreatedByEnum, string> ForegroundColors = new Dictionary<CreatedByEnum, string>
        {
            {
                CreatedByEnum.Unknown,
                "DarkGray"
            },
            {
                CreatedByEnum.Instrument,
                "DarkBlue"
            },
            {
                CreatedByEnum.Process,
                "DarkGreen"
            },
            {
                CreatedByEnum.Script,
                "DarkRed"
            },
            {
                CreatedByEnum.BioFoundry,
                "DarkOrange"
            },
            {
                CreatedByEnum.User,
                "DarkMagenta"
            }
        };
        public static readonly Dictionary<string, CreatedAndContextOverride> CreatedByOverride = new Dictionary<string, CreatedAndContextOverride> {
        {
            "Current Labware",
            new CreatedAndContextOverride
            {
                ContextInfo = "BioFoundry",
                CreatedBy = CreatedByEnum.BioFoundry
            }
        } };


        private bool _SkipValidation;
        public bool SkipValidation
        {
            get
            {
                return _SkipValidation;
            }
            set
            {
                if(_SkipValidation !=value)
                {
                    _SkipValidation=value;OnPropertyChanged();
                } 
            }
        }

        [XmlIgnore]
        public VariableContext Context { get; set; }

        [XmlIgnore]
        public List<Evaluator> ValidOperators { get; private set; }

        [XmlIgnore]
        public List<Operator> ValidOperations { get; private set; }

        [XmlAttribute]
        public VariableType Type { get; set; }

        private string _Name;
        [XmlAttribute]
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (_Name != value)
                {
                    _Name = value; OnPropertyChanged();
                }
            }
        }

        [XmlIgnore]
        public string InsertionName => "{" + Name + "}";

        private string _OutputMappedToGlobalVariable;
        [XmlAttribute]
        public string OutputMappedToGlobalVariable
        {
            get
            {
                return _OutputMappedToGlobalVariable;
            }
            set
            {
                if (!Program.InvalidateVariableChangeRequest && _OutputMappedToGlobalVariable != value && value != null)
                {
                    string outputMappedToGlobalVariablePrivate = _OutputMappedToGlobalVariable;
                    _OutputMappedToGlobalVariable=value; 
                    LogChange("Output - " + Name, outputMappedToGlobalVariablePrivate, value);
                    if (!string.IsNullOrWhiteSpace(outputMappedToGlobalVariablePrivate) && string.IsNullOrWhiteSpace(value))
                    {
                        LogOutputVariableChange(outputMappedToGlobalVariablePrivate, value);
                    }
                    OnPropertyChanged();
                }
            }
        }

        private string _InitialValue;
        [XmlAttribute]
        public virtual string InitialValue
        {
            get
            {
                return _InitialValue;
            }
            set
            {
                if (_InitialValue != value)
                {
                    LogChange("Initial Value", _InitialValue, value);
                   _InitialValue = value;OnPropertyChanged();
                }
            }
        }

        [XmlAttribute]
        public bool NotUserChangable { get; set; }

        private bool _SyncWithDataTable;
        [XmlAttribute]
        public bool SyncWithDataTable
        {
            get
            {
                return _SyncWithDataTable;
            }
            set
            {
                if (_SyncWithDataTable != value)
                {
                    _SyncWithDataTable = value; OnPropertyChanged();
                }
            }
        }


        protected string _BaseValue;
        [XmlAttribute("BaseValue")]
        public string BaseValue
        {
            get
            {
                if (IsQuery)
                {
                    _BaseValue = LookupQuery();
                }

                return _BaseValue;
            }
            set
            {
                if (Program.InvalidateVariableChangeRequest)
                {
                    return;
                }

                if (IsQuery)
                {
                    ExecuteSetCommand(value);
                }

                if (_BaseValue != value)
                {
                    if (ProgramManager.CurrentProgram != null && !ProgramManager.CurrentProgram.IsRunning && Context != VariableContext.ProgramVariable)
                    {
                        LogChange("Value", _BaseValue, value);
                    }
                    _BaseValue= value;OnPropertyChanged();  

                    if (SyncWithDataTable && !_deserializationInProgress)
                    {
                        DataHelper.SyncVariable(Name, value, "Sync_Variables");
                    }
                    OnPropertyChanged("Value");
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

        private DataHelper _DataHelper;
        [XmlIgnore]
        public DataHelper DataHelper
        {
            get
            {
                if (_DataHelper == null)
                {
                    _DataHelper = BootStrapper.GetInstance<DataHelper>();
                }
                return _DataHelper;
            }
        }

        private bool _IsQuery;
        [XmlAttribute]
        public bool IsQuery
        {
            get
            {
                return _IsQuery;
            }
            set
            {
                if (_IsQuery != value)
                {
                    _IsQuery = value; OnPropertyChanged();
                }
            }
        }

        private string _QueryGet;
        [XmlElement]
        public string QueryGet
        {
            get
            {
                return _QueryGet;
            }
            set
            {
                if (_QueryGet != value)
                {
                    _QueryGet = value; OnPropertyChanged();
                }
            }
        }

        private string _QuerySet;
        [XmlElement]
        public string QuerySet
        {
            get
            {
                return _QuerySet;
            }
            set
            {
                if (_QuerySet != value)
                {
                    _QuerySet = value; OnPropertyChanged();
                }
            }
        }

        private SortableObservableCollection<string> _SettableValuesAndVariables;
        [XmlIgnore]
        public SortableObservableCollection<string> SettableValuesAndVariables
        {
            get
            {
                _SettableValuesAndVariables = BuildSettableValuesAndVariables();
                return _SettableValuesAndVariables;
            }
        }

        [XmlElement]
        public string HelpText { get; set; }

        public static bool ApplyCreatedByReflectionBestGuess
        {
            get
            {
                return _applyCreatedByReflectionBestGuess;
            }
            set
            {
                _applyCreatedByReflectionBestGuess = value;
            }
        }

        public static Dictionary<CreatedByEnum, string> DefaultColors => ForegroundColors;

        [XmlIgnore]
        public bool ActualValueIsBackedUp { get; private set; }

        [XmlIgnore]
        public string Error { get; private set; }

        [XmlIgnore]
        public string this[string columnName]
        {
            get
            {
                Error = string.Empty;
                if (columnName == "BaseValue")
                {
                    if (ProgramManager == null || ProgramManager.CurrentProgram == null)
                    {
                        return string.Empty;
                    }

                    ObservableCollection<ValidationError> observableCollection = new ObservableCollection<ValidationError>();
                    if (!IsValid(ProgramManager.CurrentProgram, observableCollection, null))
                    {
                        Error = string.Join(Environment.NewLine, observableCollection.Select((ValidationError e) => e.Message));
                        return Error;
                    }

                    return string.Empty;
                }

                return string.Empty;
            }
        }

        private CreatedByEnum _createdBy;
        [XmlElement]
        public CreatedByEnum CreatedBy
        {
            get
            {
                return _createdBy;
            }
            set
            {
                if (_createdBy != value)
                {
                    _createdBy = value;
                    UpdateToolTipText();
                }
            }
        }

        private List<string> _tags = new List<string>();
        [XmlElement]
        public string[] Tags
        {
            get
            {
                return _tags.ToArray();
            }
            set
            {
                AssignTagsAndColor(string.Join(" ", (value == null) ? new string[0] : value));
                UpdateToolTipText();
            }
        }

        private string _contextInfo = "No Context Information.";
        [XmlElement]
        public string ContextInfo
        {
            get
            {
                return _contextInfo;
            }
            set
            {
                _contextInfo = value;
                UpdateToolTipText();
            }
        }

        public string VariableColor => ForegroundColor;

        private string _backgroundColor;
        [XmlIgnore]
        public string BackgroundColor
        {
            get
            {
                return _backgroundColor;
            }
            set
            {
                if( _backgroundColor != value)
                {
                    _backgroundColor = value;OnPropertyChanged();
                }
            }
        }

        private string _foregroundColor;
        [XmlIgnore]
        public string ForegroundColor
        {
            get
            {
                return _foregroundColor;
            }
            set
            {
                if (_foregroundColor != value)
                {
                    _foregroundColor = value; OnPropertyChanged();
                }
            }
        }

        private string _toolTipText = "";
        [XmlIgnore]
        public string ToolTipText
        {
            get
            {
                return _toolTipText;
            }
            set
            {
                if (_toolTipText != value)
                {
                    _toolTipText = value; OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged; 
        #endregion
         
        private void LogOutputVariableChange(string oldValue, string newValue)
        {
            try
            {
                File.AppendAllText(ConfigurationManager.AppDataFolder + "\\outputmappinglog.txt", DateTime.Now.ToString() + " - " + Name + ": Old Value = " + oldValue + ", New Value = ''" + Environment.NewLine + Environment.StackTrace + Environment.NewLine + Environment.NewLine);
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "Output variable changed log");
            }
        }

        public VariableBase()
        {
            ValidOperators = new List<Evaluator>();
            ValidOperators.Add(Evaluator.Equal);
            ValidOperators.Add(Evaluator.NotEqual);
            ValidOperations = new List<Operator>();
            if (_applyCreatedByReflectionBestGuess)
            {
                CreatedByReflectionBestGuess();
            }
        }

        private void CreatedByReflectionBestGuess()
        {
            CreatedByEnum createdByEnum = CreatedByEnum.Unknown;
            StackFrame[] frames = new StackTrace().GetFrames();
            int num = 0;
            string text = "";
            string text2 = "";
            string text3 = "";
            Trace.WriteLineIf(condition: false, "VariableBase ReflectionBestGuess");
            for (int i = 1; i < frames.Length; i++)
            {
                MethodBase method = frames[i].GetMethod();
                string text4 = method.DeclaringType.ToString();
                string text5 = method.DeclaringType.BaseType.ToString();
                string name = method.Name;
                if (name.StartsWith(".ctor"))
                {
                    text = text4;
                    text2 = text5;
                }

                if (!name.StartsWith(".ctor"))
                {
                    if (string.IsNullOrEmpty(text3))
                    {
                        text3 = text4;
                        Trace.WriteLineIf(condition: false, "     last .ctor: " + text + ", " + text2);
                    }

                    Trace.WriteLineIf(condition: false, "   " + name + ", " + text4 + ", " + text5);
                    foreach (string key in _createdByNameMatch.Keys)
                    {
                        string[] array = key.Split('/');
                        string value = ((array.Length != 0) ? array[0] : null);
                        string text6 = ((array.Length > 1) ? array[1] : null);
                        if (!name.Contains(value) || (text6 != null && !text4.EndsWith(text6)))
                        {
                            continue;
                        }

                        createdByEnum = _createdByNameMatch[key];
                        if (createdByEnum != 0)
                        {
                            string text7 = null;
                            string text8 = null;
                            CreatedBy = createdByEnum;
                            if (CreatedBy == CreatedByEnum.BioFoundry)
                            {
                                text7 = "BioFoundry";
                            }
                            else
                            {
                                text7 = (text.EndsWith("Variable", StringComparison.OrdinalIgnoreCase) ? text3 : text);
                                string[] array2 = text7.Split('.');
                                text7 = array2[array2.Length - 1];
                                text8 = text7.Replace(CreatedBy.ToString(), "");
                            }

                            ContextInfo = "Generated by " + (string.IsNullOrEmpty(text8) ? text7 : text8);
                        }
                    }
                    num++;
                }

                if (CreatedBy != 0 || num == 10)
                {
                    break;
                }
            }

            Tags = new string[2]
            {
                CreatedBy.ToString(),
                "#" + DefaultColors[CreatedBy]
            };
        }

        public virtual void Operate(object left, Operator operate, object right)
        {
            throw new NotImplementedException();
        }

        public virtual bool Evaluate(Evaluator operate, string value)
        {
            throw new NotImplementedException();
        }

        public virtual bool Evaluate(Evaluator operate, VariableBase variable)
        {
            return Evaluate(operate, variable.ToString());
        }

        protected virtual void OnPropertyChanged([CallerMemberName]string propertyName="")
        {
            if (!(propertyName == "Context"))
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
                if (BootStrapper.HasBeenInitialized && ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.Variables.Contains(this))
                {
                    ProgramManager.CurrentProgram.HasBeenModified = true;
                }
            }
        }

        protected virtual void LogChange(string propertyName, object oldValue, object newValue)
        {
            if (Context != 0)
            {
                if (oldValue == null)
                {
                    oldValue = "NULL";
                }

                if (newValue == null)
                {
                    newValue = "NULL";
                }

                Log.LogProgramChangeContext(Name + " - " + propertyName, oldValue.ToString(), newValue.ToString());
            }
        }

        public virtual VariableBase Clone()
        {
            throw new NotImplementedException();
        }

        public virtual object AsObject()
        {
            return BaseValue;
        }

        public virtual bool GetVariableNamesFromString(string value, Program program, out List<string> names, out string errorReason)
        {
            bool result = true;
            errorReason = string.Empty;
            names = new List<string>();
            foreach (string item in new List<string>(value.Split("{".ToCharArray(), StringSplitOptions.RemoveEmptyEntries)))
            {
                int num = item.IndexOf('}');
                string text = "{" + item.Substring(0, num + 1);
                if (IsValueValid(text, program, out var errorReason2))
                {
                    names.Add(text);
                    continue;
                }

                errorReason = errorReason + ", " + errorReason2;
                result = false;
            }

            errorReason.TrimStart(", ".ToCharArray());
            return result;
        }

        protected virtual bool IsInitialValueValid(Program program, out string errorReason)
        {
            errorReason = "";
            return true;
        }

        public virtual bool IsValueValid(string value, Program program, out string errorReason, int timeThrough = 1)
        {
            errorReason = string.Empty;
            bool result = true;
            if (SkipValidation)
            {
                return true;
            }

            if (value.StartsWith("[") && value.EndsWith("]"))
            {
                return true;
            }

            int num = value.Count((char c) => c == '{');
            int num2 = value.Count((char c) => c == '}');
            if (num > 1 || num2 > 1)
            {
                errorReason = "Value can only be set to one variable surrounded by { } brackets.";
                result = false;
            }
            else if (num != num2)
            {
                errorReason = "Variable names must be surrounded with { } brackets.";
                result = false;
            }
            else if (num == 1 && num2 == 1)
            {
                string text = value.Trim();
                if (text.IndexOf('{') != 0 || text.IndexOf('}') != text.Length - 1)
                {
                    errorReason = "Please select only a value or a variable. Variable names must be surrounded with { } brackets and no other text can be present.";
                    result = false;
                }
                else if (program != null)
                {
                    string name = text.Substring(1, text.Length - 2).Trim();
                    VariableBase variableBase = program.Variables.FirstOrDefault((VariableBase v) => v.Name == name);
                    if (variableBase == null)
                    {
                        errorReason = "A variable with the name " + name + " could not be found. Variable names are case sensitive.";
                        result = false;
                    }
                    else if (variableBase.GetType().ToString() != GetType().ToString())
                    {
                        errorReason = "Variable types are not compatible. Please make sure " + Name + " and " + variableBase.Name + " are the same type.";
                    }
                }
            }

            return result;
        }

        public virtual void BackupValue()
        {
            if (ActualValueIsBackedUp)
            {
                RestoreValue();
            }

            BackupBaseValue = BaseValue;
            ActualValueIsBackedUp = true;
        }

        public virtual void RestoreValue()
        {
            BaseValue = BackupBaseValue;
            ActualValueIsBackedUp = false;
        }

        public virtual bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            throw new NotImplementedException();
        }

        public virtual bool IsValid(Program program, ObservableCollection<ValidationError> errors, object context)
        {
            throw new NotImplementedException();
        }

        protected virtual SortableObservableCollection<string> BuildSettableValuesAndVariables()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return new SortableObservableCollection<string>();
            }

            SortableObservableCollection<string> sortableObservableCollection = new SortableObservableCollection<string>(from v in ProgramManager.CurrentProgram.Variables
                                                                                                                         where v.Type == Type
                                                                                                                         select "{" + v.Name + "}");
            ProgramManager.CurrentProgram.Variables.CollectionChanged -= Variables_CollectionChanged;
            ProgramManager.CurrentProgram.Variables.CollectionChanged += Variables_CollectionChanged;
            sortableObservableCollection.Sort((string i) => i);
            return sortableObservableCollection;
        }

        private void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (_SettableValuesAndVariables == null)
            {
                return;
            }

            SortableObservableCollection<string> settableValuesAndVariablesPrivate = _SettableValuesAndVariables;
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (object newItem in e.NewItems)
                {
                    VariableBase variableBase = newItem as VariableBase;
                    if (variableBase.Type == Type)
                    {
                        settableValuesAndVariablesPrivate.Add("{" + variableBase.Name + "}");
                    }
                }

                return;
            }

            if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (object oldItem in e.OldItems)
                {
                    VariableBase variableBase2 = oldItem as VariableBase;
                    if (variableBase2.Type == Type)
                    {
                        string item = "{" + variableBase2.Name + "}";
                        if (settableValuesAndVariablesPrivate.Contains(item))
                        {
                            settableValuesAndVariablesPrivate.Remove(item);
                        }
                    }
                }

                return;
            }

            foreach (VariableBase variable in ProgramManager.CurrentProgram.Variables)
            {
                if (variable.Type == Type)
                {
                    string item2 = "{" + variable.Name + "}";
                    if (!settableValuesAndVariablesPrivate.Contains(item2))
                    {
                        settableValuesAndVariablesPrivate.Add(item2);
                    }
                }
            }

            string[] array = settableValuesAndVariablesPrivate.ToArray();
            foreach (string text in array)
            {
                if (text.StartsWith("{") && text.EndsWith("}"))
                {
                    string name = text.Replace("{", string.Empty).Replace("}", string.Empty);
                    if (!ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Type == Type && v.Name == name))
                    {
                        settableValuesAndVariablesPrivate.Remove(text);
                    }
                }
            }
        }

        private string LookupQuery()
        {
            string query = Variable.ReplaceVariablesInText(QueryGet, ProgramManager.CurrentProgram.Variables);
            return DataHelper.ExecuteQuery(query);
        }

        private void ExecuteSetCommand(string value)
        {
            string text = Variable.ReplaceVariablesInText(QuerySet, ProgramManager.CurrentProgram.Variables);
            text.Replace("{Value}", value);
            DataHelper.ExecuteCommand(text);
        }

        public virtual void Dispose()
        {
            if (ProgramManager != null && ProgramManager.CurrentProgram != null)
            {
                ProgramManager.CurrentProgram.Variables.CollectionChanged -= Variables_CollectionChanged;
            }
        }

        private void AssignTagsAndColor(string tags)
        {
            _tags.Clear();
            string[] array = tags.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            bool flag = false;
            string variableColor = DefaultColors[CreatedByEnum.Instrument];
            string[] array2 = array;
            foreach (string text in array2)
            {
                string text2 = text.Replace(",", "");
                if (!flag && text.StartsWith("#"))
                {
                    string text3 = text2.Replace("#", "");
                    if (Colorz.ColorsTable.ContainsKey(text3))
                    {
                        variableColor = text3;
                        if (BackgroundColors.ContainsValue(variableColor))
                        {
                            CreatedByEnum key = BackgroundColors.First((KeyValuePair<CreatedByEnum, string> c) => c.Value == variableColor).Key;
                            variableColor = ForegroundColors[key];
                            text2 = "#" + variableColor;
                        }

                        flag = true;
                    }
                }

                _tags.Add(text2);
            }

            if (!flag)
            {
                _tags.Add("#" + variableColor);
            }

            BackgroundColor = "White";
            ForegroundColor = variableColor;
            UpdateToolTipText();
        }

        private void UpdateToolTipText()
        {
            //todo:
            //ToolTipText = ContextInfo + Environment.NewLine + "Tags: " + string.Join(" ", Tags) + Environment.NewLine + "Created by: " + CreatedBy;
        }

        public static ObservableCollection<VariableBase> GetVarsSortedByTypeAndName()
        {
            List<VariableBase> source = (from s in BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Variables.ToList()
                                         orderby s.Name
                                         select s).ToList();
            List<VariableBase> list = source.Where((VariableBase s) => s.Type == VariableType.String).ToList();
            list.AddRange(source.Where((VariableBase s) => s.Type == VariableType.Number));
            list.AddRange(source.Where((VariableBase s) => s.Type == VariableType.Boolean));
            return new ObservableCollection<VariableBase>(list);
        }
    }
}
