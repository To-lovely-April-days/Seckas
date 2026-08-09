using BioFoundry.Base.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Utilities
{
    public class TimeBlock : ITimeBlock, ICloneable
    {
        public DateTime Start { get; set; }

        public DateTime End { get; set; }

        public object Tag { get; set; }

        public TimeBlock()
        {
        }

        public TimeBlock(ITimeBlock timeBlock)
        {
            this.Start = timeBlock.Start;
            this.End = timeBlock.End;
            this.Tag = timeBlock.Tag;
        }

        public object Clone()
        {
            return new TimeBlock
            {
                End = this.End,
                Start = this.Start,
                Tag = this.Tag
            };
        }

        public static bool IsOverlap(ITimeBlock timeBlockA, ITimeBlock timeBlockB)
        {
            return timeBlockA.Start < timeBlockB.End && timeBlockB.Start < timeBlockA.End;
        }

        public static void OverlapTestValidation()
        {
            DateTime now = DateTime.Now;
            now.AddSeconds(10.0);
            now.AddSeconds(20.0);
            TimeBlock timeBlock = new TimeBlock
            {
                Start = now,
                End = now + TimeSpan.FromMinutes(10.0)
            };
            TimeBlock timeBlockB = new TimeBlock
            {
                Start = timeBlock.Start,
                End = timeBlock.End
            };
            if (!TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("Perfect overlap failed.");
            }
            timeBlockB = new TimeBlock
            {
                Start = timeBlock.End,
                End = timeBlock.End + TimeSpan.FromMinutes(10.0)
            };
            if (TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("No overlap, end and start the same failed.");
            }
            timeBlockB = new TimeBlock
            {
                Start = timeBlock.Start - TimeSpan.FromMinutes(10.0),
                End = timeBlock.Start
            };
            if (TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("No overlap, end and start the same, reversed failed.");
            }
            timeBlockB = new TimeBlock
            {
                Start = timeBlock.End + TimeSpan.FromMinutes(1.0),
                End = timeBlock.End + TimeSpan.FromMinutes(11.0)
            };
            if (TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("No overlap, A before B failed.");
            }
            timeBlockB = new TimeBlock
            {
                Start = timeBlock.Start - TimeSpan.FromMinutes(11.0),
                End = timeBlock.Start - TimeSpan.FromMinutes(1.0)
            };
            if (TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("No overlap, B before A failed.");
            }
            timeBlockB = new TimeBlock
            {
                Start = timeBlock.Start + TimeSpan.FromMinutes(5.0),
                End = timeBlock.End + TimeSpan.FromMinutes(5.0)
            };
            if (!TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("Overlap, A before B failed.");
            }
            timeBlockB = new TimeBlock
            {
                Start = timeBlock.Start - TimeSpan.FromMinutes(5.0),
                End = timeBlock.End + TimeSpan.FromMinutes(5.0)
            };
            if (!TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("Overlap, A inside B failed.");
            }
            timeBlockB = new TimeBlock
            {
                Start = timeBlock.Start + TimeSpan.FromMinutes(2.0),
                End = timeBlock.End - TimeSpan.FromMinutes(2.0)
            };
            if (!TimeBlock.IsOverlap(timeBlock, timeBlockB))
            {
                throw new InvalidOperationException("Overlap, B inside A failed.");
            }
        }
    }
}
