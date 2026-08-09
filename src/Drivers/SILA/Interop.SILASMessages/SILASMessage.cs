using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    [Guid("63EFCA9E-4D3C-4FEB-8DFB-82E292EFFFFE")]
    [CoClass(typeof(SILASMessageClass))]
    [ComImport]
    public interface SILASMessage : ISILASMessage
    {
    }
}
