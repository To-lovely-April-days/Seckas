 
using Sagian.TestingFramework;
using System;
using System.Runtime.InteropServices;

namespace Utilities
{
  [Owner("Chris Frolik")]
  internal class Win32MapApis
  {
    [DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern IntPtr CreateFile(
      string lpFileName,
      int dwDesiredAccess,
      int dwShareMode,
      IntPtr lpSecurityAttributes,
      int dwCreationDisposition,
      int dwFlagsAndAttributes,
      IntPtr hTemplateFile);

    [DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern IntPtr CreateFileMapping(
      IntPtr hFile,
      IntPtr lpAttributes,
      int flProtect,
      int dwMaximumSizeLow,
      int dwMaximumSizeHigh,
      string lpName);

    [DllImport("kernel32", SetLastError = true)]
    public static extern bool FlushViewOfFile(IntPtr lpBaseAddress, int dwNumBytesToFlush);

    [DllImport("kernel32", SetLastError = true)]
    public static extern IntPtr MapViewOfFile(
      IntPtr hFileMappingObject,
      int dwDesiredAccess,
      int dwFileOffsetHigh,
      int dwFileOffsetLow,
      int dwNumBytesToMap);

    [DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern IntPtr OpenFileMapping(
      int dwDesiredAccess,
      bool bInheritHandle,
      string lpName);

    [DllImport("kernel32", SetLastError = true)]
    public static extern bool UnmapViewOfFile(IntPtr lpBaseAddress);

    [DllImport("kernel32", SetLastError = true)]
    public static extern bool CloseHandle(IntPtr handle);
  }
}
