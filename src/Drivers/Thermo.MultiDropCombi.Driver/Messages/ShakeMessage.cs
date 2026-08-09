using BioFoundry.ApplicationManager.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thermo.MultiDropCombi.Driver.Messages
{
    public class ShakeMessage : Message
    {


        public double TimeInSeconds { get; set; }



        public double DistanceInMM { get; set; }



        public double SpeedInHz { get; set; }



        public bool Error { get; set; }



        public string Details { get; set; } = string.Empty;



        public ShakeMessage(object sender) : base(sender)
        {
        }
    }
}
