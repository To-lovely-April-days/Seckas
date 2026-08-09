using BioFoundry.ApplicationManager.Processes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class SetLabwareData
    {
        public WorkcellProcess Assay { get; set; }

        public Process PlateProcess { get; set; }

        public string VariableName { get; set; }

        public SetLabwareData(WorkcellProcess assay, Process plateProcess, string variableName)
        {
            Assay = assay;
            PlateProcess = plateProcess;
            VariableName = variableName;
        }
    }
}
