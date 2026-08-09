using BioFoundry.ApplicationManager.Instruments;
using System;
using System.Collections.Generic; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.LayoutModule.Models
{
    public class LayoutDragContainer
    {
        public IEnumerable<Instrument> Instruments { get; set; }

        public Action Callback { get; set; }

        public Func<Instrument, bool> IsValidDropTarget { get; set; }

        public LayoutDragContainer()
        {
            IsValidDropTarget = (Instrument w) => true;
            Callback = delegate
            {
            };
        }
    }
}
