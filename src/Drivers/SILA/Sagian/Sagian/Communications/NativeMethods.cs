 

using Sagian.TestingFramework;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Sagian.Communications
{
  [Owner("Chris Payne")]
  internal class NativeMethods
  {
    public const uint GENERIC_READ = 2147483648;
    public const uint GENERIC_WRITE = 1073741824;
    public const uint OPEN_EXISTING = 3;
    public const uint FILE_FLAG_OVERLAPPED = 1073741824;
    public const uint ERROR_IO_PENDING = 997;

    [DllImport("Kernel32.dll", SetLastError = true)]
    public static extern IntPtr CreateFile(
      string lpFileName,
      uint dwDesiredAccess,
      uint dwShareMode,
      IntPtr lpSecurityAttributes,
      uint dwCreationDisposition,
      uint dwFlagsAndAttributes,
      IntPtr hTemplateFile);

    [DllImport("Kernel32.Dll")]
    public static extern bool ReadFile(
      HandleRef hFile,
      IntPtr lpBuffer,
      uint nNumberOfBytesToRead,
      out uint lpNumberOfBytesRead,
      ref NativeOverlapped lpOverlapped);

    [DllImport("Kernel32.Dll")]
    public static extern bool WriteFile(
      HandleRef hFile,
      IntPtr lpBuffer,
      uint nNumberOfBytesToWrite,
      out uint lpNumberOfBytesWritten,
      ref NativeOverlapped lpOverlapped);

    [DllImport("Kernel32.Dll")]
    public static extern bool GetOverlappedResult(
      HandleRef hFile,
      ref NativeOverlapped lpOverlapped,
      out uint lpNumberOfBytesTransferred,
      bool bWait);

    [DllImport("Kernel32.Dll")]
    public static extern bool CloseHandle(HandleRef hObject);

    [DllImport("Kernel32.Dll")]
    public static extern bool CancelIo(HandleRef hFile);

    [DllImport("Kernel32.Dll", SetLastError = true)]
    public static extern bool GetCommState(HandleRef hFile, out NativeMethods.DCB lpDCB);

    [DllImport("Kernel32.Dll", SetLastError = true)]
    public static extern bool BuildCommDCB(string lpDef, ref NativeMethods.DCB lpDCB);

    [DllImport("Kernel32.Dll", SetLastError = true)]
    public static extern bool SetCommState(HandleRef hFile, ref NativeMethods.DCB lpDCB);

    [DllImport("Kernel32.Dll", SetLastError = true)]
    public static extern bool SetCommTimeouts(
      HandleRef hFile,
      ref NativeMethods.COMMTIMEOUTS lpCommTimeouts);

    internal struct DCB
    {
      internal uint DCBlength;
      internal uint BaudRate;
      internal uint PackedFields;
      internal ushort wReserved;
      internal ushort xonLim;
      internal ushort XoffLim;
      internal byte ByteSize;
      internal byte Parity;
      internal byte StopBits;
      internal char XonChar;
      internal char XoffChar;
      internal char ErrorChar;
      internal char EofChar;
      internal char EvtChar;
      internal ushort wReserved1;
    }

    internal struct COMMTIMEOUTS
    {
      internal uint ReadIntervalTimeout;
      internal uint ReadTotalTimeoutMultiplier;
      internal uint ReadTotalTimeoutConstant;
      internal uint WriteTotalTimeoutMultiplier;
      internal uint WriteTotalTimeoutConstant;
    }
  }
}
