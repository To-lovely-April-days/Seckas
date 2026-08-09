using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class PlateOperationMessageProperties
    {
        public string Barcode { get; set; }

        public string NestVariableName { get; set; }

        public StartAndEndMessageBarcodeScheme BarcodeSettingScheme { get; set; }

        public string EndingInstrumentProcess { get; set; }

        public string PlateProcess { get; set; }

        public string WorkcellProcess { get; set; }

        public string InstrumentInstanceName { get; set; }
    }
}
