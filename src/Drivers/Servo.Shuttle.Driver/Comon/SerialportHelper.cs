using DocumentFormat.OpenXml.Spreadsheet;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Servo.Shuttle.Driver.Comon
{
    public class SerialportHelper : IComserial
    {
        private List<byte> DataBuffer = new List<byte>();
        public object Lock = new object();
        public bool StopHasBeenRequested;

        public string Com_port { get; set; }
        public int Com_Speed { get; set; }
        public int Read_Timeout { get; set ; }
        public int Write_Timeout { get; set; }
        public string NewLine { get; set; }

        public SerialPort serialPort;

        public SerialportHelper(string PortName)
        {
            serialPort = new SerialPort();
            serialPort.PortName = Com_port = PortName;
            serialPort.BaudRate = Com_Speed = 38400;
            serialPort.DataBits = 8;
            serialPort.Parity = Parity.None;
            serialPort.StopBits = StopBits.One;
            serialPort.ReadTimeout = Read_Timeout = 5000;
            serialPort.WriteTimeout = Write_Timeout = 5000;
            serialPort.NewLine = NewLine = "\r\n";
            serialPort.DataReceived += this.Port_DataReceived;
            this.StopHasBeenRequested = false;
            serialPort.Open();
        }

        public bool Close()
        {
            if (serialPort != null)
            {
                serialPort.Close();
                serialPort.Dispose();
                serialPort = null;
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool IsOpen()
        {
            return serialPort != null && serialPort.IsOpen;
        }

        public bool Open()
        {
            Close();
            this.serialPort = new SerialPort(Com_port, Com_Speed, Parity.None, 8, StopBits.One);
            serialPort.ReadTimeout = this.Read_Timeout;
            serialPort.WriteTimeout = Write_Timeout;
            if (string.IsNullOrEmpty(this.NewLine))
            {
                serialPort.NewLine = this.NewLine;
            }
            try
            {
                serialPort.Open();
            }
            catch (Exception)
            {
                Close();
                return false;
            }
            return true;
        }

        public int ReadBuf(byte[] buf, int offset, int count)
        {
            if (!this.IsOpen())
            {
                return -1;
            }
            return this.serialPort.Read(buf, offset, count);
        }

        public string ReadLine()
        {
            if (!Open())
            {
                return string.Empty;
            }
            return serialPort.ReadLine();
        }

        public void WriteBuf(byte[] buf, int offSet, int count)
        {
            if (!this.IsOpen())
            {
                return;
            }
            serialPort.Write(buf, offSet, count);
        }

        public void WriteLine(string str)
        {
            if (!Open())
            {
                return;
            }
            serialPort.Write(str);
        }

        public int BytesToRead()
        {
            return this.serialPort.ReadByte();
        }

        public int ReadByte()
        {
            return this.serialPort.ReadByte();
        }

        public void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            object @lock = this.Lock;
            lock (@lock)
            {
                this.DataBuffer.Clear();
                while (this.serialPort.BytesToRead > 0)
                {
                    this.DataBuffer.Add((byte)this.serialPort.ReadByte());
                    if (this.StopHasBeenRequested)
                    {
                        break;

                    }
                    Thread.Sleep(5);
                }

                //this.ProcessMessage(this.DataBuffer);
            }
        }

        public void Stop()
        {
            this.StopHasBeenRequested = true;
        }

        public bool WaitFinish(int timeoutMs, int paramType, string param1 = "", List<byte> param2 = null)
        {
            Thread.Sleep(timeoutMs);
            bool response = false;
            //字符串
            if (paramType == 0)
            {
                string data = Encoding.UTF8.GetString(this.DataBuffer.ToArray());
                response = data.Contains(param1);
            }
            else
            {
                response = this.DataBuffer.Intersect(param2).Count() > 3;
            }
            this.DataBuffer.Clear();
            return response;
        }
    }
}
