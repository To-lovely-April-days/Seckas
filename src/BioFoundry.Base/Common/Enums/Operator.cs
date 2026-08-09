using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public enum Operator
    {
        [Description("+")]
        Add,
        [Description("-")]
        Subtract,
        [Description("*")]
        Multiply,
        [Description("/")]
        Divide,
        [Description("Append")]
        Append,
        [Description("Prepend")]
        Prepend,
        [Description("Remove")]
        Remove,
        [Description("Add Seconds")]
        AddSeconds,
        [Description("Add Minutes")]
        AddMinutes,
        [Description("Add Hours")]
        AddHours
    }
}
