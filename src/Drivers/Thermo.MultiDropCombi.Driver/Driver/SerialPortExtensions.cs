using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Thermo.MultiDropCombi.Driver.Driver
{
    public static class SerialPortExtensions
    {
        [SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
        public static void SetXonXoffChars(this SerialPort port, byte xon, byte xoff)
        {
            if (port == null)
            {
                throw new NullReferenceException();
            }
            if (port.BaseStream == null)
            {
                throw new InvalidOperationException("Cannot change X chars until after the port has been opened.");
            }
            try
            {
                object baseStream = port.BaseStream;
                Type type = baseStream.GetType();
                SafeFileHandle hFile = (SafeFileHandle)type.GetField("_handle", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(baseStream);
                FieldInfo field = type.GetField("_dcb", BindingFlags.Instance | BindingFlags.NonPublic);
                object value = field.GetValue(baseStream);
                Type type2 = value.GetType();
                type2.GetField("XonChar").SetValue(value, xon);
                type2.GetField("XoffChar").SetValue(value, xoff);
                IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(value));
                try
                {
                    Marshal.StructureToPtr(value, intPtr, false);
                    if (!SetCommState(hFile, intPtr))
                    {
                        throw new Win32Exception(Marshal.GetLastWin32Error());
                    }
                    field.SetValue(baseStream, value);
                }
                finally
                {
                    if (intPtr != IntPtr.Zero)
                    {
                        Marshal.FreeHGlobal(intPtr);
                    }
                }
            }
            catch (SecurityException)
            {
                throw;
            }
            catch (OutOfMemoryException)
            {
                throw;
            }
            catch (Win32Exception)
            {
                throw;
            }
            catch (Exception innerException)
            {
                throw new ApplicationException("SetXonXoffChars has failed due to incorrect assumptions about System.IO.Ports.SerialStream which is an internal type.", innerException);
            }
        }



        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool SetCommState(SafeFileHandle hFile, IntPtr lpDCB);
    }
}
