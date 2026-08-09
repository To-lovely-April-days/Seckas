// Decompiled with JetBrains decompiler
// Type: Sagian.Stable.Communications.SerialPort
// Assembly: Sagian.Stable, Version=1.0.0.1, Culture=neutral, PublicKeyToken=null
// MVID: 4D04291B-0A09-44AC-97C8-2DB289613502
// Assembly location: C:\Users\Administrator\Desktop\Transfer Orbit\Beckman Coulter\BRT\BRT\Sagian.Stable.dll

using Microsoft.Win32;
using Sagian.Stable.Reflection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Documents;

namespace Sagian.Stable.Communications
{
    [Owner("Chris Payne")]
    public class SerialPort : IPort
    {
        private HandleRef PortHandle;
        private Thread WorkerThread;
        private ManualResetEvent TerminateEvent;
        private ManualResetEvent WriteEvent;
        private double ByteTime;
        private ChunkQueue ReadChars;
        private ChunkQueue WriteChars;
        private ChunkQueue SentChars;
        //private SyncWindow Synchronize;
        private SerialPort.SyncHandler DoFireSentEvent;
        private SerialPort.SyncHandler DoFireReceivedEvent;
        private string _PortName;
        private string _Mode;

        public SerialPort()
          : this(string.Empty, string.Empty)
        {
        }

        public SerialPort(string portName, string mode)
        {
            this.InternalInitialize();
            this._PortName = portName;
            this._Mode = mode;
        }

        private void InternalInitialize()
        {
            this.DoFireReceivedEvent = new SerialPort.SyncHandler(this.FireReceivedEvent);
            this.DoFireSentEvent = new SerialPort.SyncHandler(this.FireSentEvent);
            //this.Synchronize = new SyncWindow();
            this.TerminateEvent = new ManualResetEvent(false);
            this.WriteEvent = new ManualResetEvent(false);
            this.WriteChars = new ChunkQueue(new QueueHandler(this.SetWriteEvent));
            this.SentChars = new ChunkQueue(new QueueHandler(this.DataSent));
            this.ReadChars = new ChunkQueue(new QueueHandler(this.DataReceived));
        }

        private void SetWriteEvent() => this.WriteEvent.Set();

        //private void DataReceived() => this.Synchronize.BeginInvoke((Delegate) this.DoFireReceivedEvent);

        //private void DataSent() => this.Synchronize.BeginInvoke((Delegate) this.DoFireSentEvent);


        private void DataReceived() => Application.Current.Dispatcher.BeginInvoke((Delegate)this.DoFireReceivedEvent);

        private void DataSent() => Application.Current.Dispatcher.BeginInvoke((Delegate)this.DoFireSentEvent);
        //Application.Current.Dispatcher.BeginInvoke((Delegate)this.DoFireSentEvent);
        private void FireReceivedEvent()
        {
            uint length;
            byte[] numArray = this.ReadChars.Dequeue(out length);
            for (int index = 0; (long)index < (long)length; ++index)
                this.DoReceived(numArray[index]);
        }

        private void FireSentEvent()
        {
            uint length;
            byte[] numArray = this.SentChars.Dequeue(out length);
            for (int index = 0; (long)index < (long)length; ++index)
                this.DoSent(numArray[index]);
        }

        private void Worker()
        {
            ManualResetEvent manualResetEvent1 = new ManualResetEvent(false);
            ManualResetEvent manualResetEvent2 = new ManualResetEvent(false);
            NativeOverlapped lpOverlapped1 = new NativeOverlapped();
            lpOverlapped1.EventHandle = manualResetEvent1.SafeWaitHandle.DangerousGetHandle();
            lpOverlapped1.OffsetLow = 0;
            lpOverlapped1.OffsetHigh = 0;
            NativeOverlapped lpOverlapped2 = new NativeOverlapped();
            lpOverlapped2.EventHandle = manualResetEvent2.SafeWaitHandle.DangerousGetHandle();
            lpOverlapped2.OffsetLow = 0;
            lpOverlapped2.OffsetHigh = 0;
            WaitHandle[] waitHandles = new WaitHandle[4]
            {
        (WaitHandle) this.TerminateEvent,
        (WaitHandle) manualResetEvent1,
        (WaitHandle) manualResetEvent2,
        (WaitHandle) this.WriteEvent
            };
            byte[] data = new byte[256];
            byte[] numArray = (byte[])null;
            uint length1 = 0;
            GCHandle gcHandle1 = GCHandle.Alloc((object)data, GCHandleType.Pinned);
            GCHandle gcHandle2 = GCHandle.Alloc((object)this);
            gcHandle2.Free();
            while (true)
            {
                uint length2;
                SerialPort.NativeMethods.ReadFile(this.PortHandle, gcHandle1.AddrOfPinnedObject(), (uint)data.Length, out length2, ref lpOverlapped1);
                while (true)
                {
                    switch (WaitHandle.WaitAny(waitHandles))
                    {
                        case 0:
                            goto label_6;
                        case 1:
                            goto label_3;
                        case 2:
                            manualResetEvent2.Reset();
                            gcHandle2.Free();
                            this.SentChars.Enqueue(this.WriteChars.Dequeue(out length1), length1);
                            numArray = (byte[])null;
                            continue;
                        case 3:
                            this.WriteEvent.Reset();
                            gcHandle2 = GCHandle.Alloc((object)this.WriteChars.Peek(out length1), GCHandleType.Pinned);
                            SerialPort.NativeMethods.WriteFile(this.PortHandle, gcHandle2.AddrOfPinnedObject(), length1, out uint _, ref lpOverlapped2);
                            continue;
                        default:
                            continue;
                    }
                }
            label_3:
                SerialPort.NativeMethods.GetOverlappedResult(this.PortHandle, ref lpOverlapped1, out length2, false);
                this.ReadChars.Enqueue(data, length2);
            }
        label_6:
            gcHandle1.Free();
            if (gcHandle2.IsAllocated)
                gcHandle2.Free();
            SerialPort.NativeMethods.CancelIo(this.PortHandle);
            manualResetEvent1.Close();
            manualResetEvent2.Close();
        }

