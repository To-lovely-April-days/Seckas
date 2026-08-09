using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using Telerik.Windows.Rendering;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class TimeLineRecurrenceContainer : Control, IDataContainer
    {
        private object dataItem;

        public object DataItem
        {
            get
            {
                return dataItem;
            }
            set
            {
                if (dataItem != value)
                {
                    dataItem = value;
                    TimeLineRecurrenceEventInfo timeLineRecurrenceEventInfo = DataItem as TimeLineRecurrenceEventInfo;
                    if (timeLineRecurrenceEventInfo != null)
                    {
                        base.DataContext = timeLineRecurrenceEventInfo.OriginalEvent;
                    }
                }
            }
        }

        public TimeLineRecurrenceContainer()
        {
            base.DefaultStyleKey = typeof(TimeLineRecurrenceContainer);
        }
    }
}
