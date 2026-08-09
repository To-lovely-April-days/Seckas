using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public class PlateRecoveryItem
    {
        private List<InstrumentProcess> ProcessesWithThisBarcodePrivate = new List<InstrumentProcess>();
        public PlateRecoverySituation RecoverySituation { get; set; }
        public bool ReturnToStorage { get; set; }
        public string Barcode { get; set; }

        public List<InstrumentProcess> ProcessesWithThisBarcode
        {
            get
            {
                return ProcessesWithThisBarcodePrivate;
            }
            set
            {
                if (ProcessesWithThisBarcodePrivate != value)
                {
                    ProcessesWithThisBarcodePrivate = value;
                }
            }
        }

        public string LastDTColumnEntered { get; set; }

        public string NameOfEndColumnToClear { get; set; }

        public string NameOfStartColumnToLog { get; set; }

        public string TableName { get; set; }
    }
}
