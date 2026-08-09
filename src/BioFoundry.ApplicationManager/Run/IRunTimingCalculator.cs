using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Run
{
    public interface IRunTimingCalculator
    {
        TimeSpan CalculateRunTime(WorkcellProcess workcellProcess, int numberOfPlates);
    }
}
