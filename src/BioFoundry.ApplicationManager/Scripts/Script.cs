using BioFoundry.ApplicationManager.Documents;
using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Xml.Serialization;
using Prism.Mvvm;
using BioFoundry.ApplicationManager.Programes;
using ValidationError = BioFoundry.ApplicationManager.Validates.ValidationError;
using Microsoft.Win32;
using BioFoundry.ApplicationManager.Loggers;
using System.IO;
using System.Windows.Data;
using BioFoundry.ApplicationManager.Views;

namespace BioFoundry.ApplicationManager.Scripts
{
    public class Script : BindableBase, IDocument, IViewable, IScript, IValidatable, IDisposable
    {
        private bool IsBookmarkedPrivate;

        private List<TextBox> ErrorsPrivate;

        private ScriptLanguage LanguagePrivate;

        private string FileNamePrivate;

        private string TextPrivate;

        private ProgramManager ProgramManagerPrivate;

        private VariableBase SelectedVariablePrivate;

        private bool HasBeenModifiedPrivate;

        public bool IsBookmarked
        {
            get
            {
                return IsBookmarkedPrivate;
            }
            set
            {
                if (IsBookmarkedPrivate != value)
                {
                    IsBookmarkedPrivate = value;
                    OnPropertyChanged("IsBookmarked");
                }
            }
        }

        [XmlIgnore]
        public XRelayCommand Bookmark { get; private set; }

        [XmlIgnore]
        internal bool PromptForSaveAfterRun { get; set; }

        [XmlIgnore]
        public List<TextBox> Errors
        {
            get
            {
                return ErrorsPrivate;
            }
            set
            {
                if (ErrorsPrivate != value)
                {
                    ErrorsPrivate = value;
                    OnPropertyChanged("Errors");
                }
            }
        }

        [XmlIgnore]
        protected List<string> ChangesToIgnore { get; set; }

        [XmlIgnore]
        public XRelayCommand TestCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand RunCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand SaveCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand LoadCommand { get; set; }

        [XmlIgnore]
        public XRelayCommand InsertVariable { get; set; }

