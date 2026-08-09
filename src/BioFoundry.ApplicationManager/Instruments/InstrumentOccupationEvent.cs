using BioFoundry.ApplicationManager.Processes;
using BioFoundry.ApplicationManager.Scheduling;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using Newtonsoft.Json;
using ScheduleLib.GanttChart;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Instruments
{
    public class InstrumentOccupationEvent : IGanttTaskInfo
    {
        public const char HASH_SEPARATOR = ',';

        [XmlIgnore]
        [JsonIgnore]
        private InstrumentProcess _instrumentProcessObj;

        private TimeSpan _duration;

        protected string _name;

        private uint _brushColorAsArgb;

        private InstrumentOccupationEventType _eventType;

        protected DateTime _startTime;

        private string _instrumentProcess = "";

        protected Brush _brush;

        private const bool CONFLICT = true;

        private const bool NO_CONFLICT = false;

        private TimeSpan _advance = TimeSpan.FromSeconds(1.0);

        [XmlIgnore]
        [JsonIgnore]
        public int PlateIndex { get; set; }

        [XmlIgnore]
        [JsonIgnore]
        public PlateProcess PlateProcessObj { get; set; }

        public InstrumentProcess InstrumentProcessObj
        {
            get
            {
                return _instrumentProcessObj;
            }
            set
            {
                _instrumentProcessObj = value;
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public PoolProcess PoolProcessObj { get; set; }

        [XmlIgnore]
        [JsonIgnore]
        public bool IsPool
        {
            get
            {
                if (PooledInstrumentEvents != null)
                {
                    return PooledInstrumentEvents.Count != 0;
                }
                return false;
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public HoldDurationRange HoldDurationRange { get; set; }

        [XmlIgnore]
        [JsonIgnore]
        public TimeSpan Duration
        {
            get
            {
                return _duration;
            }
            set
            {
                _duration = value;
                this.InstrumentOccupationEventTimeChanged?.Invoke(this, new InstrumentOccupationEventTimeChangedArgs
                {
                    StartTime = _startTime,
                    Duration = _duration
                });
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public DateTime EndTime => StartTime + Duration;

        [XmlIgnore]
        [JsonIgnore]
        public string Name
        {
            get
            {
                if (_name == null)
                {
                    string text = "unknown";
                    text = (_name = ((EventType == InstrumentOccupationEventType.Get || EventType == InstrumentOccupationEventType.Put) ? ("(" + EventType.ToString() + ") " + InstrumentProcess) : ((!IsPool) ? InstrumentProcess : ("(Pool) " + CommonPoolInstrumentProcessName))));
                }
                return _name;
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public string ExtraToolTipInfo
        {
            get
            {
                string text = "unknown";
                if (EventType != InstrumentOccupationEventType.Get && EventType != 0)
                {
                    text = ((!IsPool) ? ("Inst.: " + InstrumentInstanceName) : ("Pool: " + string.Join(", ", PooledInstrumentEvents.Select((InstrumentOccupationEvent p) => p.InstrumentInstanceName).ToArray())));
                }
                else
                {
                    text = "Robot: ";
                    if (InstrumentProcessObj != null && InstrumentProcessObj.Instrument != null)
                    {
                        text += InstrumentProcessObj.Instrument.DesignatedRobot;
                    }
                }
                return text;
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public Brush Brush
        {
            get
            {
                return GetBrush();
            }
            set
            {
            }
        }

        [XmlIgnore]
        [JsonIgnore]
        public Color BrushColor
        {
            get
            {
                return Colorz.UIntToColor(_brushColorAsArgb);
            }
            set
            {
                _brushColorAsArgb = Colorz.ColorToUInt(value);
                _brush = null;
            }
        }

        [XmlElement("BrushColor")]
        [JsonProperty("BrushColor")]
        public uint BrushColorAsArgb
        {
            get
            {
                return _brushColorAsArgb;
            }
            set
            {
                _brushColorAsArgb = value;
                _brush = null;
            }
        }

        public List<InstrumentOccupationEvent> PooledInstrumentEvents { get; set; }

        public PooledInstrumentOccupationEvent PooledEvent { get; set; }

        public bool IsIncubateProcess { get; set; }

        public bool IsHoldProcess { get; set; }

        public InstrumentOccupationEventType EventType
        {
            get
            {
                return _eventType;
            }
            set
            {
                _eventType = value;
            }
        }

        public DateTime StartTime
        {
            get
            {
                return _startTime;
            }
            set
            {
                _startTime = value;
                if (IsPool)
                {
                    foreach (InstrumentOccupationEvent pooledInstrumentEvent in PooledInstrumentEvents)
                    {
                        pooledInstrumentEvent._startTime = value;
                    }
                }
                this.InstrumentOccupationEventTimeChanged?.Invoke(this, new InstrumentOccupationEventTimeChangedArgs
                {
                    StartTime = _startTime,
                    Duration = _duration
                });
            }
        }

        public long DurationTicks
        {
            get
            {
                return Duration.Ticks;
            }
            set
            {
                Duration = TimeSpan.FromTicks(value);
            }
        }

        public string Barcode { get; set; }

        public string InstrumentProcess
        {
            get
            {
                return _instrumentProcess;
            }
            set
            {
                _instrumentProcess = value;
                IsIncubateProcess = _instrumentProcess.Contains("Incubate");
                IsHoldProcess = _instrumentProcess.Contains("Hold");
            }
        }

        public string PlateProcess { get; set; }

        public string WorkcellProcess { get; set; }

        public string InstrumentInstanceName { get; set; }

        public string InstrumentName { get; set; }

        public string CommonPoolInstrumentProcessName { get; set; }

        public bool LockedToPrior { get; set; }

        public event EventHandler<InstrumentOccupationEventTimeChangedArgs> InstrumentOccupationEventTimeChanged;

        public void ShiftStartTime(TimeSpan timeSpan)
        {
            StartTime += timeSpan;
            if (!IsPool)
            {
                return;
            }
            foreach (InstrumentOccupationEvent pooledInstrumentEvent in PooledInstrumentEvents)
            {
                pooledInstrumentEvent.StartTime += timeSpan;
            }
        }

        public Color[] GetBrushColors()
        {
            if (!IsPool)
            {
                return new Color[1] { BrushColor };
            }
            List<Color> list = new List<Color>();
            foreach (InstrumentOccupationEvent pooledInstrumentEvent in PooledInstrumentEvents)
            {
                UpdateBrushColor(pooledInstrumentEvent, null);
                list.Add(pooledInstrumentEvent.BrushColor);
            }
            return list.ToArray();
        }

        public virtual Brush GetBrush()
        {
            if (_brush == null)
            {
                if (!IsPool)
                {
                    _brush = new SolidColorBrush(BrushColor);
                }
                else
                {
                    Color[] brushColors = GetBrushColors();
                    GradientStopCollection gradientStopCollection = new GradientStopCollection();
                    int num = 0;
                    Color[] array = brushColors;
                    foreach (Color color in array)
                    {
                        gradientStopCollection.Add(new GradientStop
                        {
                            Color = color,
                            Offset = num
                        });
                        num++;
                    }
                    _brush = new LinearGradientBrush(gradientStopCollection);
                }
            }
            return _brush;
        }

        protected InstrumentOccupationEvent(InstrumentOccupationEvent src)
        {
            Barcode = src.Barcode;
            InstrumentProcess = src.InstrumentProcess;
            PlateProcess = src.PlateProcess;
            WorkcellProcess = src.WorkcellProcess;
            InstrumentInstanceName = src.InstrumentInstanceName;
            InstrumentName = src.InstrumentName;
            CommonPoolInstrumentProcessName = src.CommonPoolInstrumentProcessName;
            if (src.IsPool && src.PooledInstrumentEvents != null)
            {
                PooledInstrumentEvents = new List<InstrumentOccupationEvent>();
                foreach (InstrumentOccupationEvent pooledInstrumentEvent in src.PooledInstrumentEvents)
                {
                    PooledInstrumentEvents.Add(new InstrumentOccupationEvent(pooledInstrumentEvent));
                }
            }
            if (IsHoldProcess = src.IsHoldProcess)
            {
                HoldDurationRange = new HoldDurationRange
                {
                    Min = src.HoldDurationRange.Min,
                    Max = src.HoldDurationRange.Max
                };
            }
            BrushColorAsArgb = src.BrushColorAsArgb;
            StartTime = src.StartTime;
            EventType = src.EventType;
            Duration = src.Duration;
            LockedToPrior = src.LockedToPrior;
        }

        public InstrumentOccupationEvent Clone()
        {
            return new InstrumentOccupationEvent(this);
        }

        public override string ToString()
        {
            return WorkcellProcess + "/" + PlateProcess + "/" + InstrumentInstanceName + "/" + InstrumentProcess + "/" + EventType.ToString() + "/[" + Barcode + "]/'" + StartTime.ToString() + "'/'" + EndTime.ToString() + "'";
        }

        public static void UpdateBrushColor(InstrumentOccupationEvent ev, IEnumerable<Instrument> availableRobots)
        {
            if ((ev.BrushColorAsArgb != 0 && !(ev.BrushColor == Colors.Black)) || ev.InstrumentProcessObj == null || ev is InstrumentExclusionEvent)
            {
                return;
            }
            if (availableRobots != null && (ev.EventType == InstrumentOccupationEventType.Get || ev.EventType == InstrumentOccupationEventType.Put))
            {
                Instrument instrument = availableRobots.FirstOrDefault((Instrument r) => r.Name == ev.InstrumentProcessObj.Instrument.DesignatedRobot);
                if (instrument != null)
                {
                    ev.BrushColor = (instrument.ColorBrush as SolidColorBrush).Color;
                }
                return;
            }
            if (ev.IsPool)
            {
                Trace.WriteLine(from s in ev.GetBrushColors()
                                select s.ToString());
                return;
            }
            InstrumentProcess instrumentProcessObj = ev.InstrumentProcessObj;
            if (instrumentProcessObj != null)
            {
                SolidColorBrush solidColorBrush = instrumentProcessObj.Instrument.ColorBrush as SolidColorBrush;
                if (solidColorBrush != null)
                {
                    ev.BrushColor = solidColorBrush.Color;
                }
            }
        }

        public InstrumentOccupationEvent()
        {
        }

        public bool Overlaps(InstrumentOccupationEvent otherEvent, out TimeSpan advanceToResolve)
        {
            advanceToResolve = EndTime - otherEvent.StartTime + _advance;
            try
            {
                if (EndTime < otherEvent.StartTime)
                {
                    return false;
                }
                if (StartTime > otherEvent.EndTime)
                {
                    return false;
                }
                if (otherEvent is InstrumentExclusionEvent)
                {
                    return true;
                }
                if (IsIncubateProcess || otherEvent.IsIncubateProcess || IsHoldProcess || otherEvent.IsHoldProcess)
                {
                    return false;
                }
                if (otherEvent.InstrumentProcessObj != null && InstrumentProcessObj != null)
                {
                    if ((EventType == InstrumentOccupationEventType.Get || EventType == InstrumentOccupationEventType.Put) && (otherEvent.EventType == InstrumentOccupationEventType.Get || otherEvent.EventType == InstrumentOccupationEventType.Put))
                    {
                        string designatedRobot = InstrumentProcessObj.Instrument.DesignatedRobot;
                        string designatedRobot2 = InstrumentProcessObj.Instrument.DesignatedRobot;
                        if (designatedRobot == designatedRobot2)
                        {
                            return true;
                        }
                    }
                    if (InstrumentProcessObj.InstrumentInstanceName != otherEvent.InstrumentProcessObj.InstrumentInstanceName)
                    {
                        return false;
                    }
                }
            }
            catch (Exception source)
            {
                ExceptionDispatchInfo.Capture(source).Throw();
            }
            return true;
        }

        [Obsolete]
        public bool Overlaps(InstrumentOccupationEvent otherEvent)
        {
            try
            {
                if (otherEvent.InstrumentProcessObj != null)
                {
                    _ = otherEvent.InstrumentProcessObj;
                    if (InstrumentProcessObj != null && (EventType == InstrumentOccupationEventType.Run || otherEvent.EventType == InstrumentOccupationEventType.Run))
                    {
                        if (InstrumentProcessObj.Category == ProcessCategory.Incubate || otherEvent.InstrumentProcessObj.Category == ProcessCategory.Incubate)
                        {
                            return false;
                        }
                        if (InstrumentProcessObj.InstrumentInstanceName != otherEvent.InstrumentProcessObj.InstrumentInstanceName)
                        {
                            return false;
                        }
                    }
                }
                if (EndTime < otherEvent.StartTime)
                {
                    return false;
                }
                if (StartTime > otherEvent.EndTime)
                {
                    return false;
                }
                _ = otherEvent.InstrumentProcessObj;
                if (((EventType != InstrumentOccupationEventType.Get && EventType != 0) || (otherEvent.EventType != InstrumentOccupationEventType.Get && otherEvent.EventType != 0)) && EventType != otherEvent.EventType)
                {
                    return false;
                }
                if (StartTime >= otherEvent.StartTime && StartTime <= otherEvent.EndTime)
                {
                    return true;
                }
                if (EndTime >= otherEvent.StartTime && EndTime <= otherEvent.EndTime)
                {
                    return true;
                }
                if (StartTime <= otherEvent.StartTime && EndTime >= otherEvent.EndTime)
                {
                    return true;
                }
                if (StartTime >= otherEvent.StartTime && EndTime <= otherEvent.EndTime)
                {
                    return true;
                }
            }
            catch (Exception source)
            {
                ExceptionDispatchInfo.Capture(source).Throw();
            }
            return false;
        }

        public static IEnumerable<InstrumentOccupationEvent> CloneCollection(IEnumerable<InstrumentOccupationEvent> events)
        {
            List<InstrumentOccupationEvent> list = new List<InstrumentOccupationEvent>();
            foreach (InstrumentOccupationEvent @event in events)
            {
                list.Add(new InstrumentOccupationEvent(@event));
            }
            return list;
        }

        public static void ShiftStartTimes(TimeSpan timeSpan, IEnumerable<InstrumentOccupationEvent> eventsInfo)
        {
            foreach (InstrumentOccupationEvent item in eventsInfo)
            {
                item.ShiftStartTime(timeSpan);
            }
        }

        public static void ResetStartTimes(DateTime newStartTime, IEnumerable<InstrumentOccupationEvent> eventsInfo)
        {
            DateTime startTime = newStartTime;
            foreach (InstrumentOccupationEvent item in eventsInfo)
            {
                item.StartTime = startTime;
                startTime += item.Duration;
            }
        }

        public static bool TestOrResolveOverlaps(IEnumerable<IGanttTaskInfo> taskInfos, bool resolve, bool exceptionOnOverlap)
        {
            if (taskInfos.Count() < 2)
            {
                return false;
            }
            DateTime dateTime = taskInfos.ElementAt(0).StartTime + taskInfos.ElementAt(0).Duration;
            for (int i = 1; i < taskInfos.Count(); i++)
            {
                IGanttTaskInfo ganttTaskInfo = taskInfos.ElementAt(i);
                if (ganttTaskInfo.StartTime < dateTime)
                {
                    string text = "An overlap was detected between element [" + (i - 1) + "] and element [" + i + "]";
                    if (exceptionOnOverlap)
                    {
                        throw new InvalidOperationException(text + ".");
                    }
                    if (!resolve)
                    {
                        return true;
                    }
                    InstrumentOccupationEvent instrumentOccupationEvent = ganttTaskInfo as InstrumentOccupationEvent;
                    if (instrumentOccupationEvent == null)
                    {
                        throw new InvalidOperationException(text + ", which could not be resolved because the elements can not be edited.");
                    }
                    instrumentOccupationEvent.StartTime = dateTime;
                    dateTime += instrumentOccupationEvent.Duration;
                }
            }
            return false;
        }

        public static void NullUnusedObjects(InstrumentOccupationEvent ioe)
        {
            if (ioe != null)
            {
                ioe.InstrumentProcessObj = null;
                ioe.PlateProcessObj = null;
                ioe.PoolProcessObj = null;
                ioe.PooledEvent = null;
            }
        }

        public static void NullUnusedObjects(IEnumerable<InstrumentOccupationEvent> eventsInfo)
        {
            if (eventsInfo == null)
            {
                return;
            }
            foreach (InstrumentOccupationEvent item in eventsInfo)
            {
                NullUnusedObjects(item);
                if (item.PooledEvent != null)
                {
                    NullUnusedObjects(item.PooledEvent);
                }
                NullUnusedObjects(item.PooledInstrumentEvents);
            }
        }
    }
}
