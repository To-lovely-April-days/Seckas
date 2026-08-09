using BioFoundry.ApplicationManager.CommonModels;
using BioFoundry.ApplicationManager.Utilities;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.VisualBasic;
using NPOI.OpenXmlFormats.Wordprocessing;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using static BioHandler.RotationShelf.Driver.NativeMethods;

namespace BioHandler.RotationShelf.Driver
{ 
    public class RotationShelfDriver
    {
        private int deviceType = 4;
        private int deviceInd = 0;
        private int canInd = 0;
        private double mOffsetAngle = 0; 
        private bool isConnect = false;
        private NativeMethods.VCI_CAN_OBJ[] mGetBuffer = new NativeMethods.VCI_CAN_OBJ[10];
        private string msg = string.Empty;

        private Action<string> TraceLog;
        public RotationShelfDriver(int deviceInd, int canInd, Action<string> traceLog)
        { 
            this.deviceInd = deviceInd;
            this.canInd = canInd; 
            TraceLog = traceLog;
        
        }

        public void Close()
        {
            if (isConnect)
            {
                NativeMethods.VCI_CloseDevice(4, 0); 
                isConnect = false; 
            }
            Log("关闭Can");
        }
        //连接CAN
        public void Connect(string timing0= "&H00", string timing1= "&H14")
        {
            NativeMethods.VCI_INIT_CONFIG vci_init_config = new NativeMethods.VCI_INIT_CONFIG();
            vci_init_config.AccCode = (int)Math.Round(Conversion.Val("&H00000000"));
            vci_init_config.AccMask = (int)Math.Round(Conversion.Val("&HFFFFFFFF"));
            vci_init_config.Filter = 1;
            vci_init_config.Mode = 0;
            vci_init_config.Timing0 = (byte)Math.Round(Conversion.Val(timing0));
            vci_init_config.Timing1 = (byte)Math.Round(Conversion.Val(timing1));

            Close();

            isConnect = false;
             msg = string.Empty;
            if (NativeMethods.VCI_OpenDevice(deviceType, deviceInd, 0) != 1)
            {
                msg = "打开Can失败"; 
            }
            else if (NativeMethods.VCI_InitCAN(deviceType, deviceInd, canInd, ref vci_init_config) != 1)
            {
                msg = "初始化Can失败";
            }
            else if (NativeMethods.VCI_StartCAN(deviceType, deviceInd, canInd) != 1)
            {
                msg = "启动Can失败"; 
            }
            else
            {
                isConnect = true;
                msg = "Can连接成功";
                //复位板架
             string response=   SendData(0, "SH3A", true);

                if (response.Contains("RS=R"))
                {
                    response = SendData(0, $"IP", true);
                    string resPlusStr = response.Replace("\r", "").Replace("IP=", "").Replace("RS=R", "");

                    int resPlusNum = Convert.ToInt32(resPlusStr);
                    var actAngle = (resPlusNum / 10000.0) * 360.0;
                    mOffsetAngle = (int)actAngle;
                    response = $"连接成功，初始角度={actAngle}°";
                }
            }
            Log(msg);
            if(isConnect==false)
            {
                throw new Exception(msg);
            }
        }

        public string SendData(int frameId, string data, bool readResponse=true)
        {
            string response = string.Empty;
            if (isConnect==false) return response;

           var vci_can_obj = BuildCanObj(frameId);

             Int16 i = 0; 
            string str = data + "\r";
            if (str.Length < 9)
            {
                for ( i = 0; i < str.Length; i++)
                {
                    vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(i, 1))));
                }
                vci_can_obj.DataLen = (byte)(str.Length);

