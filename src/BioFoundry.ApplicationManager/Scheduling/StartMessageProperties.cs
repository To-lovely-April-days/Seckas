using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class StartMessageProperties : PlateOperationMessageProperties
    {
        public TimeSpan EstimatedDuration { get; set; }

        public TimeHolder TimeHolder { get; set; }

        public StartMessageProperties(object sender, TimeSpan estimatedDuration, string endingInstrumentProcess, 
            string plateProcess, string workcellProcess, string instrumentInstanceName, 
            StartAndEndMessageBarcodeScheme barcodeSettingScheme, string barcode = "", string nestVariableName = "", TimeHolder timeHolder = null)
        {
            base.Barcode = barcode;
            EstimatedDuration = estimatedDuration;
            base.EndingInstrumentProcess = endingInstrumentProcess;
            base.PlateProcess = plateProcess;
            base.WorkcellProcess = workcellProcess;
            base.BarcodeSettingScheme = barcodeSettingScheme;
            base.NestVariableName = nestVariableName;
            base.InstrumentInstanceName = instrumentInstanceName;
            TimeHolder = timeHolder;
        }
    }
}
