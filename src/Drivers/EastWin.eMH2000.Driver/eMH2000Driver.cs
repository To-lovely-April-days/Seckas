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
using System.Windows.Controls;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;

namespace EastWin.eMH2000.Driver
{
    public class eMH2000Driver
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

       
        private readonly int reactionTime = 500;
        private readonly int transmissionAttempt = 3;


        public eMH2000Driver(Action<string> traceLog)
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

        public static byte[] ConvertHexStringToBytes(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if (hexString.Length % 2 != 0)
            {
                throw new ArgumentException("参数长度不正确,必须是偶数位。");
            }
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
            {
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            }

            return returnBytes;
        }

        public static string ByteArrayToHexString(byte[] data)
        {

            StringBuilder sb = new StringBuilder(data.Length * 3);

            foreach (byte b in data)
            {

                sb.Append(Convert.ToString(b, 16).PadLeft(2, '0'));

            }
            return sb.ToString().ToUpper();
        }


        private void ProcessMessage(List<byte> message)
        {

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
            this.Port = new SerialPort(port, 115200, Parity.None, 8, StopBits.One);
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
                TraceLog("Error shutting down eMH2000: " + ex.Message);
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


        /// <summary>
        /// ccr16 高位在前
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public byte[] GetCrc16(byte[] bytes)
        {
            byte crcRegister_H = 0xFF, crcRegister_L = 0xFF;// 预置一个值为 0xFFFF 的 16 位寄存器

            byte polynomialCode_H = 0xA0, polynomialCode_L = 0x01;// 多项式码 0xA001

            for (int i = 0; i < bytes.Length; i++)
            {
                crcRegister_L = (byte)(crcRegister_L ^ bytes[i]);

                for (int j = 0; j < 8; j++)
                {
                    byte tempCRC_H = crcRegister_H;
                    byte tempCRC_L = crcRegister_L;

                    crcRegister_H = (byte)(crcRegister_H >> 1);
                    crcRegister_L = (byte)(crcRegister_L >> 1);
                    // 高位右移前最后 1 位应该是低位右移后的第 1 位：如果高位最后一位为 1 则低位右移后前面补 1
                    if ((tempCRC_H & 0x01) == 0x01)
                    {
                        crcRegister_L = (byte)(crcRegister_L | 0x80);
                    }

                    if ((tempCRC_L & 0x01) == 0x01)
                    {
                        crcRegister_H = (byte)(crcRegister_H ^ polynomialCode_H);
                        crcRegister_L = (byte)(crcRegister_L ^ polynomialCode_L);
                    }
                }
            }

            return new byte[] { crcRegister_H, crcRegister_L };
        }

        public byte[] GetCrc16(List<byte> bytes)
        {
            byte crcRegister_H = 0xFF, crcRegister_L = 0xFF;// 预置一个值为 0xFFFF 的 16 位寄存器

            byte polynomialCode_H = 0xA0, polynomialCode_L = 0x01;// 多项式码 0xA001

            for (int i = 0; i < bytes.Count; i++)
            {
                crcRegister_L = (byte)(crcRegister_L ^ bytes[i]);

                for (int j = 0; j < 8; j++)
                {
                    byte tempCRC_H = crcRegister_H;
                    byte tempCRC_L = crcRegister_L;

                    crcRegister_H = (byte)(crcRegister_H >> 1);
                    crcRegister_L = (byte)(crcRegister_L >> 1);
                    // 高位右移前最后 1 位应该是低位右移后的第 1 位：如果高位最后一位为 1 则低位右移后前面补 1
                    if ((tempCRC_H & 0x01) == 0x01)
                    {
                        crcRegister_L = (byte)(crcRegister_L | 0x80);
                    }

                    if ((tempCRC_L & 0x01) == 0x01)
                    {
                        crcRegister_H = (byte)(crcRegister_H ^ polynomialCode_H);
                        crcRegister_L = (byte)(crcRegister_L ^ polynomialCode_L);
                    }
                }
            }

            return new byte[] { crcRegister_H, crcRegister_L };
        }

        public void CheckRespondsCrc16(byte[] responds)
        {
            byte[] checkresponds = responds.Take(responds.Count() - 2).ToArray();

            byte[] checkCrc = GetCrc16(checkresponds);

            List<byte> checkResult = new();
            checkResult.AddRange(checkresponds);
            checkResult.AddRange(checkCrc);

            if (!Enumerable.SequenceEqual(responds, checkResult))
            {
                throw new Exception("crc校验错误，请重试");
            }
        }

        /// <summary>
        /// responds universal check
        /// </summary>
        /// <param name="usefulResponds"></param>
        public string Check(byte usefulResponds)
        {
            if (usefulResponds == 0x00)
            {
                return "失败";
            }

            if (usefulResponds == 0x01)
            {
                return "成功";
            }

            if (usefulResponds == 0x03)
            {
                return "功能错误";
            }

            if (usefulResponds == 0x04)
            {
                return "寄存器地址越界";
            }

            return "未知参数";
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

        /// <summary>
        /// query
        /// </summary>
        /// <returns></returns>
        public (string,string, string, string, string, string, string, string, string, string) Initialize()
        {
            this.ClearError();

            byte[] parameters = { 0x02, 0x02, 0x00, 0x14, 0x00, 0x0f };

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            string result = "失败";
            string snAscii = string.Empty;
            string version = string.Empty;
            string grabStatus = string.Empty;
            string moduleTemperature = string.Empty;
            string innerTemperatureInner = string.Empty;
            string readSpeed = string.Empty;
            string equipmentStatus = string.Empty;
            string timeLeft = string.Empty;
            string equipmentFault = string.Empty;

            if (responds[0] == 0x02 && responds[1] == 0x02 && responds[2] == 0x00 && responds[3] == 0x14)
            {
                 snAscii = BitConverter.ToString(responds.Skip(4).Take(14).ToArray());

                 version = BitConverter.ToString(responds.Skip(18).Take(2).ToArray());




                var positionStateByte = responds[21];
                
                var positionStateBin = System.Convert.ToString(positionStateByte, 2).PadLeft(5, '0').ToCharArray();

                var palletPosition = positionStateBin[positionStateBin.Count()-1];

                var reserved = positionStateBin[positionStateBin.Count()-2];

                var mechanismMotor = positionStateBin[positionStateBin.Count()-3];

                var grabMechanismLock = positionStateBin[positionStateBin.Count()-4];

                var lockElectromagnet = positionStateBin[positionStateBin.Count()-5];

                

                //if (palletPosition == 49 && lockElectromagnet == 49) {  result ="模块为定位状态;"; }

                if(palletPosition == 49 && reserved == 48 && mechanismMotor == 49 && lockElectromagnet == 49) { grabStatus = "打开;"; } else { grabStatus = "闭合;"; }

                //if(mechanismMotor == 48 && reserved == 49) { result += "可运行;"; }


                byte[] tempResponds = responds.Skip(22).Take(2).ToArray();

                string transmittedTemperature = ByteArrayToHexString(tempResponds);

                double transmittedTemperatureInt = Convert.ToInt32(transmittedTemperature, 16);

                double actualTemperature = transmittedTemperatureInt / 10;

                moduleTemperature = actualTemperature.ToString() + "℃;";



                byte[] speedResponds = responds.Skip(24).Take(2).ToArray();

                string transmittedSpeed = ByteArrayToHexString(speedResponds);

                int transmittedSpeedInt = Convert.ToInt32(transmittedSpeed, 16);

                readSpeed = transmittedSpeedInt.ToString() + ";";



                byte[] tempRespondsInner = responds.Skip(26).Take(2).ToArray();

                string transmittedTemperatureInner = ByteArrayToHexString(tempRespondsInner);

                double transmittedTemperatureIntInner = Convert.ToInt32(transmittedTemperatureInner, 16);

                double actualTemperatureInner = transmittedTemperatureIntInner / 10;

                innerTemperatureInner = actualTemperatureInner.ToString() + "℃;";


                var runningStateByte = responds[29];
                if(runningStateByte == 0x01)
                {
                    equipmentStatus = "运行中;";
                }
                else if(runningStateByte == 0x00)
                {
                    equipmentStatus = "待机中;";
                }
                else
                {
                    equipmentStatus = "未检测到，请检查连接;";
                }



                byte[] timeResponds = responds.Skip(30).Take(2).ToArray();

                string transmittedtime = ByteArrayToHexString(timeResponds);

                int transmittedtimeInt = Convert.ToInt32(transmittedtime, 16);

                string readtime =  transmittedtimeInt.ToString() + ";";

                if (transmittedtimeInt == 9999) { readtime = "无限制;"; }

                timeLeft = readtime;



                var faultStateByte = responds[33];

                var faultStateBin = System.Convert.ToString(faultStateByte, 2).PadLeft(5, '0').ToCharArray();

                var palletPositionFault = faultStateBin[faultStateBin.Count() - 1];
                if (palletPositionFault == 49) { equipmentFault += "托板定位故障"; }

                var grabMechanismFault = faultStateBin[faultStateBin.Count() - 2];
                if (grabMechanismFault == 49) { equipmentFault += "抓板机构故障"; }

                var temperatureSensorFault = faultStateBin[faultStateBin.Count() - 3];
                if (temperatureSensorFault == 49) { equipmentFault += "温度传感器故障"; }

                var warmingFault = faultStateBin[faultStateBin.Count() - 4];
                if (warmingFault == 49) { equipmentFault += "升温故障"; }

                var rotateSpeedFault = faultStateBin[faultStateBin.Count() - 5];
                if (rotateSpeedFault == 49) { equipmentFault += "转速故障"; }

                if (equipmentFault == string.Empty) { equipmentFault = "无"; }

                return (result=DateTime.Now+" 成功",snAscii, version, grabStatus, moduleTemperature, innerTemperatureInner, readSpeed, equipmentStatus, timeLeft, equipmentFault);
            }
            else
            {
                return (result = DateTime.Now + "失败","", "", "", "", "", "", "", "", "");
            }


        }


      

        /// <summary>
        /// 设定温度
        /// </summary>
        /// <param name="sw"></param>
        /// <param name="setTemperature"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string SetTemperature(bool sw, double temperature)
        {
            if (4.0 > temperature || temperature > 90.0)
            {
                throw new Exception("温度设定为4~90;超过界限");
            }

            this.ClearError();

            List<byte> parameters = new();

            byte[] fixedPR = { 0x02, 0x01, 0x00, 0x01, 0x00, 0x02, 0x00 };
            byte tempControl = new byte();
            if (sw == true)
            {
                tempControl = 0x01;
            }
            else
            {
                tempControl = 0x00;
            }

            int temperatureDEC = (int)(temperature * 10);

            string temperatureHex = (temperatureDEC).ToString("X4");

            byte[] temperatureByte = ConvertHexStringToBytes(temperatureHex);
            parameters.AddRange(fixedPR);
            parameters.Add(tempControl);
            parameters.AddRange(temperatureByte);

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0]==0x02 && responds[1] == 0x01 && responds[2] == 0x00 && responds[3] == 0x01) 
            {
                byte usefulResponds = responds.Skip(5).First();

                return Check(usefulResponds);
            }
            else
            {
                throw new Exception("返回非温控反馈");
            }
        }

