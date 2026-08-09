using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BioFoundry.Controls.Languages;
using LinqToDB.DataProvider.PostgreSQL;
using HandyControl.Tools.Extension;
using NPOI.Util;
using Org.BouncyCastle.Utilities;

namespace Hettich.Centrifuges.Driver
{
    public class CentrifugesDriver
    {
        //System
        private byte starttoken = 0xaa;
        private string checksum = "zz";
        private string mPort;

        private string CS = "";
        private string CPS = "";
        private string CurrentData = "";
        private string CurrentError = "";

        private byte num1;
        private byte num2;

        //Control characters and abbreviations
        private readonly byte STX = 0x02;
        private readonly byte ETX = 0x03;
        private readonly byte EOT = 0x04;
        private readonly byte ENQ = 0x05;
        private readonly byte ACK = 0x06;
        private readonly byte NAK = 0x15;

        private readonly byte DefaultADR = 0x5D;

        private readonly int reactionTime = 1000;
        private readonly int transmissionAttempt = 3;

        //C;Code;Parameter

        //Enquiry
        private readonly List<byte> actualSpeed = new() { 0x30, 0x30, 0x36, 0x30, 0x34 };

        //Select


        //V;Value


        public CentrifugesDriver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        }

        private SerialPort Port;

        private bool StopHasBeenRequested;

        private object Lock = new object();

        private List<byte> DataBuffer = new List<byte>();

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
            {
                "80000001",
                "信号量溢出"
            },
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

