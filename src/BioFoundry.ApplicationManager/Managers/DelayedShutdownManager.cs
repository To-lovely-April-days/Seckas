using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    [Export]
    internal class DelayedShutdownManager
    {
        private ProgramManager ProgramManagerPrivate;

        private Dictionary<Instrument, DateTime> InstrumentsToShutDown = new Dictionary<Instrument, DateTime>();

        public ProgramManager ProgramManager
        {
            get
            {
                if (ProgramManagerPrivate == null)
                {
                    ProgramManagerPrivate = BootStrapper.GetInstance<ProgramManager>();
                }
                return ProgramManagerPrivate;
            }
        }

        public void Operate()
        {
            if (ProgramManager.CurrentProgram.IsRunning)
            {
                InstrumentsToShutDown.Clear();
                return;
            }
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                if (InstrumentsToShutDown.Keys.Contains(instrument) && instrument.HasBeenInitialized)
                {
                    DateTime dateTime = InstrumentsToShutDown[instrument];
                    if (DateTime.Now > dateTime)
                    {
                        instrument.HasBeenInitialized = false;
                        instrument.Shutdown();
                        InstrumentsToShutDown.Remove(instrument);
                    }
                }
            }
        }

        public void EnqueueInstrumentToShutdown(Instrument instrument)
        {
            TimeSpan shutdownDelay = instrument.ShutdownDelay;
            if (InstrumentsToShutDown.Keys.Contains(instrument))
            {
                InstrumentsToShutDown[instrument] = DateTime.Now + shutdownDelay;
            }
            else
            {
                InstrumentsToShutDown.Add(instrument, DateTime.Now + shutdownDelay);
            }
        }

        public void ShutdownAll()
        {
            if (ProgramManager.CurrentProgram == null)
            {
                return;
            }
            foreach (Instrument instrument in ProgramManager.CurrentProgram.Instruments)
            {
                if (InstrumentsToShutDown.Keys.Contains(instrument) && instrument.HasBeenInitialized)
                {
                    instrument.HasBeenInitialized = false;
                    instrument.Shutdown();
                    InstrumentsToShutDown.Remove(instrument);
                }
            }
        }
    }
}
