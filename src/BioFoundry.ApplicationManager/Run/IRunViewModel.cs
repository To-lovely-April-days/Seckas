using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Run
{
    public interface IRunViewModel
    {
        bool EnableLogging { get; set; }

        bool FastSimulation { get; set; }

        bool SimulationMode { get; set; }

        XRelayCommand<object> Run { get; }

        XRelayCommand Stop { get; }

        XRelayCommand Pause { get; }

        XRelayCommand StepForward { get; }

        XRelayCommand StepBack { get; }

        bool IsReadySetGo { get; }
    }
}
