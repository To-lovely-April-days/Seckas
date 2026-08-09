using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class BarcodeHolder
    {
        private ProgramManager ProgramManagerPrivate;

        private string BarcodePrivate;

        private string VariableNamePrivate;

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public string Barcode
        {
            get
            {
                return BarcodePrivate;
            }
            set
            {
                if (BarcodePrivate != value)
                {
                    BarcodePrivate = value;
                }
            }
        }

        public string VariableName
        {
            get
            {
                return VariableNamePrivate;
            }
            set
            {
                if (VariableNamePrivate != value)
                {
                    VariableNamePrivate = value;
                }
            }
        }

        public BarcodeHolder(string variableName)
        {
            VariableName = variableName;
        }

        public void SetBarcode()
        {
            string variableName = VariableName;
            if (variableName.Contains("<Robot/>"))
            {
                variableName = GetRobotWithPlateVariableName();
            }
            string text = (Barcode = (ProgramManager.CurrentProgram.Variables.Where((VariableBase v) => v.Name == variableName).FirstOrDefault() ?? throw new InvalidOperationException("Scheduler - Set Barcode - could not find variable named: " + variableName)).BaseValue);
        }

        private string GetRobotWithPlateVariableName()
        {
            string empty = string.Empty;
            foreach (string robotVariableName in from i in ProgramManager.CurrentProgram.Instruments
                                                 where i is IRobotInstrument
                                                 select "Plate On " + i.InstanceName)
            {
                VariableBase variableBase = ProgramManager.CurrentProgram.Variables.FirstOrDefault((VariableBase v) => v.Name == robotVariableName);
                if (variableBase != null && !string.IsNullOrEmpty(variableBase.BaseValue))
                {
                    return variableBase.Name;
                }
            }
            return empty;
        }
    }
}
