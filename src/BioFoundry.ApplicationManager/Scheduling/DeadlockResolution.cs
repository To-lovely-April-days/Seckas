using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class DeadlockResolution
    {
        public string Name { get; set; }

        public string BarcodeOfPlate { get; set; }

        public WorkcellProcess Assay { get; set; }

        public PlateProcess PlateProcess { get; set; }

        public Instrument SourceInstrument { get; set; }

        public string SourceNest { get; set; }

        public Instrument ResolutionInstrument { get; set; }

        public string ResolutionNest { get; set; }

        public PlateProcess ResolutionPlateProcess { get; set; }

        public DeadlockResolution(InstrumentProcess currentProcess, InstrumentProcess resolutionProcess, Process nextProcess, WorkcellProcess assay)
        {
            ResolutionPlateProcess = new PlateProcess();
            ResolutionPlateProcess.SubProcesses.Add(currentProcess);
            ResolutionPlateProcess.SubProcesses.Add(resolutionProcess);
            ResolutionPlateProcess.SubProcesses.Add(nextProcess);
        }
    }
}