        public string PortName
        {
            get => this._PortName;
            set => this._PortName = value;
        }

        public string Mode
        {
            get => this._Mode;
            set => this._Mode = value;
        }

        public bool IsOpen => this.WorkerThread != null;

        public double TimeToOutputBufferEmpty
        {
            get
            {
                if (!this.IsOpen)
                    throw new PortException("The port is not open.");
                return this.ByteTime * (double)this.WriteChars.Length;
            }
        }

        public void Open(PortCallback opened) => this.Close((PortCallback)(ignored =>
        {
            if (this._PortName == null || this._PortName.Length == 0)
                Application.Current.Dispatcher.BeginInvoke((Delegate)opened, (object)"PortName must be specified before Open is called");
            //this.Synchronize.BeginInvoke((Delegate) opened, (object) "PortName must be specified before Open is called");
            else if (this._Mode == null || this._Mode.Length == 0)
            {
                Application.Current.Dispatcher.BeginInvoke((Delegate)opened, (object)"Mode must be specified before Open is called");
                //this.Synchronize.BeginInvoke((Delegate) opened, (object) "Mode must be specified before Open is called");
            }
            else
            {
                //IntPtr file = SerialPort.NativeMethods.CreateFile("COM2", 3221225472U, 0U, IntPtr.Zero, 3U, 1073741824U, IntPtr.Zero);
                //IntPtr file = SerialPort.NativeMethods.CreateFile("COM2", 3221225472U, 0U, IntPtr.Zero, 3U, 1073741824U, IntPtr.Zero);

                IntPtr file = SerialPort.NativeMethods.CreateFile(string.Format("\\\\.\\{0}", (object)this._PortName), 3221225472U, 0U, IntPtr.Zero, 3U, 1073741824U, IntPtr.Zero);
                if (file.ToInt32() == -1)
                {
                    Application.Current.Dispatcher.Invoke((Delegate)opened, (object)string.Format("Failed to open {0}: {1}", (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));

                    //Application.Current.Dispatcher.BeginInvoke((Delegate)opened, (object)string.Format("Failed to open {0}: {1}", (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    //this.Synchronize.BeginInvoke((Delegate) opened, (object) string.Format("Failed to open {0}: {1}", (object) this._PortName, (object) SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                }
                else
                {
                    var sn = new SerialPort.NativeMethods.COMMTIMEOUTS()
                    {
                        ReadIntervalTimeout = uint.MaxValue,
                        ReadTotalTimeoutMultiplier = uint.MaxValue,
                        ReadTotalTimeoutConstant = 60000U,
                        WriteTotalTimeoutMultiplier = 0U,
                        WriteTotalTimeoutConstant = 0U
                    };
                    this.PortHandle = new HandleRef((object)this, file);
                    SerialPort.NativeMethods.DCB lpDCB = new SerialPort.NativeMethods.DCB();
                    if (!SerialPort.NativeMethods.GetCommState(this.PortHandle, out lpDCB))
                        Application.Current.Dispatcher.BeginInvoke((Delegate)opened, (object)string.Format("Failed to get the communications state of {0}: {1}", (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    //this.Synchronize.BeginInvoke((Delegate) opened, (object) string.Format("Failed to get the communications state of {0}: {1}", (object) this._PortName, (object) SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    else if (!SerialPort.NativeMethods.BuildCommDCB(this._Mode, ref lpDCB))
                        Application.Current.Dispatcher.BeginInvoke((Delegate)opened, (object)string.Format("Invalid mode string for {0}: {1}", (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    //this.Synchronize.BeginInvoke((Delegate) opened, (object) string.Format("Invalid mode string for {0}: {1}", (object) this._PortName, (object) SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    else if (!SerialPort.NativeMethods.SetCommState(this.PortHandle, ref lpDCB))
                        Application.Current.Dispatcher.BeginInvoke((Delegate)opened, (object)string.Format("Failed to set the communications state of {0}: {1}", (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    //this.Synchronize.BeginInvoke((Delegate) opened, (object) string.Format("Failed to set the communications state of {0}: {1}", (object) this._PortName, (object) SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    else if (!SerialPort.NativeMethods.SetCommTimeouts(this.PortHandle, ref sn))
                    {
                        Application.Current.Dispatcher.BeginInvoke((Delegate)opened,
                            (object)string.Format("Failed to set the communications timeouts of {0}: {1}",
                            (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                        //this.Synchronize.BeginInvoke((Delegate) opened, (object) string.Format("Failed to set the communications timeouts of {0}: {1}", (object) this._PortName, (object) SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
                    }
                    else
                    {
                        this.ByteTime = ((double)lpDCB.ByteSize + 2.0) / (double)lpDCB.BaudRate;
                        this.WorkerThread = new Thread(new ThreadStart(this.Worker));
                        this.WorkerThread.Name = string.Format("{0} worker", (object)this._PortName);
                        this.WorkerThread.IsBackground = true;
                        this.WorkerThread.Start();
                        Application.Current.Dispatcher.Invoke((Delegate)opened, new object[1]);
                        //Application.Current.Dispatcher.BeginInvoke((Delegate)opened, new object[1]);
                        //this.Synchronize.BeginInvoke((Delegate) opened, new object[1]);
                    }
                }
            }
        }));

        public void Close(PortCallback closed)
        {
            if (this.IsOpen)
            {
                this.TerminateEvent.Set();
                this.WorkerThread.Join();
                this.WorkerThread = (Thread)null;
                this.TerminateEvent.Reset();
                SerialPort.NativeMethods.CloseHandle(this.PortHandle);
                //this.Synchronize.Reset();
                this.ReadChars.Clear();
                this.WriteChars.Clear();
            }

            Application.Current.Dispatcher.Invoke((Delegate)closed, new object[1]);
            //Application.Current.Dispatcher.BeginInvoke((Delegate)closed, new object[1]);
            //this.Synchronize.BeginInvoke((Delegate) closed, new object[1]);
        } 
        public void SendByte(byte data)
        {
            if (!this.IsOpen)
                throw new PortException("The port is not open.");
           
            this.WriteChars.Enqueue(data);
        }

        public void SendBytes(byte[] data, uint length)
        {
            if (!this.IsOpen)
                throw new PortException("The port is not open.");
             
            this.WriteChars.Enqueue(data, length);
        }

        public static string[] SystemPortNames
        {
            get
            {
                RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DEVICEMAP\\SERIALCOMM");
                ArrayList arrayList = new ArrayList();
                if (registryKey != null)
                {
                    foreach (string valueName in registryKey.GetValueNames())
                        arrayList.Add(registryKey.GetValue(valueName));
                }
                return (string[])arrayList.ToArray(typeof(string));
            }
        }

        public event PortEventHandler Received;

        protected virtual void OnReceived(PortEventArgs e)
        {
            if (this.Received == null)
                return;
            this.Received((object)this, e);
        }

        protected internal void DoReceived(byte data) => this.OnReceived(new PortEventArgs(data));

        public event PortEventHandler Sent;

        protected virtual void OnSent(PortEventArgs e)
        {
            if (this.Sent == null)
                return;
            this.Sent((object)this, e);
        }

        protected internal void DoSent(byte data) => this.OnSent(new PortEventArgs(data));

        private delegate void SyncHandler();

        public class NativeMethods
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
            public static extern bool GetCommState(
              HandleRef hFile,
              out SerialPort.NativeMethods.DCB lpDCB);

            [DllImport("Kernel32.Dll", SetLastError = true)]
            public static extern bool BuildCommDCB(string lpDef, ref SerialPort.NativeMethods.DCB lpDCB);

            [DllImport("Kernel32.Dll", SetLastError = true)]
            public static extern bool SetCommState(
              HandleRef hFile,
              ref SerialPort.NativeMethods.DCB lpDCB);

            [DllImport("Kernel32.Dll", SetLastError = true)]
            public static extern bool SetCommTimeouts(
              HandleRef hFile,
              ref SerialPort.NativeMethods.COMMTIMEOUTS lpCommTimeouts);

            public struct DCB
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

            public struct COMMTIMEOUTS
            {
                internal uint ReadIntervalTimeout;
                internal uint ReadTotalTimeoutMultiplier;
                internal uint ReadTotalTimeoutConstant;
                internal uint WriteTotalTimeoutMultiplier;
                internal uint WriteTotalTimeoutConstant;
            }
        }

        public class ErrorHelper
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

            private static int MakeLangId(ushort p, ushort s) => (int)s << 10 | (int)p;

            public static string GetErrorMessage(int errorCode)
            {
                StringBuilder lpBuffer = new StringBuilder(1024);
                return SerialPort.ErrorHelper.FormatMessage(4096U, IntPtr.Zero, errorCode, SerialPort.ErrorHelper.MakeLangId((ushort)0, (ushort)1), lpBuffer, lpBuffer.Capacity, IntPtr.Zero) != 0U ? lpBuffer.ToString() : string.Format("Unrecognized error: {0}", (object)errorCode);
            }
        }
    }
}
