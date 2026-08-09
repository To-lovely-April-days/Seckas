using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls.GanttView;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class GanttIndividualProcessRecord : GanttTask
    {
        private Brush BackgroundPrivate = new SolidColorBrush(Colors.Green);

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

        public GanttIndividualProcessRecord()
        {
        }

        public GanttIndividualProcessRecord(DateTime startTime, DateTime endTime)
            : base(startTime, endTime)
        {
        }
    }
}
