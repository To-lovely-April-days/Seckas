using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Messages
{
    public class InstrumentEndMessage : TimingMessage
    {
        public List<string> PlatesOnInstrument { get; set; }

        public string CommandDescription { get; set; }

        public InstrumentEndMessage(object sender, DateTime time, string endingInstrumentProcess, string plateProcess, string workcellProcess, string instrumentInstanceName, string commandDescription, List<string> platesOnInstrument)
            : base(sender, time, endingInstrumentProcess, plateProcess, workcellProcess, instrumentInstanceName)
        {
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
            return $"Instrument End - {CommandDescription}, {base.Time}, {base.InstrumentProcess}.{base.PlateProcess}.{base.WorkcellProcess}, {text}";
        }
    }
}
