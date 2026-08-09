using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public interface ITimeBlock : ICloneable
    {
        DateTime Start { get; set; }

        DateTime End { get; set; }

        object Tag { get; set; }
    }
}
