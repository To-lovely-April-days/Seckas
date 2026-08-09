using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Variables
{
    [Serializable]
    public class Parameters : INotifyPropertyChanged
    {
        [XmlArray]
        public ObservableCollection<VariableBase> Variables { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public Parameters()
        {
            Variables = new ObservableCollection<VariableBase>();
            Variables.CollectionChanged += Variables_CollectionChanged;
        }

        public void DisposeOfEventSubscriptions()
        {
            if (Variables == null)
            {
                return;
            }
            Variables.CollectionChanged -= Variables_CollectionChanged;
            foreach (VariableBase variable in Variables)
            {
                variable.Dispose();
            }
        }

        private void Variables_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RaisePropertyChanged("Variables");
            if (e.NewItems == null)
            {
                return;
            }
            foreach (object newItem in e.NewItems)
            {
                VariableBase obj = newItem as VariableBase;
                obj.PropertyChanged -= Parameters_PropertyChanged;
                obj.PropertyChanged += Parameters_PropertyChanged;
            }
        }

        private void Parameters_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            RaisePropertyChanged("Variables." + e.PropertyName);
        }

        public T GetValue<T>(string name)
        {
            VariableBase variableBase = Variables.FirstOrDefault((VariableBase v) => v.Name == name);
            if (variableBase == null)
            {
                throw new InvalidOperationException("Could not find variable " + name);
            }
            if (variableBase is Variable<T>)
            {
                return (variableBase as Variable<T>).Value;
            }
            if (typeof(T) == typeof(int) && variableBase is Variable<double>)
            {
                return (T)(object)Convert.ToInt32((variableBase as Variable<double>).Value);
            }
            if (typeof(T) == typeof(string))
            {
                return (T)(object)variableBase.BaseValue;
            }
            return default(T);
        }

        public void SetValue<T>(string name, T value)
        {
            (Variables.FirstOrDefault((VariableBase v) => v.Name == name) ?? throw new InvalidOperationException("Could not find variable " + name)).BaseValue = value.ToString();
        }

        public T GetOrDefault<T>(string name, T value)
        {
            if (!Variables.Any((VariableBase v) => v.Name == name))
            {
                return value;
            }
            return GetValue<T>(name);
        }

        public void MapValue(string name, VariableBase variable)
        {
            Variables.Where((VariableBase v) => v.Name == name).First().BaseValue = variable.BaseValue;
        }

        public VariableBase Get(string name)
        {
            return Variables.FirstOrDefault((VariableBase v) => v.Name == name) ?? throw new InvalidOperationException("Could not find variable " + name);
        }

        protected virtual void RaisePropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public static Parameters Empty()
        {
            return new Parameters();
        }

        public Parameters Clone()
        {
            Parameters parameters = new Parameters();
            foreach (VariableBase variable in Variables)
            {
                parameters.Variables.Add(variable.Clone());
            }
            return parameters;
        }

        public void BackupValues()
        {
            foreach (VariableBase variable in Variables)
            {
                variable.BackupValue();
            }
        }

        public void RestoreValues()
        {
            foreach (VariableBase variable in Variables)
            {
                variable.RestoreValue();
            }
        }

        public bool IsTextAVariableReference(string text)
        {
            text = text.Trim();
            if (text.StartsWith("{"))
            {
                return text.EndsWith("}");
            }
            return false;
        }

        public bool IfTextIsVariableIsItValid(string text, Type variableType, out string errorMessage)
        {
            text = text.Trim();
            string text2 = "A variable reference must be a valid variable name surrounded by {} brackets.";
            errorMessage = string.Empty;
            if (text == null)
            {
                return true;
            }
            if (text.StartsWith("{"))
            {
                if (!text.EndsWith("}"))
                {
                    errorMessage = text2;
                    return false;
                }
                string name = text.Substring(1, text.Length - 2);
                if (variableType == null)
                {
                    if (!Variables.Any((VariableBase v) => v.Name == name))
                    {
                        errorMessage = text2;
                        return false;
                    }
                    return true;
                }
                if (!Variables.Any((VariableBase v) => v.GetType() == variableType && v.Name == name))
                {
                    errorMessage = text2;
                    return false;
                }
                return true;
            }
            return true;
        }

        public override string ToString()
        {
            if (Variables == null)
            {
                return base.ToString();
            }
            return string.Join(",", Variables.Select((VariableBase v) => v.Name + "=" + v.BaseValue));
        }
    }
}