        /// <summary>
        /// 读取温度是目标温度，设定温度
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public (string,string) ReadTemperature()
        {
            this.ClearError();

            byte[] parameters = { 0x02, 0x02, 0x00, 0x01, 0x00, 0x02 };

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0] == 0x02 && responds[1] == 0x02 && responds[2] == 0x00 && responds[3] == 0x01)
            {
                byte tempControlResponds = responds.Skip(5).First();

                string tempControl;

                if (tempControlResponds == 0x00)
                    tempControl = "关闭;";
                else if (tempControlResponds == 0x01)
                    tempControl = "开启;";
                else
                    tempControl = "读取失败;";

                byte[] tempResponds = responds.Skip(6).Take(2).ToArray();

                string transmittedTemperature = ByteArrayToHexString(tempResponds);

                double transmittedTemperatureInt = Convert.ToInt32(transmittedTemperature, 16);

                double targetTemperature = transmittedTemperatureInt / 10;

                string readTemperature = targetTemperature.ToString()+ "℃;";

                return (tempControl,readTemperature);
            }
            else
            {
                throw new Exception("返回非温度反馈");
            }

        }


        public (string,string,string,string) ReadTemperatureAll()
        {
            var initialize = Initialize();
            Thread.Sleep(reactionTime);
            var readTemperature = ReadTemperature();

            string moduleTemperature = initialize.Item5;
            string innerTemperatureInner = initialize.Item6;
            string tempControl = readTemperature.Item1;
            string targetTemperature = readTemperature.Item2;
            return (tempControl, targetTemperature, moduleTemperature, innerTemperatureInner);
        }

        /// <summary>
        /// 设置速度
        /// </summary>
        /// <param name="speed"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string SetSpeed(int speed ,int time)
        {
            if (200 > speed || speed > 3000)
            {
                throw new Exception("速度限定为200~3000;超过界限");
            }

            if (0> time || time>3600)
            {
                throw new Exception("时间限定为0~3600；设为0时为无限时");
            }

            this.ClearError();

            List<byte> parameters = new();

            byte[] fixedPR = { 0x02, 0x01, 0x00, 0x03, 0x00, 0x02};

            string speedHex = (speed).ToString("X4");

            byte[] speedByte = ConvertHexStringToBytes(speedHex);

            string timeHex = (time).ToString("X4");

            byte[] timeByte = ConvertHexStringToBytes(timeHex);

            parameters.AddRange(fixedPR);
            parameters.AddRange(speedByte);
            parameters.AddRange(timeByte);

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0] == 0x02 && responds[1] == 0x01 && responds[2] == 0x00 && responds[3] == 0x03)
            {
                byte usefulResponds = responds.Skip(5).First();

                return Check(usefulResponds);
            }
            else
            {
                throw new Exception("返回非速度设置反馈");
            }
        }

        public (string,string) ReadTargetSpeed()
        {
            this.ClearError();

            byte[] parameters = { 0x02, 0x02, 0x00, 0x03, 0x00, 0x02 };

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0] == 0x02 && responds[1] == 0x02 && responds[2] == 0x00 && responds[3] == 0x03)
            {

                byte[] speedResponds = responds.Skip(4).Take(2).ToArray();

                string transmittedSpeed = ByteArrayToHexString(speedResponds);

                int transmittedSpeedInt = Convert.ToInt32(transmittedSpeed, 16);

                string readSpeed =  transmittedSpeedInt.ToString()+";";

                byte[] timeResponds = responds.Skip(6).Take(2).ToArray();

                string transmittedtime = ByteArrayToHexString(timeResponds);

                int transmittedtimeInt = Convert.ToInt32(transmittedtime, 16);

                string readtime = transmittedtimeInt.ToString() + ";";

                if (transmittedtimeInt == 0) { readtime = "运行时间：无限制时间;"; }

                return (readSpeed, readtime);
            }
            else
            {
                throw new Exception("返回非速度查询反馈");
            }

        }

        public (string,string,string,string)ReadSpeedAll()
        {
            var initialize = Initialize();
            Thread.Sleep(reactionTime);
            var readSpeed = ReadTargetSpeed();

            string actualSpeed = initialize.Item7;
            string timeLeft = initialize.Item9;
            string setSpeed = readSpeed.Item1;
            string settime = readSpeed.Item2;
            return (actualSpeed, timeLeft, setSpeed, settime);

        }
        /// <summary>
        /// Run
        /// </summary>
        /// <returns></returns>
        public string Run()
        {
            this.ClearError();

            byte[] parameters = { 0x02, 0x01, 0x00, 0x05, 0x00, 0x01, 0x00, 0x01 };

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0] == 0x02 && responds[1] == 0x01 && responds[2] == 0x00 && responds[3] == 0x05)
            {
                byte usefulResponds = responds.Skip(5).First();

                return Check(usefulResponds);
            }
            else
            {
                throw new Exception("返回非运行反馈");
            }
        }

        /// <summary>
        /// Stop
        /// </summary>
        /// <returns></returns>
        public string Stop()
        {
            this.ClearError();

            byte[] parameters = { 0x02, 0x01, 0x00, 0x05, 0x00, 0x01, 0x00, 0x00 };

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0] == 0x02 && responds[1] == 0x01 && responds[2] == 0x00 && responds[3] == 0x05)
            {
                byte usefulResponds = responds.Skip(5).First();

                return Check(usefulResponds);
            }
            else
            {
                throw new Exception("返回非停止反馈");
            }
        }

        /// <summary>
        /// UNLock
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string UnLockPlate()
        {
            this.ClearError();

            byte[] parameters = { 0x02, 0x01, 0x00, 0x06, 0x00, 0x01, 0x00, 0x01 };

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0] == 0x02 && responds[1] == 0x01 && responds[2] == 0x00 && responds[3] == 0x06)
            {
                byte usefulResponds = responds.Skip(5).First();

                return Check(usefulResponds);
            }
            else
            {
                throw new Exception("返回非上下板控制反馈");
            }
        }

      

        /// <summary>
        /// Lock Plate
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public string LockPlate()
        {
            this.ClearError();

            byte[] parameters = { 0x02, 0x01, 0x00, 0x07, 0x00, 0x01, 0x00, 0x01 };

            byte[] parametersCrc = GetCrc16(parameters);

            List<byte> cmds = new();
            cmds.AddRange(parameters);
            cmds.AddRange(parametersCrc);

            this.Port.Write(cmds.ToArray(), 0, cmds.Count);
            Thread.Sleep(reactionTime);

            byte[] responds = this.DataBuffer.ToArray();

            CheckRespondsCrc16(responds);

            if (responds[0] == 0x02 && responds[1] == 0x01 && responds[2] == 0x00 && responds[3] == 0x07)
            {
                byte usefulResponds = responds.Skip(5).First();

                return Check(usefulResponds);
            }
            else
            {
                throw new Exception("返回非锁板控制反馈");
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
