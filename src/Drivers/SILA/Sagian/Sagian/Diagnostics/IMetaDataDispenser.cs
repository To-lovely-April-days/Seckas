
using System;
using System.Runtime.InteropServices;

namespace Sagian.Diagnostics
{
  [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
  [Guid("809c652e-7396-11d2-9771-00a0c9b4d50c")]
  internal interface IMetaDataDispenser
  {
    void DefineScope(ref Guid rclsid, uint dwCreateFlags, ref Guid riid, out IntPtr ppIUnk);

    void OpenScope([MarshalAs(UnmanagedType.LPWStr)] string fn, uint dwOpenFlags, ref Guid riid, out IntPtr ppIUnk);
  }
}
