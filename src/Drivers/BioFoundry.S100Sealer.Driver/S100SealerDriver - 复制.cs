using BioFoundry.Controls.Languages;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using DocumentFormat.OpenXml.VariantTypes;
using HandyControl.Tools.Extension;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Threading;

namespace BioFoundry.S100Sealer.Driver
{
    public class S100SealerDriver
    {

        private byte starttoken = 0xaa;
        private string checksum = "zz";
        private string mPort ;

        private string CS = "";
        private string CPS = "";
        private string CurrentData = "";
        private string CurrentError = "";

        private byte num1;
        private byte num2;

        private List<byte> DataBuffer = new List<byte>();

        private object Lock = new object();

        public S100SealerDriver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        }

        public string ReturnData()
        {
            return this.CurrentData;
        }

        public string ReturnStatus()
        {
            return this.CS;
        }

        public string ReturnProcesStatus()
        {
            return this.CPS;
        }


        public byte[] buildCommand(byte byte1, byte index = 0x00, byte[] param = null)
        {
            num1 = byte1;
            num2 = index;
            if (byte1 == 0x04 && index == 0)
            {
                return new List<byte> { this.starttoken, byte1, 00, 00, 00, 00, 00, 00, 00, 00, 00, 0xff }.ToArray();
            }

            if (byte1 == 0x04 && index == 0xa5)
            {
                return new List<byte> { this.starttoken, byte1, index, 00, 08, 00, 00, 00, 00, 00, 00, 0xff }.ToArray();
            }

            if (byte1 == 0x04 && index == 0x5a)
            {
                return new List<byte> { this.starttoken, byte1, index, 00, 00, 00, 00, 00, 00, 00, 00, 0xff }.ToArray();
            }

            if (byte1 == 0x05)
            {
                return new List<byte> { this.starttoken, byte1, 00, 00, 00, 00, 00, 00, 00, 00, 00, 0xff }.ToArray();
            }

            if (byte1 == 0x06)
            {
                return new List<byte> { this.starttoken, byte1, 00, 00, 00, 00, 00, 00, 00, 00, 00, 0xff }.ToArray();
            }

            if (byte1 == 0x0c)
            {

                if (param.Length == 2)
                {
                    return new List<byte> { this.starttoken, byte1, 00, 00, param[0], param[1], 00, 00, 00, 00, 00, 0xff }.ToArray();
                }
            }


            return new byte[0];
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
            this.Port = new SerialPort(port, 115200, Parity.None, 8, StopBits.One);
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
            if (message == null || message.Count < 2) return;


            if (message[0] == 0xac && message[1] == 0x01)
            {
                byte paramIndex = message[2];
                this.CS = $"读取索引 {paramIndex} 参数成功";
                this.CPS = ProcessStatuses["4"];
                this.CurrentData = $"Current Parameterindex: {paramIndex}\nCurrent ParamenterValue: ,{message[4]},{message[5]},{message[6]},{message[7]}";
                return;
            }

            if (message[0] == 0xac && message[1] == 0x04)
            {
                this.CS = "封膜一次成功";
                this.CPS = ProcessStatuses["4"];
                this.CurrentData = CS;

                return;
            }

            if (message[0] == 0xac && message[1] == 0x05)
            {
                this.CS = "复位完成";
                this.CPS = ProcessStatuses["4"];
                this.CurrentData = CS;
                return;
            }

            if (message[0] == 0xee)
            {
                this.CS = ProcessStatuses["3"];
                this.CPS = this.CS;
                this.CurrentData = "封膜机返回错误";

                string tempCmd = Convert.ToString(num1, 16);
                string errorCode = Convert.ToString(message[4], 16);

                string errorKey = Errors.Keys.ToList().FirstOrDefault(t => t.Contains(errorCode));

                CurrentError = errorKey != null ? Errors[errorKey] : string.Empty;
                this.Log($"Send command :{tempCmd} to sealer, sealer response error code:{errorCode}, Descpriton:{CurrentError}");
                return;
            }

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


        public void Seal(double timeout, bool ignoreWarnings)
        {
            this.ClearError();
            byte[] byte1 = this.buildCommand(0x04);
            this.Log("Sending command: " + string.Join(",", byte1) + " (Seal)");
            this.CPS = string.Empty;
            this.Port.Write(byte1, 0, byte1.Length);
            Thread.Sleep(1000);
            this.WaitForComplete(timeout, ignoreWarnings);

        }
         
        public void SetTemp(int temp)
        {
        }

        public void SetTime(double time)
        {
        }

        public void SystemReset()
        {
            this.ClearError();
            byte[] byte1 = this.buildCommand(0x06);
            this.Log("Sending command: " + string.Join(",", byte1) + " (Clear Error)");
            this.CPS = string.Empty;
            this.Port.Write(byte1, 0, byte1.Length);
            this.WaitForComplete(10.0, true);
 
        }
 
        private void ClearError()
        {
            this.CurrentError = string.Empty;
            this.CPS = string.Empty;
        }

        public void WaitForComplete(double timeoutInSeconds, bool ignoreWarnings = true)
        {
            DateTime t = DateTime.UtcNow + TimeSpan.FromSeconds(timeoutInSeconds);
            Thread.Sleep(600);
            this.Log("Status: " + this.CPS);
            while (ignoreWarnings)
            {
                if (this.CurrentError != string.Empty)
                {
                    throw new Exception("Error: " + this.CurrentError);
                }
                if (DateTime.UtcNow > t)
                {
                    throw new TimeoutException("The command was unable to complete before timing out.");
                }
                if (this.CPS == "Finish" || this.CPS == "Idle" || this.StopHasBeenRequested)
                {
                    this.Log("Status: " + this.CPS);
                    return;
                }
                Thread.Sleep(1000);
            }
        }


        public string SendCommand(string command, double timeout)
        {
            if (command == null || command.Trim().Length == 0) return String.Empty;

            this.ClearError();

            string[] arr = command.Trim().Split(',');
            if (arr == null || arr.Length == 0) return String.Empty;
            List<byte> cmds = new List<byte>();
            foreach (var item in arr)
            {
                if (item.Trim().Length == 0) continue;

                cmds.Add(byte.Parse(item));
            }

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(1000);
            this.WaitForComplete(timeout, true);
            return string.Join(",", this.DataBuffer);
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

        public Dictionary<string, string> ProcessStatuses = new Dictionary<string, string>
        {
            { "0", "Idle" },
            { "1", "Single Work" },
            { "2", "Repeat Work" },
            { "3", "Error" },
            { "4", "Finish" }
        };

        public Dictionary<string, string> HeaterStatuses = new Dictionary<string, string>
        {
            { "0", "Heater is Off" },
            { "1", "Heater is Ready" },
            { "2", "Heater is Heating" },
            { "3", "Heater is Cooling" }
        };

        public Dictionary<string, string> Errors = new Dictionary<string, string>
        {
            {   "80000001",  "信号量溢出"   },
            {
                "80000002",
                "错误消息类型"
            },
            {
                "0x80000003",
                "参数范围有误"
            },
            {
                "80000004",
                "CAN通信错误"
            },
            {
                "80000005",
                "电机堵转"
            },
            {
                "80000006",
                "未检测到孔板"
            },
            {
                "80000007",
                "刀片脱落"
            },
            {
                "80000008",
                "收到错误指令"
            },
            {
                "80000009",
                "数值错误"
            },
            {
                "8000000A",
                "存储参数出错"
            },
            {
                "8000000B",
                "传感器失效"
            },
            {
                "8000000C",
                "无纸"
            },
            {
                "8000000E",
                "事件等待超时"
            },
            {
                "8000001A",
                "托盘不在原点法封膜"
            }
        };


    }
}