                int res = NativeMethods.VCI_Transmit(deviceType, deviceInd, canInd, ref vci_can_obj, 1);
                if (res != 1)
                {
                    throw new Exception($"发送数据失败：FrameID={frameId},Value={data}");
                } 
            }
            else
            {
                for ( i = 0; i < 8; i++)
                {
                    vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(i, 1))));
                }
                vci_can_obj.DataLen = 8;

                if (NativeMethods.VCI_Transmit(deviceType, deviceInd, canInd, ref vci_can_obj, 1) != 1)
                {
                    throw new Exception($"发送数据失败：FrameID={frameId},Value={data}");
                }

                for ( i = 0; i < str.Length - 8; i++)
                {
                    vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(8 + i, 1))));
                }
                vci_can_obj.DataLen = (byte)(str.Length - 8);

                if (NativeMethods.VCI_Transmit(deviceType, deviceInd, canInd, ref vci_can_obj, 1) != 1)
                {
                    throw new Exception($"发送数据失败：FrameID={frameId},Value={data}");
                }
            }
             
            if(readResponse)
            {
                 response = RecieveData(); 
            }
            return response;
        }

        private NativeMethods.VCI_CAN_OBJ BuildCanObj(int frameId)
        {
            NativeMethods.VCI_CAN_OBJ vci_can_obj = new NativeMethods.VCI_CAN_OBJ(); 
            vci_can_obj.ID = frameId;
            vci_can_obj.ExternFlag = 0;
            vci_can_obj.RemoteFlag = 0;
            vci_can_obj.SendType = 0;
            vci_can_obj.data = new byte[8];
            return vci_can_obj;
        }


        public string RecieveData()
        {
            int m_lenght = 0;
           string  rxStr = string.Empty;

            Stopwatch sp= Stopwatch.StartNew();
            while (sp.ElapsedMilliseconds<5000)
            {
                Thread.Sleep(10);
                if (isConnect == false) continue;

                int num =NativeMethods.VCI_GetReceiveNum(deviceType, deviceInd, canInd); 
                if (num == 0) continue;

                m_lenght = NativeMethods.VCI_Receive(deviceType, deviceInd, canInd, mGetBuffer, 10, 10);

                for (int i = 0; i < m_lenght; i++)
                {
                    if (mGetBuffer[i].RemoteFlag == 0)
                    {
                        string tmpstr = "";
                        if (mGetBuffer[i].DataLen == 1 && mGetBuffer[i].data[0] == 13)    continue;

                        if (mGetBuffer[i].DataLen > 12)  mGetBuffer[i].DataLen = 12;


                        for (int j = 0; j < mGetBuffer[i].DataLen; j++)
                        {
                            tmpstr = Convert.ToChar(mGetBuffer[i].data[j]).ToString();
                            rxStr += tmpstr;
                        }
                    }
                }

                break;
            }
            sp.Stop();
            return rxStr;
        }

        public double Rotate(double angle)
        {
            angle = angle- mOffsetAngle;
            int plus = (int)((angle / 360.0) * 10000);
            SendData(frameId: 0, $"DI{plus}", false);
            string res = string.Empty; 
           

            string res1 = SendData(0, $"FP", true);
        
            Thread.Sleep(1000);
            //等待命令运行完成，运行完成反馈的是RS=S
            res = SendData(0, $"IP", true);

            msg = string.Empty;
            if (string.IsNullOrEmpty(res))
            {
                msg = "旋转命令执行失败";
                Log(msg);
                throw new Exception(msg);
            }

            // string resPlusStr = System.Text.RegularExpressions.Regex.Replace(res,  @"-?[0-9]+", "");
            string resPlusStr = res.Replace("\r", "").Replace("IP=", "").Replace("RS=R","");
            if (string.IsNullOrEmpty(resPlusStr))
            {
                msg = "旋转命令执行失败";
                Log(msg);
                throw new Exception(msg);
            }

            int resPlusNum = Convert.ToInt32(resPlusStr);
            var actAngle = (resPlusNum / 10000.0) * 360.0;
            if (resPlusNum < plus - 100 || resPlusNum > plus + 100)
            {
                msg = $"旋转不到位：要求旋转 {angle}，实际旋转 {actAngle}";
                Log(msg);
                throw new Exception(msg);
            }
            Log("旋转 {angle}° 成功");
            return actAngle;
        }
        public void Log(string message)
        {
            if (this.TraceLog == null)
                return;
            this.TraceLog(message);
        }

    }
}
