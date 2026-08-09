
using Microsoft.Win32;
using Sagian.TestingFramework;
using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using Utilities;

namespace Sagian.Communications
{
    [Owner("Chris Payne")]
    public class SerialPort : IPort
    {
        private HandleRef PortHandle;
        private Thread WorkerThread;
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
            this.WriteEvent = new ManualResetEvent(false);
            this.WriteChars = new ChunkQueue(new QueueHandler(this.SetWriteEvent));
            this.SentChars = new ChunkQueue(new QueueHandler(this.DataSent));
            this.ReadChars = new ChunkQueue(new QueueHandler(this.DataReceived));
        }

        private void SetWriteEvent() => this.WriteEvent.Set();

        //private void DataReceived() => this.Synchronize.BeginInvoke((Delegate) this.DoFireReceivedEvent);

        //private void DataSent() => this.Synchronize.BeginInvoke((Delegate) this.DoFireSentEvent);

        private void DataReceived() => Application.Current.Dispatcher.BeginInvoke(this.DoFireReceivedEvent);

        private void DataSent() => Application.Current.Dispatcher.BeginInvoke(this.DoFireSentEvent);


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
            lpOverlapped1.EventHandle = (IntPtr)manualResetEvent1.Handle.ToInt32();
            lpOverlapped1.OffsetLow = 0;
            lpOverlapped1.OffsetHigh = 0;
            NativeOverlapped lpOverlapped2 = new NativeOverlapped();
            lpOverlapped2.EventHandle = (IntPtr)manualResetEvent2.Handle.ToInt32();
            lpOverlapped2.OffsetLow = 0;
            lpOverlapped2.OffsetHigh = 0;
            WaitHandle[] waitHandles = new WaitHandle[3]
            {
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
            try
            {
                while (true)
                {
                    uint length2;
                    NativeMethods.ReadFile(this.PortHandle, gcHandle1.AddrOfPinnedObject(), (uint)data.Length, out length2, ref lpOverlapped1);
                    while (true)
                    {
                        switch (WaitHandle.WaitAny(waitHandles))
                        {
                            case 0:
                                goto label_3;
                            case 1:
                                manualResetEvent2.Reset();
                                gcHandle2.Free();
                                this.SentChars.Enqueue(this.WriteChars.Dequeue(out length1), length1);
                                numArray = (byte[])null;
                                continue;
                            case 2:
                                this.WriteEvent.Reset();
                                gcHandle2 = GCHandle.Alloc((object)this.WriteChars.Peek(out length1), GCHandleType.Pinned);
                                NativeMethods.WriteFile(this.PortHandle, gcHandle2.AddrOfPinnedObject(), length1, out uint _, ref lpOverlapped2);
                                continue;
                            default:
                                continue;
                        }
                    }
                label_3:
                    NativeMethods.GetOverlappedResult(this.PortHandle, ref lpOverlapped1, out length2, false);
                    this.ReadChars.Enqueue(data, length2);
                }
            }
            catch (ThreadAbortException ex)
            {
                gcHandle1.Free();
                if (gcHandle2.IsAllocated)
                    gcHandle2.Free();
                NativeMethods.CancelIo(this.PortHandle);
                manualResetEvent1.Close();
                manualResetEvent2.Close();
            }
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

        public void Open()
        {
            if (this.IsOpen)
                this.Close();
            if (this._PortName == null || this._PortName.Length == 0)
                throw new PortException("PortName must be specified before Open is called");
            if (this._Mode == null || this._Mode.Length == 0)
                throw new PortException("Mode must be specified before Open is called");
            IntPtr file = NativeMethods.CreateFile(string.Format("\\\\.\\{0}", (object)this._PortName), 3221225472U, 0U, IntPtr.Zero, 3U, 1073741824U, IntPtr.Zero);
            this.PortHandle = file.ToInt32() != -1 ? new HandleRef((object)this, file) : throw new PortException(string.Format("Failed to open {0}: {1}", (object)this._PortName, (object)ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
            NativeMethods.DCB lpDCB = new NativeMethods.DCB();
            if (!NativeMethods.GetCommState(this.PortHandle, out lpDCB))
                throw new PortException(string.Format("Failed to get the communications state of {0}: {1}", (object)this._PortName, (object)ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
            if (!NativeMethods.BuildCommDCB(this._Mode, ref lpDCB))
                throw new PortException(string.Format("Invalid mode string for {0}: {1}", (object)this._PortName, (object)ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
            if (!NativeMethods.SetCommState(this.PortHandle, ref lpDCB))
                throw new PortException(string.Format("Failed to set the communications state of {0}: {1}", (object)this._PortName, (object)ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
            //if (!NativeMethods.SetCommTimeouts(this.PortHandle, ref new NativeMethods.COMMTIMEOUTS()
            //{
            //    ReadIntervalTimeout = uint.MaxValue,
            //    ReadTotalTimeoutMultiplier = uint.MaxValue,
            //    ReadTotalTimeoutConstant = 60000U,
            //    WriteTotalTimeoutMultiplier = 0U,
            //    WriteTotalTimeoutConstant = 0U
            //}))


          var nc=  new NativeMethods.COMMTIMEOUTS()
            {
                ReadIntervalTimeout = uint.MaxValue,
                ReadTotalTimeoutMultiplier = uint.MaxValue,
                ReadTotalTimeoutConstant = 60000U,
                WriteTotalTimeoutMultiplier = 0U,
                WriteTotalTimeoutConstant = 0U
            };

            if (!NativeMethods.SetCommTimeouts(this.PortHandle, ref nc)) 
                throw new PortException(string.Format("Failed to set the communications timeouts of {0}: {1}", (object)this._PortName, (object)ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
            this.ByteTime = ((double)lpDCB.ByteSize + 2.0) / (double)lpDCB.BaudRate;
            this.WorkerThread = new Thread(new ThreadStart(this.Worker));
            this.WorkerThread.Name = string.Format("{0} worker", (object)this._PortName);
            this.WorkerThread.IsBackground = true;
            this.WorkerThread.Start();

            Application.Current.Dispatcher.BeginInvoke((Delegate)new SerialPort.SyncHandler(this.DoOpened));
            //this.Synchronize.BeginInvoke((Delegate)new SerialPort.SyncHandler(this.DoOpened));
        }

        public void Close()
        {
            if (this.IsOpen)
            {
                this.WorkerThread.Abort();
                this.WorkerThread.Join();
                this.WorkerThread = (Thread)null;
                NativeMethods.CloseHandle(this.PortHandle);
                //this.Synchronize.Reset();
                this.ReadChars.Clear();
                this.WriteChars.Clear();
            }

            Application.Current.Dispatcher.BeginInvoke((Delegate)new SerialPort.SyncHandler(this.DoClosed));
            //this.Synchronize.BeginInvoke((Delegate)new SerialPort.SyncHandler(this.DoClosed));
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

        public event EventHandler Opened;

        protected virtual void OnOpened()
        {
            if (this.Opened == null)
                return;
            this.Opened((object)this, EventArgs.Empty);
        }

        protected internal void DoOpened() => this.OnOpened();

        public event EventHandler Closed;

        protected virtual void OnClosed()
        {
            if (this.Closed == null)
                return;
            this.Closed((object)this, EventArgs.Empty);
        }

        protected internal void DoClosed() => this.OnClosed();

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
    }
}
