using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Scheduling
{
    public class TimeHolder
    {
        private DateTime TimePrivate = Clock.Get().Now;

        public DateTime Time
        {
            get
            {
                return TimePrivate;
            }
            set
            {
                if (TimePrivate != value)
                {
                    TimePrivate = value;
                }
            }
        }
    }
}
