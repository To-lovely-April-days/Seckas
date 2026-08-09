using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Scripts;
using BioFoundry.ApplicationManager.Variables;
using BioFoundry.ApplicationManager.Views;
using BioFoundry.ApplicationManager.Validates;
using BioFoundry.Base.Common;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel.Composition;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Xml.Serialization;
using BioFoundry.ApplicationManager.Loggers;
using System.Windows.Controls;
using BioFoundry.ApplicationManager.Programes;
using ValidationError = BioFoundry.ApplicationManager.Validates.ValidationError;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.Engine
{
    [Serializable]
    [Export(typeof(WorkFlow))]
    public class RunScriptWorkflow : WorkFlow, ISelectable, IViewable, IDoubleClickable
    {
        private string ScriptNamePrivate;

        private ObservableCollection<string> AllScriptNamesPrivate;

        private new ProgramManager ProgramManager;

        private DocumentManager DocumentManager;

        private bool IsSelectedPrivate;

        [XmlAttribute]
        public string ScriptName
        {
            get
            {
                return ScriptNamePrivate;
            }
            set
            {
                if (ScriptNamePrivate != value)
                {
                    ScriptNamePrivate = value;
                    OnPropertyChanged("ScriptName");
                    OnPropertyChanged("Description");
                }
            }
        }

        public Parameters InputParameters { get; set; }

        public Parameters OutputParameters { get; set; }

        [XmlIgnore]
        public XRelayCommand UpdateParameters { get; set; }

        [XmlIgnore]
        public ObservableCollection<string> AllScriptNames
        {
            get
            {
                return AllScriptNamesPrivate;
            }
            set
            {
                if (AllScriptNamesPrivate != value)
                {
                    AllScriptNamesPrivate = value;
                    OnPropertyChanged("AllScriptNames");
                }
            }
        }

        [XmlIgnore]
        public ObservableCollection<Script> Scripts { get; set; }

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

        public RunScriptWorkflow()
        {
            InputParameters = new Parameters();
            OutputParameters = new Parameters();
            ImageLocation = "/BioFoundry.ApplicationManager;component/Images/script64.png";
            PaletteIndex = 1.0;
            Name = "Run Script";
            base.Info = "Select a script to run. To create a new script, use the tool bar at the top of the Program Explorer window. To edit a script, double click on it in Program Explorer.";
            base.ChangesToIgnore.Add("AllScriptNames");
            UpdateParameters = new XRelayCommand(delegate
            {
                try
                {
                    GetParametersFromScript();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(ex.Message);
                }
            });
        }

        public override bool Operate(WorkFlowEngine engine)
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (DocumentManager == null)
            {
                DocumentManager = BootStrapper.GetInstance<DocumentManager>();
            }
            Script obj = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Name == ScriptName) ?? throw new InvalidOperationException("Could not find script " + ScriptName);
            if (!base.SkipLogging)
            {
                Log.WriteLine(EventType.Operation, "Executing script. Script name: " + ScriptName);
            }
            object obj2 = obj.Run(engine.Parameters, engine.RuntimeInfo, GetInput());
            if (obj2 != null && OutputParameters != null && OutputParameters.Variables.Any())
            {
                OutputParameters.Variables.First().BaseValue = obj2.ToString();
            }
            MapOutputParametersToGlobalParameters(ProgramManager.CurrentProgram.Parameters);
            string errorMessage = string.Empty;
            if (!VerifyVariablesAreStillValid(out errorMessage))
            {
                throw new InvalidOperationException(errorMessage);
            }
            return false;
        }

        private void GetParametersFromScript()
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (DocumentManager == null)
            {
                DocumentManager = BootStrapper.GetInstance<DocumentManager>();
            }
            Script obj = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Name == ScriptName) ?? throw new InvalidOperationException("Could not find script " + ScriptName);
            Parameters inputParameters = obj.GetInputParameters();
            Parameters outputParameters = obj.GetOutputParameters();
            foreach (VariableBase current in InputParameters.Variables)
            {
                VariableBase variableBase = inputParameters.Variables.FirstOrDefault((VariableBase v) => v.Name == current.Name);
                if (variableBase != null && current.BaseValue != variableBase.BaseValue)
                {
                    variableBase.BaseValue = current.BaseValue;
                }
            }
            InputParameters.Variables.Clear();
            foreach (VariableBase variable in inputParameters.Variables)
            {
                InputParameters.Variables.Add(variable);
            }
            foreach (VariableBase current2 in OutputParameters.Variables)
            {
                VariableBase variableBase2 = outputParameters.Variables.FirstOrDefault((VariableBase v) => v.Name == current2.Name);
                if (variableBase2 != null && current2.BaseValue != variableBase2.BaseValue)
                {
                    variableBase2.BaseValue = current2.BaseValue;
                }
            }
            OutputParameters.Variables.Clear();
            foreach (VariableBase variable2 in outputParameters.Variables)
            {
                OutputParameters.Variables.Add(variable2);
            }
            OnChanged();
        }

        private object[] GetInput()
        {
            List<object> list = new List<object>();
            foreach (VariableBase variable in InputParameters.Variables)
            {
                if (variable is NumberVariable && (variable as NumberVariable).IsInteger)
                {
                    int num = (int)(variable as NumberVariable).GetValue();
                    list.Add(num);
                }
                else if (variable is NumberVariable && !(variable as NumberVariable).IsInteger)
                {
                    double value = (variable as NumberVariable).GetValue();
                    list.Add(value);
                }
                else if (variable is BooleanVariable)
                {
                    bool flag = BooleanVariable.ParseValue(Variable.ReplaceVariablesInText(variable.BaseValue, ProgramManager.CurrentProgram.Variables));
                    list.Add(flag);
                }
                else if (variable is StringVariable)
                {
                    string item = Variable.ReplaceVariablesInText((variable as StringVariable).GetValue(), ProgramManager.CurrentProgram.Variables);
                    list.Add(item);
                }
            }
            return list.ToArray();
        }

        private bool VerifyVariablesAreStillValid(out string errorMessage)
        {
            List<string> list = new List<string>();
            List<string> list2 = new List<string>();
            List<string> list3 = new List<string>();
            bool result = true;
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            foreach (VariableBase variable in ProgramManager.CurrentProgram.Variables)
            {
                string errorReason = string.Empty;
                if (!variable.IsValueValid(variable.BaseValue, ProgramManager.CurrentProgram, out errorReason))
                {
                    list.Add(variable.Name);
                    list3.Add(errorReason);
                    list2.Add(variable.BaseValue);
                    result = false;
                }
            }
            errorMessage = "The script " + ScriptName + " has changed one or more variables to invalid values:";
            for (int i = 0; i < list.Count; i++)
            {
                errorMessage = errorMessage + Environment.NewLine + "Variable Name: " + list[i] + " Value: " + list2[i] + " Explanation: " + list3[i];
            }
            return result;
        }

        public override void Initialize()
        {
            base.Initialize();
        }

        public override WorkFlow Create()
        {
            return new RunScriptWorkflow();
        }

        public object GetView(ViewContext context)
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            Scripts = ProgramManager.CurrentProgram.Scripts;
            Scripts.CollectionChanged -= Scripts_CollectionChanged;
            Scripts.CollectionChanged += Scripts_CollectionChanged;
            AllScriptNames = new ObservableCollection<string>(Scripts.Select((Script p) => p.Name));
            switch (context)
            {
                case ViewContext.Icon:
                    return new Image
                    {
                        Source = new BitmapImage(new Uri(ImageLocation, UriKind.Relative)),
                        Width = 64.0,
                        Height = 64.0
                    };
                case ViewContext.Properties:
                    {
                        RunScriptPropertyView propertiesView = new RunScriptPropertyView
                        {
                            DataContext = this
                        };
                        if (string.IsNullOrEmpty(ScriptName))
                        {
                            ScriptName = AllScriptNames.FirstOrDefault();
                        }
                        AdvancedCommandPropertiesView advancedPropertiesView = new AdvancedCommandPropertiesView
                        {
                            DataContext = this
                        };
                        WorkFlowPropertiesTabControlView result = new WorkFlowPropertiesTabControlView(propertiesView, advancedPropertiesView, null, this);
                        SubscribeToParameterChanges();
                        return result;
                    }
                default:
                    return Name;
            }
        }

        private void Scripts_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            AllScriptNames = new ObservableCollection<string>(Scripts.Select((Script p) => p.Name));
        }

        private void SubscribeToParameterChanges()
        {
            if (ProgramManager.CurrentProgram != null && !ProgramManager.CurrentProgram.IsRunning)
            {
                InputParameters.PropertyChanged -= Parameters_PropertyChanged;
                OutputParameters.PropertyChanged -= Parameters_PropertyChanged;
                InputParameters.PropertyChanged += Parameters_PropertyChanged;
                OutputParameters.PropertyChanged += Parameters_PropertyChanged;
            }
        }

        private void Parameters_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnChanged();
        }

        public override IEnumerable<WorkFlow> GetChildren()
        {
            return new WorkFlow[0];
        }

        public void OnDoubleClick()
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            if (DocumentManager == null)
            {
                DocumentManager = BootStrapper.GetInstance<DocumentManager>();
            }
            Script script = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Name == ScriptName);
            if (script != null)
            {
                DocumentManager.OpenDocument(script);
            }
            else
            {
                if (System.Windows.MessageBox.Show("No script has been selected, or script does not exist. Create a new script?", "Create Script?", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    return;
                }
                Script[] beforeScripts = ProgramManager.CurrentProgram.Scripts.ToArray();
                ProgramManager.NewScriptCommand.Execute();
                Script[] array = ProgramManager.CurrentProgram.Scripts.ToArray();
                if (beforeScripts.Length < array.Length)
                {
                    Script script2 = array.FirstOrDefault((Script s) => !beforeScripts.Contains(s));
                    if (script2 != null)
                    {
                        ScriptName = script2.Name;
                        DocumentManager.OpenDocument(script2);
                    }
                }
            }
        }

        public override bool IsValid(Program program, ObservableCollection<ValidationError> errors)
        {
            if (IsDisabled)
            {
                return true;
            }
            bool result = true;
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            Script script = ProgramManager.CurrentProgram.Scripts.FirstOrDefault((Script s) => s.Name == ScriptName);
            if (string.IsNullOrEmpty(ScriptName))
            {
                errors.Add(new ValidationError("No script has been chosen", this));
                result = false;
            }
            else if (script == null)
            {
                errors.Add(new ValidationError("Script not found: " + ScriptName, this));
                result = false;
            }
            return result;
        }

        public override string ToString()
        {
            return ScriptName;
        }

        public void MapOutputParametersToGlobalParameters(Parameters globalParameters)
        {
            string error = string.Empty;
            Application.Current.Dispatcher.Invoke(delegate
            {
                string text = string.Empty;
                try
                {
                    if (OutputParameters != null && OutputParameters.Variables != null)
                    {
                        foreach (VariableBase variable in OutputParameters.Variables)
                        {
                            if (!string.IsNullOrEmpty(variable.OutputMappedToGlobalVariable))
                            {
                                string text2 = variable.OutputMappedToGlobalVariable;
                                if (!string.IsNullOrEmpty(text2))
                                {
                                    if (text2.StartsWith("{") && text2.EndsWith("}"))
                                    {
                                        text2 = text2.Substring(1, text2.Length - 2);
                                    }
                                    if (text.Length > 0)
                                    {
                                        text += ";";
                                    }
                                    text = text + text2 + "=\"" + (string.IsNullOrEmpty(variable.BaseValue) ? string.Empty : variable.BaseValue) + "\"";
                                    globalParameters.Get(text2).BaseValue = variable.BaseValue;
                                }
                            }
                        }
                    }
                    if (string.IsNullOrEmpty(text))
                    {
                        text = "None";
                    }
                    if (!base.SkipLogging)
                    {
                        Log.LogWorkflow(Name, base.Guid, "Output Mapping: " + text);
                    }
                }
                catch (Exception ex)
                {
                    error = LanguageManager.Instance.GetLangValue("Error mapping output variable") + ":" + ex.Message;
                    Log.LogError(Name, base.Guid, error);
                    Log.LogException(ex, Name + " - " + base.Guid + LanguageManager.Instance.GetLangValue("Error mapping output variable"));
                }
            });
            if (!string.IsNullOrEmpty(error))
            {
                throw new InvalidOperationException(error);
            }
        }
    }
}
