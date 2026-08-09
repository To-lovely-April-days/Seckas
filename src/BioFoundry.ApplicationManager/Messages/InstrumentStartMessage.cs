using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class InstrumentStartMessage : TimingMessage
    {
        public List<string> PlatesOnInstrument { get; set; }

        public TimeSpan EstimatedDuration { get; set; }

        public string CommandDescription { get; set; }

        public InstrumentStartMessage(object sender, DateTime time, TimeSpan estimatedDuration, string instrumentProcess, string plateProcess, string workcellProcess, string instrumentInstanceName, string commandDescription, List<string> platesOnInstrument)
            : base(sender, time, instrumentProcess, plateProcess, workcellProcess, instrumentInstanceName)
        {
            EstimatedDuration = estimatedDuration;
            PlatesOnInstrument = new List<string>();
            foreach (string item in platesOnInstrument)
            {
                PlatesOnInstrument.Add(item);
            }
            CommandDescription = commandDescription;
        }

        public override string ToString()
        {
            string text = string.Empty;
            foreach (string item in PlatesOnInstrument)
            {
                text = text + item + "   ";
            }
            text = text.Trim();
            return $"Instrument Start - {CommandDescription}, {base.Time}, {EstimatedDuration}, {base.InstrumentProcess}.{base.PlateProcess}.{base.WorkcellProcess}, {text}";
        }
    }
}
