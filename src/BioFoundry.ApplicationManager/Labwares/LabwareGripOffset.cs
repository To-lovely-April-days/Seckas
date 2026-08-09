using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Labwares
{

    public class LabwareGripOffset
    {
        public double Z { get; set; }

        public static LabwareGripOffset Parse(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return new LabwareGripOffset();
            }
            if (!text.Contains(","))
            {
                return new LabwareGripOffset
                {
                    Z = double.Parse(text)
                };
            }
            string[] array = text.Split(',');
            LabwareGripOffset labwareGripOffset = new LabwareGripOffset();
            if (array.Length > 2)
            {
                labwareGripOffset.Z = double.Parse(array[2]);
            }
            return labwareGripOffset;
        }

        public override string ToString()
        {
            return Z.ToString();
        }
    }
}
