using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class PlateMoveMessage : Message
    {
        private PlateEventType MovementTypePrivate = PlateEventType.Undefined;

        public string SourceInstrumentName { get; set; }

        public string SourceNestName { get; set; }

        public string DestinationInstrumentName { get; set; }

        public string DestinationNestName { get; set; }

        public string Barcode { get; set; }

        public string WorkcellProcess { get; set; }

        public string PlateProcess { get; set; }

        public PlateEventType MovementType
        {
            get
            {
                return MovementTypePrivate;
            }
            set
            {
                if (MovementTypePrivate != value)
                {
                    MovementTypePrivate = value;
                }
            }
        }

        public PlateMoveMessage(object sender, string sourceInstrumentName, string sourceNestName, string destinationInstrumentName, string destinationNestName, string barcode, string workcellProcess, string plateProcess)
            : base(sender)
        {
            SourceInstrumentName = sourceInstrumentName;
            SourceNestName = sourceNestName;
            DestinationInstrumentName = destinationInstrumentName;
            DestinationNestName = destinationNestName;
            Barcode = barcode;
            WorkcellProcess = workcellProcess;
            PlateProcess = plateProcess;
        }
    }
}
