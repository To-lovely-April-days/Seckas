using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    [Guid("BA67AD28-FDD4-46A6-BD97-101BD5F7AFD8")]
    [CoClass(typeof(SILASMessageNodeClass))]
    [ComImport]
    public interface SILASMessageNode : ISILASMessageNode
    {
    }
}
