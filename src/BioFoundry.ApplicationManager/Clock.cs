using BioFoundry.ApplicationManager.Managers;
using Prism.Mvvm;
using ScheduleLib.UISupport;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager
{
    [Export]
    public class Clock : BindableBase
    {
        protected ProgramManager ProgramManager;

        protected object Locker = new object();

        private bool IsRealTimePrivate;

        private double ThrottlePrivate = 1.0;

        private TimeSpan Offset = TimeSpan.FromSeconds(0.0);

        private DateTime TimeOfLastNowRequest = DateTime.Now;

        private DateTime NowPrivate;

        public bool NeedAFullLoopThroughSchedulerBeforeAdvancingAnyFurther;

        private ConcurrentDictionary<DateTime, DateTime> EventTimes = new ConcurrentDictionary<DateTime, DateTime>();

        private DateTime TimeOfLastJumpForward;

        private DateTime TimeOfLastDelay = DateTime.MinValue;

        private static Clock TheClock;

        public DateTime RunStartTime { get; set; }

        public TimeSpan RunTime => Now - RunStartTime;

        public bool IsRealTime
        {
            get
            {
                return IsRealTimePrivate;
            }
            private set
            {
                if (IsRealTimePrivate != value)
                {
                    IsRealTimePrivate = value;
                    if (!value)
                    {
                        Now = DateTime.Now;
                    }
                    RaisePropertyChanged("IsRealTime");
                }
            }
        }

        public bool FreezeClock { get; set; }

        public double Throttle
        {
            get
            {
                return ThrottlePrivate;
            }
            set
            {
                if (ThrottlePrivate != value)
                {
                    ThrottlePrivate = value;
                    IsRealTime = value == 1.0;
                    RaisePropertyChanged("Throttle");
                }
            }
        }

        public virtual DateTime Now
        {
            get
            {
                if (!IsRealTime || (ProgramManager.CurrentProgram != null && ProgramManager.CurrentProgram.IsInSimulationMode))
                {
                    return DateTime.Now + Offset;
                }
                TimeOfLastNowRequest = DateTime.Now;
                return TimeOfLastNowRequest;
            }
            private set
            {
                if (NowPrivate != value)
                {
                    NowPrivate = value;
                }
            }
        }

        public string DateTimeFormat => ProgramManager.CurrentProgram.LocalConfigurationManager.GetOrDefault("DefaultDateTimeFormat", "MM/dd/yyyy HH:mm:ss");

        public string NowString => Now.ToString(DateTimeFormat);

        internal void SetIsRealTime(bool value)
        {
            IsRealTime = value;
        }

        public Clock()
        {
            if (ProgramManager == null)
            {
                ProgramManager = BootStrapper.GetInstance<ProgramManager>();
            }
            IsRealTime = true;
        }

        public void AddEventTime(DateTime eventTime)
        {
            EventTimes.TryAdd(eventTime, eventTime);
        }

        public void AdvanceTowardsNextEvent()
        {
            NeedAFullLoopThroughSchedulerBeforeAdvancingAnyFurther = false;
            if (IsRealTime)
            {
                return;
            }
            DateTime now = Now;
            DateTime[] source = (from t in EventTimes.Keys
                                 where t > now
                                 orderby t
                                 select t).ToArray();
            if (source.Any())
            {
                DateTime dateTime = DateTime.Now + Offset;
                DateTime dateTime2 = source.First();
                TimeSpan timeSpan = TimeSpan.FromSeconds((DateTime.Now - TimeOfLastJumpForward).TotalSeconds * Throttle);
                bool flag = true;
                if (!IsMaxThrottle() && dateTime2 > dateTime + timeSpan + TimeSpan.FromSeconds(1.0))
                {
                    flag = false;
                    dateTime2 = dateTime + timeSpan;
                }
                Offset = dateTime2 - DateTime.Now;
                if (flag)
                {
                    DateTime[] array = EventTimes.Keys.ToArray();
                    foreach (DateTime dateTime3 in array)
                    {
                        if (dateTime3 <= dateTime2)
                        {
                            EventTimes.TryRemove(dateTime3, out var _);
                        }
                    }
                }
                TimeOfLastJumpForward = DateTime.Now;
            }
            else
            {
                DateTime dateTime4 = DateTime.Now + Offset;
                TimeSpan timeSpan2 = TimeSpan.FromSeconds((DateTime.Now - TimeOfLastJumpForward).TotalSeconds * Throttle);
                DateTime dateTime5 = dateTime4 + timeSpan2;
                Offset = dateTime5 - DateTime.Now;
                TimeOfLastJumpForward = DateTime.Now;
            }
        }

        public virtual void AdvanceSimulationTime(TimeSpan time)
        {
            TimeSpan.FromSeconds(time.TotalSeconds * Throttle);
            Offset += time;
        }

        [Obsolete]
        public virtual void AdvanceSimulationTime()
        {
        }

        public DateTime Parse(string text)
        {
            return DateTime.ParseExact(text, DateTimeFormat, null);
        }

        public bool TryParse(string text, out DateTime time)
        {
            return DateTime.TryParseExact(text, DateTimeFormat, null, DateTimeStyles.None, out time);
        }

        public void Reset(bool isRealTime)
        {
            RunStartTime = DateTime.Now;
            NowPrivate = DateTime.Now;
            TimeOfLastNowRequest = DateTime.Now;
            Offset = TimeSpan.FromSeconds(0.0);
            TimeOfLastJumpForward = DateTime.Now;
        }

        public void ForceAdvancementFromNonAsyncCommand(TimeSpan time)
        {
            if (IsRealTime)
            {
                Thread.Sleep(time);
                return;
            }
            Offset += time;
            if (!IsMaxThrottle())
            {
                Thread.Sleep(TimeSpan.FromSeconds(time.TotalSeconds / Throttle));
            }
        }

        public virtual void Delay(TimeSpan timeSpan)
        {
            if (IsRealTime)
            {
                Thread.Sleep(TimeSpan.FromSeconds(timeSpan.TotalSeconds));
                return;
            }
            lock (Locker)
            {
                if (IsMaxThrottle())
                {
                    Thread.Sleep(1);
                }
                else
                {
                    Thread.Sleep(TimeSpan.FromSeconds(timeSpan.TotalSeconds / Throttle));
                }
                TimeOfLastDelay = DateTime.Now;
            }
        }

        public void Delay(double milliSeconds)
        {
            Delay(TimeSpan.FromMilliseconds(milliSeconds));
        }

        private bool IsMaxThrottle()
        {
            return Throttle >= 9.9;
        }

        public static Clock Get()
        {
            if (TheClock == null)
            {
                TheClock = BootStrapper.GetInstance<Clock>();
            }
            return TheClock;
        }
    }
}
