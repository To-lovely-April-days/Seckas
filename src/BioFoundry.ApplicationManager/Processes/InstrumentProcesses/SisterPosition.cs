using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Processes
{
    public class SisterPosition
    {
        public int StandardBlocks { get; set; }

        public int PoolTops { get; set; }

        public int PoolBottoms { get; set; }

        public double Offsets { get; set; }

        public double GetHeight()
        {
            return StandardBlocks * 142 + PoolTops * 40 + PoolBottoms * 40;
        }
    }
}
