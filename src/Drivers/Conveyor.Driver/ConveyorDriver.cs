using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Conveyor.Driver
{
    public class ConveyorDriver
    {

        /// <summary>
        /// in--送入移动液体
        /// </summary>
        private byte[] Inner=new byte[] { 0x4d, 0x4f,0x56,0x45,0x5f,0x50,0x4c,0x41,0x54,0x45,0x20,0x31,0x20,0x30,0x20,0x30,0x20,0x30,0x0d,0x0a};


        /// <summary>
        /// out---从移动液体取出---》送到孵化器入口
        /// </summary>
        private byte[] Outer = new byte[] { 0x4d, 0x4f,0x56,0x45,0x5f,0x50,0x4c,0x41,0x54,0x45,0x20,0x30,0x20,0x31,0x20,0x30,0x20,0x30,0x0d,0x0a};

         
        private string mPort;
          
        private List<byte> DataBuffer = new List<byte>();

        private object Lock = new object();

        public ConveyorDriver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        }
  

        public void Connect(string port)
        {
            if (Port != null)
            {
                if (this.Port.IsOpen)
                {
                    this.Port.DataReceived -= this.Port_DataReceived;
                    this.Port.Close();
                }

                Port.Dispose();
                Port = null;
            }
            this.Port = new SerialPort(port, 38400, Parity.None, 8, StopBits.One);
            this.Port.ReadTimeout = 3000;
            this.Port.Open();
            this.Port.DataReceived += this.Port_DataReceived;
            this.StopHasBeenRequested = false;
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            object @lock = this.Lock;
            lock (@lock)
            {
                this.DataBuffer.Clear();
                while (this.Port.BytesToRead > 0)
                {
                    this.DataBuffer.Add((byte)this.Port.ReadByte());
                    if (this.StopHasBeenRequested)
                    {
                        break;
                    }
                    Thread.Sleep(5);
                }

                this.ProcessMessage(this.DataBuffer);

            }
        }

        private void ProcessMessage(List<byte> message)
        {
            //返回字符串 -可以打印日志--有如下三类 
            //ERROR, 104, INVALID COMMAND
            //READY, POSITION 1
            //READY, POSITION 0

            Log(Encoding.UTF8.GetString(message.ToArray()));
        }


        public void Disconnect()
        {
            try
            {
                if (Port != null)
                {
                    if (this.Port.IsOpen)
                    {
                        this.Port.DataReceived -= this.Port_DataReceived;
                        this.Port.Close();
                    }

                    Port.Dispose();
                }
                Port = null;
            }
            catch (Exception ex)
            {
                TraceLog("Error shutting down S100 Sealer: " + ex.Message);
            }
        }

        public void Pause(bool isPaused)
        {
        }

        public void Stop()
        {
            this.StopHasBeenRequested = true;
        }
         
       
        public void Log(string message)
        {
            if (this.TraceLog != null)
            {
                this.TraceLog(message);
            }
        }

        private bool StopHasBeenRequested;

        private Action<string> TraceLog;

        private SerialPort Port;




        public void InnerAct()
        { 
            this.Log("Sending command: " + Encoding.UTF8.GetString(Inner)); 
            this.Port.Write(Inner, 0, Inner.Length);
            Thread.Sleep(3000);
        }

         
        public void OuterAct()
        {
            this.Log("Sending command: " + Encoding.UTF8.GetString(Outer));
            this.Port.Write(Outer, 0, Outer.Length);
            Thread.Sleep(3000);

        }
          

    }
}
