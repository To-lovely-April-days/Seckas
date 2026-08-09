using BioFoundry.ApplicationManager.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thermo.MultiDropCombi.Driver.Messages
{
    public class DispenseAllColumnsMessage : Message
    {


        public double VolumeInMicroLiters { get; set; }



        public int StartColumn { get; set; }



        public int Columns { get; set; }



        public string Labware { get; set; }


        public bool Error { get; set; }



        public string Details { get; set; } = string.Empty;


        public DispenseAllColumnsMessage(object sender) : base(sender)
        {
        }
    }
}
