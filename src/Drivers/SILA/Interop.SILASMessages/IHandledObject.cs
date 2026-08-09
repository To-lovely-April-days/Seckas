using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Interop.SILASMessages
{
    [Guid("129098BA-E5E2-4D28-8811-C5BBC50C2D02")]
    [InterfaceType(1)]
    [ComImport]
    public interface IHandledObject
    {
        [DispId(1)]
        int Handle { [MethodImpl(MethodImplOptions.InternalCall)] get; }
    }
}
