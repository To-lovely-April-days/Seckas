using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public enum Evaluator
    {
        [Description("=")]
        Equal,
        [Description("≠")]
        NotEqual,
        [Description("<")]
        LessThan,
        [Description(">")]
        GreaterThan,
        [Description("≥")]
        GreaterThanOrEqual,
        [Description("≤")]
        LessThanOrEqual,
        [Description("contains")]
        Contains,
        [Description("starts with")]
        StartsWith,
        [Description("ends with")]
        EndsWith,
        [Description("after (time)")]
        After,
        [Description("before (time)")]
        Before,
        [Description("equals (time)")]
        SameTime
    }
}
