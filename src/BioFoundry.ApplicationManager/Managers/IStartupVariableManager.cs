using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    public interface IStartupVariableManager
    {
        bool EditStartupVariables(IEnumerable<StartupVariableSetting> startupVariableSettings, Action<StartupVariableSetting> acceptChangesAction = null);
    }
}