        [XmlAttribute]
        public ScriptLanguage Language
        {
            get
            {
                return LanguagePrivate;
            }
            set
            {
                if (LanguagePrivate != value)
                {
                    LanguagePrivate = value;
                    OnPropertyChanged("Language");
                }
            }
        }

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
                    OnPropertyChanged("Title");
                }
            }
        }

        [XmlIgnore]
        public string Text
        {
            get
            {
                return TextPrivate;
            }
            set
            {
                if (TextPrivate != value)
                {
                    TextPrivate = value;
                    OnPropertyChanged("Text");
                }
            }
        }

        [XmlAttribute]
        public string Name { get; set; }

        [XmlIgnore]
        public string Title => Name;

        [XmlIgnore]
        public string Id => FileName;

        [XmlIgnore]
        public object TreeView => GetView(ViewContext.TreeView);

        [XmlIgnore]
        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        [XmlIgnore]
        public ScriptView View { get; set; }

        [XmlIgnore]
        public ObservableCollection<VariableBase> Variables => new ObservableCollection<VariableBase>(from v in ProgramManager.CurrentProgram.Variables
                                                                                                      orderby v.Type, v.Name
                                                                                                      select v);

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
        public bool Loaded { get; set; }

        [XmlIgnore]
        public bool HasBeenModified
        {
            get
            {
                return HasBeenModifiedPrivate;
            }
            set
            {
                if (HasBeenModifiedPrivate != value)
                {
                    HasBeenModifiedPrivate = value;
                    OnPropertyChanged("HasBeenModified");
                    Application.Current.Dispatcher.BeginInvoke((Action)delegate
                    {
                        Application.Current.MainWindow.Focus();
                        CommandManager.InvalidateRequerySuggested();
                    });
                }
            }
        }

        public object GetView(ViewContext viewContext)
        {
            switch (viewContext)
            {
                case ViewContext.Control:
                    {
                        ScriptView scriptView = new ScriptView(Language);
                        scriptView.DataContext = this;
                        if (SelectedVariable == null)
                        {
                            SelectedVariable = Variables.FirstOrDefault();
                        }
                        scriptView.SetText(Text);
                        View = scriptView;
                        return scriptView;
                    }
                case ViewContext.TreeView:
                    return Title;
                case ViewContext.Icon:
                    return new Image
                    {
                        Margin = new Thickness(3.0),
                        Source = new BitmapImage(new Uri("../Images/script64.png"))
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
                            Source = new BitmapImage(new Uri("../Images/script24.png", UriKind.Relative))
                        };
                        obj.Children.Add(element);
                        obj.Children.Add(new TextBlock
                        {
                            Text = Title,
                            VerticalAlignment = VerticalAlignment.Center,
                            Margin = new Thickness(0.0, 0.0, 3.0, 0.0)
                        });
                        TextBlock textBlock = new TextBlock
                        {
                            Text = " * ",
                            HorizontalAlignment = HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center
                        };
                        textBlock.SetBinding(binding: new Binding
                        {
                            Source = this,
                            Path = new PropertyPath("HasBeenModified"),
                            Converter = new BooleanToVisibilityConverter()
                        }, dp: UIElement.VisibilityProperty);
                        obj.Children.Add(textBlock);
                        return obj;
                    }
                case ViewContext.Properties:
                    return null;
                default:
                    throw new ArgumentOutOfRangeException("viewContext");
            }
        }

        public Script()
        {
            Bookmark = new XRelayCommand(delegate
            {
                BootStrapper.GetInstance<DocumentManager>().Bookmark(this);
            });
            ChangesToIgnore = new List<string> { "HasBeenModified", "Errors", "SelectedVariable", "Variables" };
            TestCommand = new XRelayCommand(delegate
            {
                TryToCompile(popupFeedback: true);
            });
            SaveCommand = new XRelayCommand(delegate
            {
                Save();
            }, () => HasBeenModified);
            LoadCommand = new XRelayCommand(delegate
            {
                LoadAndOverwrite();
            });
            Parameters parameters = ProgramManager.CurrentProgram.Parameters;
            RuntimeInfo runTimeInfo = ProgramManager.CurrentProgram.RuntimeInfo;
            ProgramManager.CurrentProgram.Variables.CollectionChanged += Variables_CollectionChanged;
            RunCommand = new XRelayCommand(delegate
            {
                if (parameters == null)
                {
                    parameters = new Parameters();
                }
                if (ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.RuntimeInfo != null)
                {
                    runTimeInfo = ProgramManager.CurrentProgram.RuntimeInfo;
                }
                if (runTimeInfo == null)
                {
                    runTimeInfo = new RuntimeInfo(string.Empty, delegate (string t)
                    {
                        Log.Trace(t);
                    });
                }
                try
                {
                    if (TryToCompile(popupFeedback: false))
                    {
                        Run(parameters, runTimeInfo);
                    }
                }
                catch (Exception ex)
                {
                    Log.WriteLine(EventType.Error, "An attempt  to run a script from the designer has ended in an exception: " + ex.Message);
                    System.Windows.MessageBox.Show("An attempt  to run a script from the designer has ended in an exception: " + ex.Message);
                }
            });
            InsertVariable = new XRelayCommand(delegate
            {
                if (SelectedVariable != null)
                {
                    string text = string.Empty;
                    switch (Language)
                    {
                        case ScriptLanguage.CSharp:
                            {
                                string text2 = string.Empty;
                                string text3 = string.Empty;
                                if (SelectedVariable is StringVariable)
                                {
                                    text3 = " as string";
                                }
                                if (SelectedVariable is NumberVariable && (SelectedVariable as NumberVariable).IsInteger)
                                {
                                    text2 = "(int)";
                                }
                                if (SelectedVariable is NumberVariable && !(SelectedVariable as NumberVariable).IsInteger)
                                {
                                    text2 = "(double)";
                                }
                                if (SelectedVariable is BooleanVariable)
                                {
                                    text2 = "(bool)";
                                }
                                text = text2 + "variables[\"" + SelectedVariable.Name + "\"]" + text3;
                                break;
                            }
                        case ScriptLanguage.VisualBasic:
                            {
                                string text2 = string.Empty;
                                if (SelectedVariable is StringVariable)
                                {
                                    text2 = "String";
                                }
                                if (SelectedVariable is NumberVariable && (SelectedVariable as NumberVariable).IsInteger)
                                {
                                    text2 = "Integer";
                                }
                                if (SelectedVariable is NumberVariable && !(SelectedVariable as NumberVariable).IsInteger)
                                {
                                    text2 = "Double";
                                }
                                if (SelectedVariable is BooleanVariable)
                                {
                                    text2 = "Boolean";
                                }
                                text = "CType(variables(\"" + SelectedVariable.Name + "\"), " + text2 + ")";
                                break;
                            }
                        case ScriptLanguage.Javascript:
                            text = ScriptHelper.CleanName(SelectedVariable.Name);
                            break;
                    }
                    View.InsertTextAtCarrot(text);
                }
            });
        }

        private void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("Variables");
        }

        public static Script Load(string fileName)
        {
            Script obj = new Script
            {
                Text = File.ReadAllText(fileName),
                FileName = Path.GetFileName(fileName)
            };
            obj.Name = obj.FileName;
            obj.Language = ScriptHelper.GetLanguage(Path.GetExtension(fileName));
            obj.HasBeenModified = false;
            return obj;
        }

        public void Close(bool save)
        {
            if (save)
            {
                Save();
                return;
            }
            ProgramManager.CurrentProgram.Scripts.IndexOf(this);
            ProgramManager.CurrentProgram.Scripts.Remove(this);
            string fileName = ProgramManager.CurrentProgram.RootFilePath + ProgramManager.CurrentProgram.ScriptsFolder + FileName;
            ProgramManager.CurrentProgram.Scripts.Add(Load(fileName));
        }

        public void Save()
        {
            Save(ProgramManager.CurrentProgram);
        }

        public void Save(Program program)
        {
            string text = string.Empty;
            string path = program.RootFilePath + program.ScriptsFolder + FileName;
            try
            {
                if (File.Exists(path))
                {
                    text = File.ReadAllText(path);
                }
            }
            catch (Exception exception)
            {
                Log.LogException(exception, "Save Script - load existing text");
            }
            File.WriteAllText(path, Text);
            if (Text != text)
            {
                Log.LogProgramChange("Script: " + Title + Environment.NewLine + "Old: " + Environment.NewLine + text + Environment.NewLine + "New:" + Environment.NewLine + Text);
            }
            HasBeenModified = false;
        }

        public static Script Create(string name, ScriptLanguage language, Program program)
        {
            Script script = new Script();
            script.Language = language;
            string defaultExtension = ScriptHelper.GetDefaultExtension(language);
            name = name.Replace(defaultExtension, string.Empty, StringComparison.InvariantCultureIgnoreCase);
            script.FileName = name + defaultExtension;
            script.Save(program);
            script.Name = script.FileName;
            script.Text = ScriptHelper.GetDefaultScriptText(language).Replace("{ScriptName}", ScriptHelper.GetValidClassNameFromScriptName(name, language));
            script.Save(program);
            program.Scripts.Add(script);
            program.Scripts.Sort((Script s) => s.Title);
            program.HasBeenModified = true;
            BootStrapper.GetInstance<DocumentManager>().OpenDocument(script);
            BootStrapper.GetInstance<SelectionManager>().Select(script, script);
            script.Loaded = true;
            return script;
        }

        public object Run(Parameters parameters, RuntimeInfo runtimeInfo, object[] inputParameters = null)
        {
            IScriptEngine engine = ScriptEngineFactory.GetEngine(Language);
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            foreach (VariableBase variable in parameters.Variables)
            {
                try
                {
                    dictionary.Add(variable.Name, variable.AsObject());
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Value of " + variable.Name + " is invalid: " + ex.Message, ex);
                }
            }
            Dictionary<string, object> dictionary2 = new Dictionary<string, object>(dictionary);
            object result = engine.ExecuteScript(this, dictionary, runtimeInfo, inputParameters);
            foreach (string key in dictionary.Keys)
            {
                if (dictionary[key] == null)
                {
                    throw new InvalidOperationException("Variable " + key + " has been set to a null value in the script.");
                }
                if (dictionary[key].ToString() != dictionary2[key].ToString())
                {
                    parameters.Get(key).BaseValue = dictionary[key].ToString();
                }
            }
            return result;
        }

        public Parameters GetInputParameters()
        {
            List<ScriptParameter> inputParameters = ScriptEngineFactory.GetEngine(Language).GetInputParameters(this);
            return new Parameters
            {
                Variables = new ObservableCollection<VariableBase>(inputParameters.Select((ScriptParameter p) => CreateVariableFromScriptParameter(p)))
            };
        }

        public Parameters GetOutputParameters()
        {
            List<ScriptParameter> outputParameters = ScriptEngineFactory.GetEngine(Language).GetOutputParameters(this);
            return new Parameters
            {
                Variables = new ObservableCollection<VariableBase>(outputParameters.Select((ScriptParameter p) => CreateVariableFromScriptParameter(p)))
            };
        }

        public VariableBase CreateVariableFromScriptParameter(ScriptParameter parameter)
        {
            return parameter.Type switch
            {
                ScriptParameterType.Int => new NumberVariable(parameter.Name, isInteger: true, -2147483648.0, 2147483647.0, 0.0),
                ScriptParameterType.Double => new NumberVariable(parameter.Name, isInteger: false, double.MinValue, double.MaxValue, 0.0),
                ScriptParameterType.Bool => new BooleanVariable(parameter.Name),
                ScriptParameterType.String => new StringVariable(parameter.Name),
                _ => throw new InvalidEnumArgumentException("ScriptParameterType value not valid"),
            };
        }

        protected  void OnPropertyChanged(string propertyName)
        {
            base.RaisePropertyChanged(propertyName);
            if (!ChangesToIgnore.Contains(propertyName))
            {
                HasBeenModified = true;
            }
        }

        public bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (!ScriptEngineFactory.GetEngine(Language).CanCompile(this, out var errors2))
            {
                errors.Add(new ValidationError(string.Join(Environment.NewLine, errors2), this));
                return false;
            }
            return true;
        }

        private bool TryToCompile(bool popupFeedback)
        {
            string text = "The following errors prevent this script from compiling: ";
            if (!ScriptEngineFactory.GetEngine(Language).CanCompile(this, out var errors))
            {
                List<TextBox> list = new List<TextBox>
                {
                    new TextBox
                    {
                        Text = "Compilation Errors:",
                        IsReadOnly = true,
                        TextWrapping = TextWrapping.Wrap,
                        BorderThickness = new Thickness(0.0)
                    }
                };
                foreach (string item in errors)
                {
                    text = text + Environment.NewLine + item;
                    list.Add(new TextBox
                    {
                        Text = item,
                        IsReadOnly = true,
                        TextWrapping = TextWrapping.Wrap,
                        BorderThickness = new Thickness(0.0)
                    });
                }
                Errors = new List<TextBox>(list);
                if (popupFeedback)
                {
                    System.Windows.MessageBox.Show(text, "Could Not Compile", MessageBoxButton.OK, MessageBoxImage.Hand);
                }
                return false;
            }
            Errors = new List<TextBox>
            {
                new TextBox
                {
                    Text = "Compilation Errors:",
                    IsReadOnly = true,
                    TextWrapping = TextWrapping.Wrap,
                    BorderThickness = new Thickness(0.0)
                }
            };
            if (popupFeedback)
            {
                System.Windows.MessageBox.Show("This script compiles successfully.", "Script Compiles", MessageBoxButton.OK, MessageBoxImage.None);
            }
            return true;
        }

        private void LoadAndOverwrite()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "C# Files (*.cs)|*.cs|Visual Basic Files (*.vb)|*.vb|Javascript Files (*.js)|*.js|All Files|*.*";
            bool? flag = openFileDialog.ShowDialog();
            _ = string.Empty;
            if (flag.HasValue && flag.Value)
            {
                Script script = Load(openFileDialog.FileName);
                Text = script.Text;
                Language = script.Language;
            }
        }

        public void RenameVariableReferences(string oldName, string newName)
        {
            if (Text.Contains("variables[\"" + oldName + "\"]"))
            {
                Text = Text.Replace("variables[\"" + oldName + "\"]", "variables[\"" + newName + "\"]");
            }
        }

        public void SetPromptForSaveAfteRunToHasBeenModifiedPrivate()
        {
            PromptForSaveAfterRun = HasBeenModifiedPrivate;
        }

        public void Dispose()
        {
        }
    }
}
