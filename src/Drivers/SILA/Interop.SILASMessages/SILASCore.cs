using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    [CoClass(typeof(SILASCoreClass))]
    [Guid("AC19CE31-4AE7-4E9A-A3B4-FD67A63C1C27")]
    [ComImport]
    public interface SILASCore : ISILASCore
    {
    }
}