        //Connect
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
            this.Port = new SerialPort(port, 9600, Parity.Even, 7, StopBits.One);
            this.Port.ReadTimeout = 3000;
            this.Port.Open();
            this.Port.DataReceived += this.Port_DataReceived;
            this.StopHasBeenRequested = false;
        }

        //Disconnect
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
                TraceLog("Error shutting down Centrifuges: " + ex.Message);
            }
        }

        //Log
        public void Log(string message)
        {
            if (this.TraceLog != null)
            {
                this.TraceLog(message);
            }
        }

        private Action<string> TraceLog;

        //ClearError
        private void ClearError()
        {
            this.CurrentError = string.Empty;
            this.CPS = string.Empty;
        }

        //BCC
        private byte GetBCC(byte[] data)
        {
            byte bcc = 0;
            int len = data.Length;
            for (int i = 0; i < len; i++)
            {
                bcc ^= data[i];
            }
            return bcc;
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

        //查询电报byte ADR, List<byte> parameters
        public string EnqueryTelegram()
        {
            this.ClearError();

            //List<byte> cmds = new() { STX, 0x5D, 0x30, 0x30, 0x36, 0x30, 0x34, 0x05 };

            byte ADR = 0x5D;

            byte[] parameters = { 0x30, 0x30, 0x36, 0x30, 0x34 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(ADR);
            cmds.AddRange(parameters);
            cmds.Add(ENQ);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            return System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray());
        }

        /// <summary>
        /// 选择电报
        /// </summary>
        /// <param name="timeout">超时时间</param>
        /// <returns></returns>
        public string SelectTelegram(double timeout)
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x36, 0x30, 0x34 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);
            this.WaitForComplete(timeout, true);
            return System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray());
        }

        /// <summary>
        /// 初始化消除NAK
        /// </summary>
        /// <returns></returns>
        public string Initialize()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x36, 0x38, 0x35 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.AddRange(parameters);
            cmds.Add(ENQ);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            if(BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-02-30-30-36-38-35-3D-30-30-30-30-03-05")
            {
                return "ACK";
            }
            else
            {
                return "请再次初始化";
            }
        }

        /// <summary>
        /// 初始化后读取状态
        /// </summary>
        /// <returns></returns>
        public string ReadPositioningHatchState()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x38 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.AddRange(parameters);
            cmds.Add(ENQ);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            return System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray());
        }

        /// <summary>
        /// 00634 state1
        /// 30 30 36 33 34
        /// </summary>
        /// <returns></returns>
        public string ReadCentrifugeState1()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x36, 0x33, 0x34 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.AddRange(parameters);
            cmds.Add(ENQ);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            return System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray());
        }

        /// <summary>
        /// 00635 state2
        /// 30 30 36 33 35
        /// </summary>
        /// <returns></returns>
        public string ReadCentrifugeState2()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x36, 0x33, 0x35 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.AddRange(parameters);
            cmds.Add(ENQ);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            return System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray());
        }

        /// <summary>
        /// 读取目标转子位置
        /// 00524
        /// 30 30 35 32 34
        /// </summary>
        /// <returns></returns>
        public string ReadTargetRotorPosition()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x34 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.AddRange(parameters);
            cmds.Add(ENQ);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            return System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray());
        }

        /// <summary>
        /// 00619
        /// Temperature
        /// </summary>
        /// <returns></returns>
        public string ReadTemperatureActualValue()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x36, 0x31, 0x39 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.AddRange(parameters);
            cmds.Add(ENQ);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            string transmittedData = System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray());
            if (transmittedData == null)
            {
                this.ClearError();
                throw new Exception("无温度返回信息");
            }

            byte[] centrifugesTransmittedData = this.DataBuffer.ToArray();

            byte[] transmittedTemperatureByte = centrifugesTransmittedData.Skip(10).Take(2).ToArray();

            string transmittedTemperature =  Encoding.UTF8.GetString(transmittedTemperatureByte);

            int transmittedTemperatureInt = Convert.ToInt32(transmittedTemperature, 16);

            int actualTemperature = transmittedTemperatureInt / 2 - 25;

            return actualTemperature.ToString();
        }

        /// <summary>
        /// 00618
        /// SetTemperatur
        /// </summary>
        /// <param name="temperature"></param>
        /// <returns></returns>
        public string SetTemperature(int temperature)
        {
            if(temperature < -20 || temperature>40)
            {
                throw new Exception("设定温度范围为-20 ~ 40 度");
            }

            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x36, 0x31, 0x38, 0x3D, 0x30, 0x30 };

            char[] transmittedDataHex = ((temperature + 25) * 2).ToString("X2").ToCharArray();

            byte[] transmittedDataByte = Encoding.Default.GetBytes(transmittedDataHex);

            List<byte> data = new List<byte>();
            data.AddRange(parameters);
            data.AddRange(transmittedDataByte);

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.AddRange(transmittedDataByte);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = data.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";
                
            }
            else if(BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
            {
                throw new Exception("NAK");
            }
            else
            {
                throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
            }
        }


        /// <summary>
        /// 开舱门
        /// </summary>
        /// <returns></returns>
        public string OpenHatch()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x36, 0x3D, 0x30, 0x30, 0x36, 0x30 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";

            }
            else if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
            {
                throw new Exception("NAK");
            }
            else
            {
                throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
            }
        }


        /// <summary>
        /// 关舱门
        /// </summary>
        /// <returns></returns>
        public string CloseHatch()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x36, 0x3D, 0x30, 0x30, 0x37, 0x30 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";

            }
            else if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
            {
                throw new Exception("NAK");
            }
            else
            {
                throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
            }
        }

        public void SetRuntime(int? runtimeMin, int? runtimeSec)
        {
            this.ClearError();

            if (runtimeMin == null && runtimeSec == null)
            {
                throw new ArgumentNullException("设定运行时间不能为空");
            }

            byte[] set601 = { 0x30, 0x30, 0x36, 0x30, 0x31, 0x3D };

            int runtime = (runtimeMin ?? 0) * 60 + runtimeSec ?? 0;

            char[] runtimeHex = runtime.ToString("X4").ToCharArray();

            byte[] runtimeByte = Encoding.Default.GetBytes(runtimeHex);

            List<byte> setRuntime = new();
            setRuntime.AddRange(set601);
            setRuntime.AddRange(runtimeByte);

            List<byte> setRuntimeCommand = new();
            setRuntimeCommand.Add(EOT);
            setRuntimeCommand.Add(DefaultADR);
            setRuntimeCommand.Add(STX);
            setRuntimeCommand.AddRange(setRuntime);
            setRuntimeCommand.Add(ETX);

            byte[] setRuntimeBccInput = setRuntime.Append(ETX).ToArray();
            byte setRuntimeBCC = GetBCC(setRuntimeBccInput);
            setRuntimeCommand.Add(setRuntimeBCC);

            //发送
            this.Port.Write(setRuntimeCommand.ToArray(), 0, setRuntimeCommand.Count);
            Thread.Sleep(reactionTime);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) != "5D-06")
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                else
                {
                    throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
                }

            }
        }

        public void SetRadius(int? radius)
        {
            if (radius == null || radius<10 || radius>330)
            {
                throw new ArgumentNullException("设定半径范围为10-330");
            }

            this.ClearError();

            byte[] set620 = { 0x30, 0x30, 0x36, 0x32, 0x30, 0x3D };

            char[] radiusHex = (radius??0).ToString("X4").ToCharArray();

            byte[] radiusByte = Encoding.Default.GetBytes(radiusHex);

            List<byte> setRadius = new();
            setRadius.AddRange(set620);
            setRadius.AddRange(radiusByte);

            List<byte> setRadiusCommand = new();
            setRadiusCommand.Add(EOT);
            setRadiusCommand.Add(DefaultADR);
            setRadiusCommand.Add(STX);
            setRadiusCommand.AddRange(setRadius);
            setRadiusCommand.Add(ETX);

            byte[] setRadiusBccInput = setRadius.Append(ETX).ToArray();
            byte setRadiusBCC = GetBCC(setRadiusBccInput);
            setRadiusCommand.Add(setRadiusBCC);

            //发送
            this.Port.Write(setRadiusCommand.ToArray(), 0, setRadiusCommand.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) != "5D-06")
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                else
                {
                    throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
                }

            }
        }

        public void SetSpeed(int? speed)
        {
            this.ClearError();

            if (speed == null)
            {
                throw new ArgumentNullException("设定速度不能为空");
            }

            byte[] set603 = { 0x30, 0x30, 0x36, 0x30, 0x33, 0x3D };

            char[] speedHex = (speed ?? 0).ToString("X4").ToCharArray();

            byte[] speedByte = Encoding.Default.GetBytes(speedHex);

            List<byte> setSpeed = new();
            setSpeed.AddRange(set603);
            setSpeed.AddRange(speedByte);

            List<byte> setSpeedCommand = new();
            setSpeedCommand.Add(EOT);
            setSpeedCommand.Add(DefaultADR);
            setSpeedCommand.Add(STX);
            setSpeedCommand.AddRange(setSpeed);
            setSpeedCommand.Add(ETX);

            byte[] setSpeedBccInput = setSpeed.Append(ETX).ToArray();
            byte setSpeedBCC = GetBCC(setSpeedBccInput);
            setSpeedCommand.Add(setSpeedBCC);

            //发送
            this.Port.Write(setSpeedCommand.ToArray(), 0, setSpeedCommand.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) != "5D-06")
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                else
                {
                    throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
                }

            }
        }

        public void SetRunUpLevel(int? runUpLevel)
        {
            if (runUpLevel == null || runUpLevel < 1 || runUpLevel > 9)
            {
                throw new ArgumentNullException("设定加速等级应在1-9之间");
            }

            this.ClearError();

            byte[] set611 = { 0x30, 0x30, 0x36, 0x31, 0x31, 0x3D };
            
            byte[] runUpLevelBytePR = { 0x38, 0x30, 0x30 };

            char[] runUpLevelHex = (runUpLevel ?? 0).ToString("X1").ToCharArray();

            byte[] runUpLevelByte = Encoding.Default.GetBytes(runUpLevelHex);

            List<byte> setRunUpLevel = new();
            setRunUpLevel.AddRange(set611);
            setRunUpLevel.AddRange(runUpLevelBytePR);
            setRunUpLevel.AddRange(runUpLevelByte);

            List<byte> setRunUpLevelCommand = new();
            setRunUpLevelCommand.Add(EOT);
            setRunUpLevelCommand.Add(DefaultADR);
            setRunUpLevelCommand.Add(STX);
            setRunUpLevelCommand.AddRange(setRunUpLevel);
            setRunUpLevelCommand.Add(ETX);

            byte[] setRunUpLevelBccInput = setRunUpLevel.Append(ETX).ToArray();
            byte setRunUpLevelBCC = GetBCC(setRunUpLevelBccInput);
            setRunUpLevelCommand.Add(setRunUpLevelBCC);

            //发送
            this.Port.Write(setRunUpLevelCommand.ToArray(), 0, setRunUpLevelCommand.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) != "5D-06")
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                else
                {
                    throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
                }

            }
        }

        public void SetRunDownLevel(int? runDownLevel)
        {
            if (runDownLevel == null || runDownLevel < 0 || runDownLevel > 9)
            {
                throw new ArgumentNullException("设定制动等级应在1-9之间");
            }

            this.ClearError();

            byte[] set612 = { 0x30, 0x30, 0x36, 0x31, 0x32, 0x3D };

            byte[] runDownLevelBytePR = { 0x38, 0x30, 0x30 };

            char[] runDownLevelHex = (runDownLevel ?? 0).ToString("X1").ToCharArray();

            byte[] runDownLevelByte = Encoding.Default.GetBytes(runDownLevelHex);

            List<byte> setRunDownLevel = new();
            setRunDownLevel.AddRange(set612);
            setRunDownLevel.AddRange(runDownLevelBytePR);
            setRunDownLevel.AddRange(runDownLevelByte);

            List<byte> setRunDownLevelCommand = new();
            setRunDownLevelCommand.Add(EOT);
            setRunDownLevelCommand.Add(DefaultADR);
            setRunDownLevelCommand.Add(STX);
            setRunDownLevelCommand.AddRange(setRunDownLevel);
            setRunDownLevelCommand.Add(ETX);

            byte[] setRunDownLevelBccInput = setRunDownLevel.Append(ETX).ToArray();
            byte setRunDownLevelBCC = GetBCC(setRunDownLevelBccInput);
            setRunDownLevelCommand.Add(setRunDownLevelBCC);

            //发送
            this.Port.Write(setRunDownLevelCommand.ToArray(), 0, setRunDownLevelCommand.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) != "5D-06")
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                else
                {
                    throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
                }

            }
        }

        public void StoreActivateProgram(int? programNumber)
        {
            if (programNumber == null || programNumber<1 || programNumber>89)
            {
                throw new ArgumentNullException("设定程序编号范围为1-89");
            }

            this.ClearError();

            byte[] set523 = { 0x30, 0x30, 0x35, 0x32, 0x33, 0x3D };

            char[] programNumberHex = (programNumber ?? 0).ToString("X2").ToCharArray();

            byte[] programNumberByte = Encoding.Default.GetBytes(programNumberHex);

            byte[] programNumberBytePos = { 0x31, 0x38 };

            List<byte> setProgramNumber = new();
            setProgramNumber.AddRange(set523);
            setProgramNumber.AddRange(programNumberByte);
            setProgramNumber.AddRange(programNumberBytePos);

            List<byte> setProgramNumberCommand = new();
            setProgramNumberCommand.Add(EOT);
            setProgramNumberCommand.Add(DefaultADR);
            setProgramNumberCommand.Add(STX);
            setProgramNumberCommand.AddRange(setProgramNumber);
            setProgramNumberCommand.Add(ETX);

            byte[] setProgramNumberBccInput = setProgramNumber.Append(ETX).ToArray();
            byte setProgramNumberBCC = GetBCC(setProgramNumberBccInput);
            setProgramNumberCommand.Add(setProgramNumberBCC);

            //发送
            this.Port.Write(setProgramNumberCommand.ToArray(), 0, setProgramNumberCommand.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) != "5D-06")
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                else
                {
                    throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
                }

            }
        }

        public string DefineProgram(int? programNumber,int? runtimeMin,int? runtimeSec,int? radius,int? speed,int? runUpLevel, int? runDownLevel)
        {
            Initialize();

            SetRuntime(runtimeMin, runtimeSec);

            SetRadius(radius);

            SetSpeed(speed);

            SetRunUpLevel(runUpLevel);

            SetRunDownLevel(runDownLevel);

            StoreActivateProgram(programNumber);

            return "Define Success";
        }


        public string RecallProgram(int? programNumber)
        {
            if (programNumber == null || programNumber < 1 || programNumber > 89)
            {
                throw new ArgumentNullException("选择程序编号范围为1-89");
            }

            this.ClearError();

            byte[] set523 = { 0x30, 0x30, 0x35, 0x32, 0x33, 0x3D };

            char[] programNumberHex = (programNumber ?? 0).ToString("X2").ToCharArray();

            byte[] programNumberByte = Encoding.Default.GetBytes(programNumberHex);

            byte[] programNumberBytePos = { 0x30, 0x34 };

            List<byte> setProgramNumber = new();
            setProgramNumber.AddRange(set523);
            setProgramNumber.AddRange(programNumberByte);
            setProgramNumber.AddRange(programNumberBytePos);

            List<byte> setProgramNumberCommand = new();
            setProgramNumberCommand.Add(EOT);
            setProgramNumberCommand.Add(DefaultADR);
            setProgramNumberCommand.Add(STX);
            setProgramNumberCommand.AddRange(setProgramNumber);
            setProgramNumberCommand.Add(ETX);

            byte[] setProgramNumberBccInput = setProgramNumber.Append(ETX).ToArray();
            byte setProgramNumberBCC = GetBCC(setProgramNumberBccInput);
            setProgramNumberCommand.Add(setProgramNumberBCC);

            //发送
            this.Port.Write(setProgramNumberCommand.ToArray(), 0, setProgramNumberCommand.Count);
            Thread.Sleep(reactionTime);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";
                
            }
            else
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
            }
        }

        /// <summary>
        ///Run
        /// </summary>
        /// <returns></returns>
        public string RunProgram()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x31, 0x3D, 0x30, 0x30, 0x30, 0x32 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";

            }
            else
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
            }
        }

        /// <summary>
        /// Stop
        /// </summary>
        /// <returns></returns>
        public string StopProgram()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x31, 0x3D, 0x30, 0x30, 0x30, 0x31 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";

            }
            else
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
            }
        }
        /// <summary>
        /// LockUserLock5
        /// 30 30 36 33 33 3D 30 30 38 30
        /// </summary>
        /// <returns></returns>
        public string LockUserLock5()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x36, 0x33, 0x33, 0x3D, 0x30, 0x30, 0x38, 0x30 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";

            }
            else
            {
                if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-15")
                {
                    throw new Exception("NAK");
                }
                throw new Exception(System.Text.Encoding.UTF8.GetString(this.DataBuffer.ToArray()));
            }
        }


        /// <summary>
        /// 快速移动位置
        /// </summary>
        /// <returns></returns>
        public string MovePositionFast()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x36, 0x3D, 0x30, 0x30, 0x30, 0x32 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(20000);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";
            }
            else
            {
                throw new Exception("NAK");
            }

            
        }


        public string ENDMovePosition()
        {
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x36, 0x3D, 0x30, 0x30, 0x38, 0x30 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(10000);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";
            }
            else
            {
                throw new Exception("NAK");
            }
        }


        /// <summary>
        /// 目标板位转至一号位
        /// </summary>
        /// <returns></returns>
        public string MovePosition1()
        {
            Initialize();
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x34, 0x3D, 0x30, 0x34, 0x30, 0x31 };
            
            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                MovePositionFast();
            }
            else
            {
                throw new Exception("NAK");
            }

            return "ACK";
        }

        public string MovePosition2()
        {
            Initialize();

            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x34, 0x3D, 0x30, 0x34, 0x30, 0x32 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                MovePositionFast();

            }
            else
            {
                throw new Exception("NAK");
            }

            return "ACK";
        }

        public string MovePosition3()
        {
            Initialize();

            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x34, 0x3D, 0x30, 0x34, 0x30, 0x33 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);
            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                MovePositionFast();

            }
            else
            {
                throw new Exception("NAK");
            }

            return "ACK";
        }

        public string MovePosition4()
        {

            Initialize();
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x34, 0x3D, 0x30, 0x34, 0x30, 0x34 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                MovePositionFast();

            }
            else
            {
                throw new Exception("NAK");
            }

            return "ACK";
        }


        
        /// <summary>
        ///终止定位
        /// </summary>
        /// <returns></returns>
         public string TerminatePositioning()
         {
            Initialize();
            this.ClearError();

            byte[] parameters = { 0x30, 0x30, 0x35, 0x32, 0x36, 0x3D, 0x30, 0x30, 0x38, 0x30 };

            List<byte> cmds = new();
            cmds.Add(EOT);
            cmds.Add(DefaultADR);
            cmds.Add(STX);
            cmds.AddRange(parameters);
            cmds.Add(ETX);

            //计算BCC
            byte[] bccInput = parameters.Append(ETX).ToArray();
            byte BCC = GetBCC(bccInput);
            //添加BCC
            cmds.Add(BCC);

            //发送
            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(10000);


            if (BitConverter.ToString(this.DataBuffer.ToArray()) == "5D-06")
            {
                return "ACK";

            }
            else
            {
                throw new Exception("NAK");
            }
            
        }
        //取板
        public bool TakePlateCommand(int location)
        {
            this.ClearError();

            string[] arr = location.ToString().Trim().Split(',');

            List<byte> cmds = new List<byte>();
            foreach (var item in arr)
            {
                if (item.Trim().Length == 0) continue;

                cmds.Add(byte.Parse(item));
            }

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(1000);

            return true;
        }

        //退板
        public bool RefundPlateCommand(int location)
        {
            this.ClearError();

            string[] arr = location.ToString().Trim().Split(',');

            List<byte> cmds = new List<byte>();
            foreach (var item in arr)
            {
                if (item.Trim().Length == 0) continue;

                cmds.Add(byte.Parse(item));
            }

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(1000);

            return true;
        }

        //离心机顺时针转动
        public void RotateLocation(int location)
        {

        }

        //报告当前位置
        public int ReportLocation()
        {
            return 1;
        }



        //运行离心机
        public void SetProgram(int? constantSpeed = -1, int? constantTemperature = -1, int? runTime = -1)
        {
            if (constantSpeed == null)
                throw new InvalidOperationException("Warning: ");
            if (constantTemperature == null)
                throw new InvalidOperationException("Warning: ");
            if (runTime < 0)
                throw new InvalidOperationException("Warning: ");

            int constantRunTime = runTime.Value;

            autoResetEvent.Reset();

            //等待完成的信号
            if (!autoResetEvent.WaitOne(constantRunTime))
            {
                try
                {
                    watcher.Dispose();
                    watcher = null;

                    nextWatcher.Dispose();
                    nextWatcher = null;
                }
                catch
                { }
                throw new Exception("0672超时");
            }

        }

        public static AutoResetEvent autoResetEvent = new AutoResetEvent(false);


        public static long fileLength = 0;
        public static FileSystemWatcher watcher = null;

        //public static long nextFileLength = 0;
        public static FileSystemWatcher nextWatcher = null;

        public static string logname = string.Empty;


        public static object monitor = new object();








    }
}
