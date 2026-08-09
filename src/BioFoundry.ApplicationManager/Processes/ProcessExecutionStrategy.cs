using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    [Serializable]
    public class ProcessExecutionStrategy
    {
        private Parameters ParametersPrivate;

        public string Name { get; set; }

        public string Description { get; set; }

        public Parameters Parameters
        {
            get
            {
                if (ParametersPrivate == null)
                {
                    ParametersPrivate = new Parameters();
                }
                return ParametersPrivate;
            }
            set
            {
                if (ParametersPrivate != value)
                {
                    ParametersPrivate = value;
                }
            }
        }

        public event EventHandler Changed;

        public ProcessExecutionStrategy Clone()
        {
            return new ProcessExecutionStrategy
            {
                Name = Name,
                Description = Description,
                Parameters = Cloner.CloneWithSerializer(Parameters)
            };
        }

        public void SubscribeToChanges()
        {
            foreach (VariableBase variable in Parameters.Variables)
            {
                variable.PropertyChanged -= variable_PropertyChanged;
                variable.PropertyChanged += variable_PropertyChanged;
            }
        }

        private void variable_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnChanged();
        }

        protected virtual void OnChanged()
        {
            if (this.Changed != null)
            {
                this.Changed(this, EventArgs.Empty);
            }
        }
    }
}
