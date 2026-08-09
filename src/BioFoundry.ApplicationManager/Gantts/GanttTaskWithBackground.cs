using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls.GanttView;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class GanttTaskWithBackground : GanttTask
    {
        private Brush BackgroundPrivate;

        public Brush Background
        {
            get
            {
                return BackgroundPrivate;
            }
            set
            {
                if (BackgroundPrivate != value)
                {
                    BackgroundPrivate = value;
                    OnPropertyChanged("Background");
                }
            }
        }

        public GanttTaskWithBackground(DateTime start, DateTime end, string title)
            : base(start, end, title)
        {
        }
    }
}
