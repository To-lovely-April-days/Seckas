using BioFoundry.ApplicationManager.Variables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class VariableNameHelper
    {
        public const string EstimatedDurationVariableName = "Estimated Process Duration (sec)";
         
        public static string CurrentRunIdVariable => "Current Run ID";

        private static string _CurrentWorkcellProcessVariableName;
        public static string CurrentWorkcellProcessVariableName
        {
            get
            {
                if (string.IsNullOrEmpty(_CurrentWorkcellProcessVariableName))
                {
                    if (BootStrapCache.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "CurrentWorkcellProcess"))
                    {
                        _CurrentWorkcellProcessVariableName = "CurrentWorkcellProcess";
                    }
                    else
                    {
                        _CurrentWorkcellProcessVariableName = "Current Workcell Process";
                    }
                }
                return _CurrentWorkcellProcessVariableName;
            }
        }

        private static string _CurrentPlateProcessVariableName;
        public static string CurrentPlateProcessVariableName
        {
            get
            {
                if (string.IsNullOrEmpty(_CurrentPlateProcessVariableName))
                {
                    if (BootStrapCache.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "CurrentPlateProcess"))
                    {
                        _CurrentPlateProcessVariableName = "CurrentPlateProcess";
                    }
                    else
                    {
                        _CurrentPlateProcessVariableName = "Current Plate Process";
                    }
                }
                return _CurrentPlateProcessVariableName;
            }
        }

        private static string _BarcodeOfPlateInProcess;
        public static string BarcodeOfPlateInProcess
        {
            get
            {
                if (string.IsNullOrEmpty(_BarcodeOfPlateInProcess))
                {
                    if (BootStrapCache.ProgramManager.CurrentProgram.Variables.Any((VariableBase v) => v.Name == "BarcodeOfPlateInProcess"))
                    {
                        _BarcodeOfPlateInProcess = "BarcodeOfPlateInProcess";
                    }
                    else
                    {
                        _BarcodeOfPlateInProcess = "Barcode Of Plate In Process";
                    }
                }
                return _BarcodeOfPlateInProcess;
            }
        }

        public static string CurrentInstrumentProcessVariableName => "Current Instrument Process";

        public static void Reset()
        {
            _CurrentPlateProcessVariableName = string.Empty;
            _CurrentWorkcellProcessVariableName = string.Empty;
            _BarcodeOfPlateInProcess = string.Empty;
        }
    }
}
