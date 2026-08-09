using BioFoundry.ApplicationManager.Validates;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public interface IValidatableProcess
    {
        ObservableCollection<ValidationResult> ValidationResults { get; set; }
    }
}
