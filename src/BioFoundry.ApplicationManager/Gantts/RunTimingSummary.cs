using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Gantts
{
    public class RunTimingSummary : BindableBase
    {
        private int PlatesStartedPrivate;

        private int PlatesCompletePrivate;

        private TimeSpan TickTimeMinimumPrivate;

        private TimeSpan TickTimeMaximumPrivate;

        private TimeSpan TickTimeAveragePrivate;

        private TimeSpan PlateDurationMinimumPrivate;

        private TimeSpan PlateDurationMaximumPrivate;

        private TimeSpan PlateDurationAveragePrivate;

        public int PlatesStarted
        {
            get
            {
                return PlatesStartedPrivate;
            }
            set
            {
             SetProperty(ref PlatesStartedPrivate, value);
            }
        }

        public int PlatesComplete
        {
            get
            {
                return PlatesCompletePrivate;
            }
            set
            {
              SetProperty(ref PlatesCompletePrivate, value);
            }
        }

        public TimeSpan TickTimeMinimum
        {
            get
            {
                return TickTimeMinimumPrivate;
            }
            set
            {
              SetProperty(ref TickTimeMinimumPrivate, value);
            }
        }

        public TimeSpan TickTimeMaximum
        {
            get
            {
                return TickTimeMaximumPrivate;
            }
            set
            {
              SetProperty(ref TickTimeMaximumPrivate, value);
            }
        }

        public TimeSpan TickTimeAverage
        {
            get
            {
                return TickTimeAveragePrivate;
            }
            set
            {
               SetProperty(ref TickTimeAveragePrivate, value);
            }
        }

        public TimeSpan PlateDurationMinimum
        {
            get
            {
                return PlateDurationMinimumPrivate;
            }
            set
            {
                SetProperty(ref PlateDurationMinimumPrivate, value);
            }
        }

        public TimeSpan PlateDurationMaximum
        {
            get
            {
                return PlateDurationMaximumPrivate;
            }
            set
            {
                SetProperty(ref PlateDurationMaximumPrivate, value);
            }
        }

        public TimeSpan PlateDurationAverage
        {
            get
            {
                return PlateDurationAveragePrivate;
            }
            set
            {
             SetProperty(ref PlateDurationAveragePrivate, value);
            }
        }

        public void Calculate(IEnumerable<PlateTimingData> rowSummaries)
        {
            IOrderedEnumerable<PlateTimingData> orderedEnumerable = rowSummaries.OrderBy((PlateTimingData r) => r.Start);
            TimeSpan timeSpan = TimeSpan.MaxValue;
            TimeSpan timeSpan2 = TimeSpan.MinValue;
            TimeSpan zero = TimeSpan.Zero;
            DateTime dateTime = DateTime.MaxValue;
            TimeSpan zero2 = TimeSpan.Zero;
            TimeSpan timeSpan3 = TimeSpan.MaxValue;
            TimeSpan timeSpan4 = TimeSpan.MinValue;
            int num = 0;
            int num2 = 0;
            int num3 = 0;
            foreach (PlateTimingData item in orderedEnumerable)
            {
                num++;
                TimeSpan time = item.Time;
                zero2 += time;
                if (timeSpan3 > time && item.Complete)
                {
                    timeSpan3 = time;
                }
                if (timeSpan4 < time)
                {
                    timeSpan4 = time;
                }
                if (item.Complete)
                {
                    num2++;
                }
                if (dateTime != DateTime.MaxValue)
                {
                    TimeSpan timeSpan5 = item.Start.Value - dateTime;
                    if (timeSpan5 < timeSpan)
                    {
                        timeSpan = timeSpan5;
                    }
                    if (timeSpan5 > timeSpan2)
                    {
                        timeSpan2 = timeSpan5;
                    }
                    zero += timeSpan5;
                }
                dateTime = item.Start.Value;
                num3++;
            }
            if (num3 == 1)
            {
                TickTimeAverage = TimeSpan.Zero;
            }
            else
            {
                TickTimeAverage = TimeSpan.FromMinutes(zero.TotalMinutes / (double)(num3 - 1));
            }
            TickTimeMaximum = timeSpan2;
            TickTimeMinimum = timeSpan;
            if (num3 == 0)
            {
                PlateDurationAverage = TimeSpan.Zero;
            }
            else
            {
                PlateDurationAverage = TimeSpan.FromMinutes(zero2.TotalMinutes / (double)num3);
            }
            PlateDurationMaximum = timeSpan4;
            PlateDurationMinimum = timeSpan3;
            PlatesStarted = num;
            PlatesComplete = num2;
        }
    }
}
