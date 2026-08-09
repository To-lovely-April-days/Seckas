using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common
{
    public enum ViewContexts
    {
        Default = 0,
        Title = 2,
        TreeView = 4,
        LargeIcon = 8,
        SmallIcon = 0x10,
        Edit = 0x20,
        Runtime = 0x40,
        Properties = 0x80,
        Print = 0x100
    }
}
