using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Validates;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    public class ProcessValidationManager
    {
        [ImportMany]
        public ObservableCollection<ValidationRule<Process>> Rules { get; set; }

        public void Validate(Process process)
        {
            if (process.ValidationResults == null)
            {
                process.ValidationResults = new ObservableCollection<ValidationResult>();
            }
            process.ValidationResults.Clear();
            foreach (ValidationRule<Process> rule in Rules)
            {
                process.ValidationResults.Add(rule.Validate(process));
            }
            process.OnPropertyChanged("HasWarnings");
            process.OnPropertyChanged("HasErrors");
        }

        public void ValidateRecursive(Process process)
        {
            Validate(process);
            foreach (Process subProcess in process.SubProcesses)
            {
                ValidateRecursive(subProcess);
            }
        }
    }
}
