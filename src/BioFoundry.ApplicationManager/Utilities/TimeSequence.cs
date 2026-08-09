using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class TimeSequence<T> where T : ITimeBlock
    {
        public static bool TraceOn { get; set; }

        public TimeSequence()
        {
        }

        public TimeSequence(IEnumerable<T> timeBlocks)
        {
            foreach (T timeBlock in timeBlocks)
            {
                this.Add(timeBlock);
            }
        }

        public TimeSequence(TimeSequence<T> timeSequence, TimeSpan timeSpan)
        {
            for (int i = 0; i < timeSequence.Count; i++)
            {
                T t = timeSequence[i];
                T timeBlock = (T)((object)t.Clone());
                timeBlock.Start += timeSpan;
                timeBlock.End += timeSpan;
                this.Add(timeBlock);
            }
        }

        public void Clear()
        {
            this._sequence.Clear();
        }

        public DateTime Start
        {
            get
            {
                if (this.Count == 0)
                {
                    throw new InvalidOperationException("There is no start time for an empty sequence.");
                }
                T t = this[0];
                return t.Start;
            }
        }

        public int Count
        {
            get
            {
                return this._sequence.Count;
            }
        }

        public T this[int index]
        {
            get
            {
                return this._sequence[index];
            }
        }

        public static string ToString(ITimeBlock timeBlock)
        {
            return timeBlock.Start.ToString() + " - " + timeBlock.End.ToString();
        }

        private int TestOverlap(T timeBlock, TimeSpan timeOffset, out int insertIndex)
        {
            T timeBlock2 = (T)((object)timeBlock.Clone());
            timeBlock2.Start += timeOffset;
            timeBlock2.End += timeOffset;
            return this.TestOverlap(timeBlock2, out insertIndex);
        }

        public int TestOverlap(T timeBlock, out int insertIndex)
        {
            insertIndex = this._sequence.Count;
            if (timeBlock.End <= timeBlock.Start)
            {
                throw new InvalidOperationException("The TimeBlock End is less than or equal to the Start.");
            }
            for (int i = 0; i < this._sequence.Count; i++)
            {
                DateTime end = timeBlock.End;
                T t = this._sequence[i];
                if (end <= t.Start)
                {
                    insertIndex = i;
                    break;
                }
                if (TimeBlock.IsOverlap(this._sequence[i], timeBlock))
                {
                    insertIndex = -1;
                    return i;
                }
            }
            return -1;
        }

        public int[] GetAllOverlaps(T timeBlock)
        {
            List<int> list = new List<int>();
            if (timeBlock.End <= timeBlock.Start)
            {
                throw new InvalidOperationException("The TimeBlock End is less than or equal to the Start.");
            }
            for (int i = 0; i < this._sequence.Count; i++)
            {
                if (TimeBlock.IsOverlap(this._sequence[i], timeBlock))
                {
                    list.Add(i);
                }
                else if (list.Any<int>())
                {
                    break;
                }
            }
            return list.ToArray();
        }

        public int TryAdd(T timeBlock)
        {
            int index;
            int num = this.TestOverlap(timeBlock, TimeSpan.Zero, out index);
            if (num != -1)
            {
                return num;
            }
            this._sequence.Insert(index, timeBlock);
            return -1;
        }

        public void Add(T timeBlock)
        {
            int index;
            int num = this.TestOverlap(timeBlock, out index);
            if (num != -1)
            {
                throw new InvalidOperationException(string.Concat(new string[]
                {
                    "The time block parameter at ",
                    TimeSequence<T>.ToString(timeBlock),
                    " conflicts with the existing time block at index ",
                    num.ToString(),
                    ", ",
                    TimeSequence<T>.ToString(this._sequence[num])
                }));
            }
            this._sequence.Insert(index, timeBlock);
        }

        public TimeSpan TestFit(T timeBlock)
        {
            int num = 0;
            TimeSpan timeSpan = TimeSpan.Zero;
            for (; ; )
            {
                int num2 = this.TestOverlap(timeBlock, timeSpan, out num);
                if (num2 == -1)
                {
                    break;
                }
                T t = this._sequence[num2];
                timeSpan = t.End - timeBlock.Start;
                Trace.WriteLineIf(TimeSequence<T>.TraceOn, string.Concat(new string[]
                {
                    "The time block parameter at ",
                    TimeSequence<T>.ToString(timeBlock),
                    " conflicts with the existing time block at index ",
                    num2.ToString(),
                    ", ",
                    TimeSequence<T>.ToString(this._sequence[num2]),
                    " by ",
                    timeSpan.ToString()
                }));
            }
            Trace.WriteLineIf(TimeSequence<T>.TraceOn, "The time block parameter at " + TimeSequence<T>.ToString(timeBlock) + " will fit with offset time " + timeSpan.ToString());
            return timeSpan;
        }

        public TimeSpan TestFit(TimeSequence<T> timeSequence)
        {
            Trace.WriteLineIf(TimeSequence<T>.TraceOn, "TestFit sequence");
            TimeSpan timeSpan = TimeSpan.Zero;
            TimeSpan timeSpan2;
            TimeSpan timeSpan3;
            do
            {
                timeSpan2 = TimeSpan.Zero;
                TimeSequence<T> timeSequence2 = new TimeSequence<T>(timeSequence, timeSpan);
                bool traceOn = TimeSequence<T>.TraceOn;
                string str = "  TestFit try sequence offset = ";
                timeSpan3 = timeSpan;
                Trace.WriteLineIf(traceOn, str + timeSpan3.ToString());
                for (int i = 0; i < timeSequence2.Count; i++)
                {
                    timeSpan2 = this.TestFit(timeSequence2[i]);
                    bool traceOn2 = TimeSequence<T>.TraceOn;
                    string str2 = "  TestFit offset result = ";
                    timeSpan3 = timeSpan2;
                    Trace.WriteLineIf(traceOn2, str2 + timeSpan3.ToString());
                    if (timeSpan2 != TimeSpan.Zero)
                    {
                        timeSpan += timeSpan2;
                        break;
                    }
                }
            }
            while (!(timeSpan2 == TimeSpan.Zero));
            bool traceOn3 = TimeSequence<T>.TraceOn;
            string str3 = "  TestFit final offset = ";
            timeSpan3 = timeSpan;
            Trace.WriteLineIf(traceOn3, str3 + timeSpan3.ToString());
            return timeSpan;
        }

        public void Merge(TimeSequence<T> timeSequence, TimeSpan newOffset)
        {
            TimeSequence<T> timeSequence2 = new TimeSequence<T>(timeSequence, newOffset);
            for (int i = 0; i < timeSequence2.Count; i++)
            {
                this.Add(timeSequence2[i]);
            }
        }

        public void OR(T timeBlock)
        {
            int[] allOverlaps = this.GetAllOverlaps(timeBlock);
            T timeBlock2 = (T)((object)timeBlock.Clone());
            if (allOverlaps.Any<int>())
            {
                DateTime start = timeBlock2.Start;
                T t = this._sequence[allOverlaps[0]];
                if (start > t.Start)
                {
                    t = this._sequence[allOverlaps[0]];
                    timeBlock2.Start = t.Start;
                }
                DateTime end = timeBlock2.End;
                t = this._sequence[allOverlaps[allOverlaps.Length - 1]];
                if (end < t.End)
                {
                    t = this._sequence[allOverlaps[allOverlaps.Length - 1]];
                    timeBlock2.End = t.End;
                }
                for (int i = 0; i < allOverlaps.Length; i++)
                {
                    this._sequence.RemoveAt(allOverlaps[0]);
                }
            }
            this.Add(timeBlock2);
        }

        public void OffsetTimes(TimeSpan offset)
        {
            foreach (T t in this._sequence)
            {
                T t2 = t;
                t2.Start += offset;
                t2.End += offset;
            }
        }

        public override string ToString()
        {
            return string.Join(",", (from s in this._sequence
                                     select TimeSequence<T>.ToString(s)).ToArray<string>());
        }

        protected IList<T> _sequence = new List<T>();
    }
}
