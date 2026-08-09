using BioFoundry.ApplicationManager.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thermo.MultiDropCombi.Driver.Messages
{
    public class VolumeTransferMessage : Message
    {


        public double VolumeInMicroLiters { get; set; }



        public string SourceIdentifier { get; set; }



        public string DestinationIdentifier { get; set; }



        public string InstrumentIdentifier { get; set; }



        public bool Error { get; set; }



        public string Details { get; set; }



        public VolumeTransferMessage(object sender, double volumeInMicroLiters, string sourceIdentifier, string destinationIdentifier, string instrumentIdentifer) : base(sender)
        {
            this.VolumeInMicroLiters = volumeInMicroLiters;
            this.SourceIdentifier = sourceIdentifier;
            this.DestinationIdentifier = destinationIdentifier;
            this.InstrumentIdentifier = instrumentIdentifer;
            this.Error = false;
            this.Details = string.Empty;
        }
    }
}
