using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace BioFoundry.ApplicationManager.Instruments
{
    public class InstrumentExclusionEvent : InstrumentOccupationEvent
    {
        public InstrumentExclusionEvent(DateTime startTime, TimeSpan duration, Color color)
        {
            _name = "InstrumentExclusionEvent";
            base.Barcode = "InstrumentExclusionEvent";
            base.InstrumentProcess = "InstrumentExclusionEvent";
            base.PlateProcess = "InstrumentExclusionEvent";
            base.WorkcellProcess = "InstrumentExclusionEvent";
            base.InstrumentInstanceName = "InstrumentExclusionEvent";
            base.InstrumentName = "InstrumentExclusionEvent";
            base.CommonPoolInstrumentProcessName = "InstrumentExclusionEvent";
            base.PooledInstrumentEvents = null;
            base.IsIncubateProcess = false;
            base.BrushColorAsArgb = Colorz.ColorToUInt(color);
            base.StartTime = startTime;
            base.EventType = InstrumentOccupationEventType.Run;
            base.Duration = duration;
            base.LockedToPrior = false;
        }
    }
}
