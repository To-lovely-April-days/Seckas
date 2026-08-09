using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BioFoundry.ApplicationManager.Commands
{
    public static class ProgramCommands
    {
        public static RoutedCommand Exit { get; private set; }

        public static RoutedCommand Run { get; private set; }

        public static RoutedCommand Pause { get; private set; }

        public static RoutedCommand Step { get; private set; }

        public static RoutedCommand StepBack { get; private set; }

        static ProgramCommands()
        {
            Exit = new RoutedCommand("Exit", typeof(ProgramCommands));
            Run = new RoutedCommand("Run", typeof(ProgramCommands));
            Pause = new RoutedCommand("Pause", typeof(ProgramCommands));
            Step = new RoutedCommand("Step", typeof(ProgramCommands));
            StepBack = new RoutedCommand("StepBack", typeof(ProgramCommands));
        }
    }
}
