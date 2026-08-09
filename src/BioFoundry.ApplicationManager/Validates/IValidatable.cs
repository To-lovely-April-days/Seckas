using BioFoundry.ApplicationManager.Programes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BioFoundry.ApplicationManager.Validates
{
    public interface IValidatable
    {
        bool IsValid(Program program, ObservableCollection<ValidationError> errors);
    }
}
