using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Telerik.Windows.Controls.GanttView;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class RecurrenceTask : GanttTask
    {
        private Brush BackgroundPrivate;

        public IList<GanttTask> Recurrences { get; private set; }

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

        public RecurrenceTask(DateTime start, DateTime end, string title)
            : base(start, end, title)
        {
            Recurrences = new ObservableCollection<GanttTask>();
            base.Description = ToString();
        }

        public override string ToString()
        {
            return $"{base.Title} {base.Start}-{base.End}";
        }
    }
}
