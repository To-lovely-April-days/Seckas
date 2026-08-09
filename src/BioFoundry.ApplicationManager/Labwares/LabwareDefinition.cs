using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Labwares
{
    public class LabwareDefinition 
    {
        public string Name { get; set; }

        public string PartNumber { get; set; }

        public int Wells { get; set; }

        public double HeightInMm { get; set; }

        public double StackHeightInMm { get; set; }

        public LabwareGripOffset GripOffset { get; set; }

        public double LidHeight { get; set; }

        public bool IsLidded { get; set; }

        public double SealThickness { get; set; }

        public double LidGripOffset { get; set; }

        public double LiddedStackHeight { get; set; }

        public double LidPlacementOffset { get; set; }

        public LabwareDefinition()
        {
            GripOffset = new LabwareGripOffset();
        }
    }

}
