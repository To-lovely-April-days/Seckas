using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Variables;
using Microsoft.Win32;
using Newtonsoft.Json;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Processes
{
    public class StartupVariableSetting : BindableBase
    {
        private string VariableNameBackup;
         
        private string _VariableName;
        public string VariableName
        {
            get
            {
                return _VariableName;
            }
            set
            {
                if (_VariableName != value)
                {
                    if (value == null && _VariableName != null)
                    {
                        VariableNameBackup = _VariableName;
                    }
                    SetProperty(ref _VariableName, value);
                    RaisePropertyChanged("Options");
                }
            }
        }

        private string _Value;
        public string Value
        {
            get
            {
                if (_Value == null)
                {
                    _Value = string.Empty;
                }

                return _Value;
            }
            set
            {
              SetProperty(ref _Value, value); 
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public ObservableCollection<string> Variables
        {
            get
            {
                ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
                instance.CurrentProgram.VariableNames.CollectionChanged -= VariableNames_CollectionChanged;
                instance.CurrentProgram.VariableNames.CollectionChanged += VariableNames_CollectionChanged;
                return instance.CurrentProgram.VariableNames;
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public ObservableCollection<string> Options
        {
            get
            {
                VariableBase variableBase = BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == VariableName);
                if (variableBase == null)
                {
                    return new ObservableCollection<string>();
                }

                if (variableBase is StringVariable)
                {
                    return (variableBase as StringVariable).Options;
                }

                if (variableBase is BooleanVariable)
                {
                    if (Value == string.Empty)
                    {
                        Value = "False";
                    }

                    return new ObservableCollection<string> { "True", "False" };
                }

                return new ObservableCollection<string>();
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public bool IsBrowseForFile
        {
            get
            {
                VariableBase variableBase = BootStrapper.GetInstance<ProgramManager>().CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == VariableName);
                if (variableBase == null)
                {
                    return false;
                }

                if (variableBase is StringVariable)
                {
                    if (!(variableBase as StringVariable).IsFile && !variableBase.Name.Contains("File"))
                    {
                        return variableBase.Name.Contains("Map");
                    }

                    return true;
                }

                return false;
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public XRelayCommand Browse
        {
            get
            {
                ProgramManager instance = BootStrapper.GetInstance<ProgramManager>();
                VariableBase variable = instance.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == VariableName);
                if (variable == null)
                {
                    return new XRelayCommand(delegate
                    {
                    });
                }

                if (variable is StringVariable)
                {
                    return new XRelayCommand(delegate
                    {
                        OpenFileDialog openFileDialog = new OpenFileDialog
                        {
                            Filter = (string.IsNullOrEmpty((variable as StringVariable).FileExtensionFilter) ? "All Files (*.*)|*.*" : (variable as StringVariable).FileExtensionFilter),
                            CheckFileExists = false,
                            CheckPathExists = false
                        };
                        bool? flag = openFileDialog.ShowDialog(Application.Current.MainWindow);
                        if (flag.HasValue && flag.Value)
                        {
                            Value = openFileDialog.FileName;
                        }
                    });
                }

                return new XRelayCommand(delegate
                {
                });
            }
        }

        private void VariableNames_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(_VariableName) && !string.IsNullOrEmpty(VariableNameBackup) && Variables.Contains(VariableNameBackup))
            {
                VariableName = VariableNameBackup;
            }
        }

        public StartupVariableSetting Clone()
        {
            return new StartupVariableSetting
            {
                VariableName = VariableName,
                Value = Value
            };
        }
    }
}
