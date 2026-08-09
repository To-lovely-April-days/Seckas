 
using Sagian.TestingFramework;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Sagian.Communications
{
  [Owner("Chris Payne")]
  internal class ErrorHelper
  {
    private const uint FORMAT_MESSAGE_FROM_SYSTEM = 4096;
    private const ushort LANG_NEUTRAL = 0;
    private const ushort SUBLANG_DEFAULT = 1;

    [DllImport("Kernel32.Dll", CharSet = CharSet.Auto)]
    private static extern uint FormatMessage(
      uint dwFlags,
      IntPtr lpSource,
      int dwMessageId,
      int dwLanguageId,
      [Out] StringBuilder lpBuffer,
      int nSize,
      IntPtr Arguments);

    private static int MakeLangId(ushort p, ushort s) => (int) s << 10 | (int) p;

    public static string GetErrorMessage(int errorCode)
    {
      StringBuilder lpBuffer = new StringBuilder(1024);
      return ErrorHelper.FormatMessage(4096U, IntPtr.Zero, errorCode, ErrorHelper.MakeLangId((ushort) 0, (ushort) 1), lpBuffer, lpBuffer.Capacity, IntPtr.Zero) != 0U ? lpBuffer.ToString() : string.Format("Unrecognized error: {0}", (object) errorCode);
    }
  }
}
