using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class EndMessageProperties : PlateOperationMessageProperties
    {
        public EndMessageProperties(object sender, string endingInstrumentProcess, string plateProcess, string workcellProcess, string instrumentInstanceName, StartAndEndMessageBarcodeScheme barcodeSettingScheme, string barcode = "", string nestVariableName = "")
        {
            base.Barcode = barcode;
            base.EndingInstrumentProcess = endingInstrumentProcess;
            base.PlateProcess = plateProcess;
            base.WorkcellProcess = workcellProcess;
            base.BarcodeSettingScheme = barcodeSettingScheme;
            base.NestVariableName = nestVariableName;
            base.InstrumentInstanceName = instrumentInstanceName;
        }
    }
}
