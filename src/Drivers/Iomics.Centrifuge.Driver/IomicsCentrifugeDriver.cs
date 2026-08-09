using AiAo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.Primes;
using System.Windows.Forms;
using System.Xml;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using static Iomics.Centrifuge.Driver.IomicsCentrifugeDriver;
using System.IO;
using NPOI.SS.Formula.Functions;
using System.Reflection.Metadata;


namespace Iomics.Centrifuge.Driver
{
    public class IomicsCentrifugeDriver
    {
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_CLOSE = 0xF060;
        private System.Timers.Timer timer;
        private Action<string> TraceLog;//日志记录
      
        private bool isinitialization = false;
       
        public void Log(string message)
        {
            if (this.TraceLog != null)
            {
                this.TraceLog(message);
            }
        }
        public IomicsCentrifugeDriver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        }
        public delegate void UpdateFClearEroorEventNotify();
        private int OpenAwaitTiem=30;
        private int OpenBwaitTiem = 30;
        private int ClosDoorwaitTiem = 30;
        private int InitMotorTiem = 60;
        private int StopTime = 60;
        private int ResetStateTime=60;
        private string INIPath = Convert.ToString(System.AppDomain.CurrentDomain.BaseDirectory) + "\\Config\\CanCfg.ini";
        public UpdateFClearEroorEventNotify EventClearEroorNotify { get; set; }
        public void Pause(bool isPaused)
        {

        }

        public void SystemReset() { }

       
        private int fnCallBackSendData(string AInCmd, int ASizeIn, [MarshalAs(UnmanagedType.LPStr, SizeParamIndex = 3)] StringBuilder AOutResult, ref int ASizeOut)
        {
            

            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd(AInCmd);
            XMLResult Result = new XMLResult();
            int nReturn = 1;
            int iRet = 0;
            bool bRet = true;
            if (DispatchCmd.NodeName.ToUpper() == "AiAo".ToUpper())
            {
                if (DispatchCmd.CmdName.ToUpper() == "WriteLog".ToUpper())  //日志记录
                {
                   /* XMLWriteLogArgs Args = new XMLWriteLogArgs(DispatchCmd.CmdArgs);
                    string pattern = @"Name:\[(\w+)\],Atom:\[(\w+)\],Len:\[(\d+)\],Params:\[(\w+)=(\d+)\],Result:\[(\w+)\]";
                    Match match = Regex.Match(Args.strLog, pattern);
                    if (match.Success)
                    {
                        if (match.Groups[2].Value.ToUpper()=="SetCoverMode".ToUpper()
                            &&match.Groups[4].Value.ToUpper()=="OpenCoverMode".ToUpper()
                            &&match.Groups[5].Value.ToUpper()=="1".ToUpper())
                        {
                            this.Log("Open A "+match.Groups[6].Value);

                        }
                        else if (match.Groups[2].Value.ToUpper()=="SetCoverMode".ToUpper()
                            &&match.Groups[4].Value.ToUpper()=="OpenCoverMode".ToUpper()
                            &&match.Groups[5].Value.ToUpper()=="2".ToUpper())
                        {
                            this.Log("Open B "+match.Groups[6].Value);
                        }
                        else if (match.Groups[2].Value.ToUpper()=="SetCoverMode".ToUpper()
                           &&match.Groups[4].Value.ToUpper()=="OpenCoverMode".ToUpper()
                           &&match.Groups[5].Value.ToUpper()=="0".ToUpper())
                        {
                            this.Log("ClosDoor "+match.Groups[6].Value);
                        }
                        //lstOutput.Items.Add("Name: " + match.Groups[1].Value);
                        //lstOutput.Items.Add("Atom: " + match.Groups[2].Value);
                        //lstOutput.Items.Add("Len: " + match.Groups[3].Value);
                        //lstOutput.Items.Add("Param Key: " + match.Groups[4].Value);
                        //lstOutput.Items.Add("Param Value: " + match.Groups[5].Value);
                        //lstOutput.Items.Add("Result: " + match.Groups[6].Value);
                    }*/

                    //this.TraceLog(Args.strLog);
                }
                else if (DispatchCmd.CmdName.ToUpper() == "MessageBox".ToUpper()) //报警提示,上层实现报警  （通讯故障，通讯超时，业务报警）
                {
                    XMLMessageBoxArgs Args = new XMLMessageBoxArgs(DispatchCmd.CmdArgs);
                    int dwhWnd = Args.dwhWnd;
                    IntPtr handle = new IntPtr(dwhWnd);
                    SendMessage(handle, WM_SYSCOMMAND, (IntPtr)SC_CLOSE, IntPtr.Zero);
                    iRet = 3;
                    this.Log("通讯超时"+AInCmd);
                    //if (!isinitialization)
                    //{
                    //    IntPtr handle = new IntPtr(dwhWnd);
                    //    SendMessage(handle, WM_SYSCOMMAND, (IntPtr)SC_CLOSE, IntPtr.Zero);
                    //    iRet = 3;
                    //}
                    //else
                    //{
                    //    string strText = Args.strText;
                    //    string strCaption = Args.strCaption;
                    //    int uType = Args.uType;
                    //    DialogResult result = MessageBox.Show(strText, strCaption, MessageBoxButtons.AbortRetryIgnore);
                    //    iRet =(int)result;
                    //}
                    //throw new Exception("通讯超时");

                    //返回报警弹窗后的数据  若将nReturn=0，上层弹窗后SDK还是会弹窗
                }
                else if (DispatchCmd.CmdName.ToUpper() == "HandleErrorEvent".ToUpper()) //处理模块上传的错误（模块错误）
                {
                    nReturn = 0;
                }
            }
            else if (DispatchCmd.NodeName.ToUpper() == "PipArm".ToUpper())
            {
                nReturn = 0;
            }
            else
            {
                nReturn = 0;
            }

            Result.CallResult = bRet;
            Result.RetValue = iRet;
            AOutResult.Clear();
            AOutResult.Append(Result.toXmlText);
            ASizeOut = AOutResult.Length;
            return nReturn;  //返回1表示上层处理，SDK内部不会处理   //返回0表示上层处理后，SDK继续原有方式处理
        }

        #region 创建连接
        /// <summary>
        /// 连接到仪器
        /// </summary>
        public void Connect(string Comport)
        {
            try
            {    
                //参数写入配置文件

                //if (!INIRead("CANDriver", "ComPort0", INIPath).Equals(Comport))
                //{
                //    INIWrite("CANDriver", "ComPort0", Comport, INIPath);
                //}
                //if (!INIRead("CANDriver", "ComPort0", INIPath).Equals(Comport))
                //{
                //    this.Log("配置Com参数修改失败!建议手动修改"+INIPath+"文件");
                   
                //}
                //协议初始化
                InitProtocolLayer();
                //创建设备
                CreateDevice();
                //Thread.Sleep(5000);
                XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
                DispatchCmd.NodeName = "PlateCtri";
                DispatchCmd.CmdName = "Init";
                DispatchCmd.CmdArgs = "<PlateCentrifugeInitArgs><nLength>0</nLength><byInitMode>0</byInitMode></PlateCentrifugeInitArgs>";

                string sCmd = DispatchCmd.toXmlText;
                string sOutResult = "";
                int iSizeOut = 0;
                if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
                {
                    if (WaitCommplate(InitMotorTiem)==1)
                    {
                        this.Log("Instrument initialization complete");
                    }
                    else
                    {
                        this.Log("Instrument initialization timeout");
                        throw new Exception("Instrument initialization timeout");
                    }
                    //this.Log("Instrument initialization complete");
                    //XMLResult Result = new XMLResult(sOutResult);
                    isinitialization=true;

                }

            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to Connect");
                throw new Exception("Failed to Connect");

            }
        }
        /// <summary>
        /// 协议初始化
        /// </summary>
        private void InitProtocolLayer()
        {
            ApiDef.CallBackFuns += fnCallBackSendData;
            ApiDef.InitAiAo();

        }
        /// <summary>
        /// 创建模块
        /// </summary>
        private void CreateDevice()
        {
          
            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
            DispatchCmd.NodeName = "AiAo";
            DispatchCmd.CmdName = "CreateDevice";
            string sCmd = DispatchCmd.toXmlText;
            string sOutResult = "";
            int iSizeOut = 0;
            if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
            {
                if (WaitCommplate(60)==1)
                {

                    this.Log("Module device creation complete");

                }
                else
                {
                    this.Log("Module device creation timeout");
                }
                   
            }
          

        }
        /// <summary>
        /// 仪器初始化
        /// </summary>
        public void initialization()
        {
            //if (!IsInited) return false;
            //if (!IsCreateDevice) return false;
            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
            DispatchCmd.NodeName = "PlateCtri";
            DispatchCmd.CmdName = "Init";
            DispatchCmd.CmdArgs = "<PlateCentrifugeInitArgs><nLength>0</nLength><byInitMode>0</byInitMode></PlateCentrifugeInitArgs>";

            string sCmd = DispatchCmd.toXmlText;
            string sOutResult = "";
            int iSizeOut = 0;
            if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
            {
                if (WaitCommplate(InitMotorTiem)==1)
                {
                    this.Log("Instrument initialization complete");
                }
                else
                {
                    this.Log("Instrument initialization timeout");
                }
                //this.Log("Instrument initialization complete");
                //XMLResult Result = new XMLResult(sOutResult);
                isinitialization=true;

            }
           
           
        }

        #endregion

        #region 断开连接

        /// <summary>
        /// 断开仪器
        /// </summary>
        public void Disconnect()
        {
            try
            {
                ////读取端口
                //if (!INIRead("CANDriver", "ComPort0", INIPath).Equals(ConnectCom))
                //{
                //    throw new Exception("The port is not correct, please re-select");
                //}
                //删除模块
                DeleteDevice();
                //ApiDef.UnInitAiAo();
               
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to Disconnect");
            }
            finally {
                isinitialization = false;
            }
          

        }
        private void DeleteDevice()
        {
          
            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();

            DispatchCmd.NodeName = "AiAo";
            DispatchCmd.CmdName = "DeleteDevice";

            string sCmd = DispatchCmd.toXmlText;
            string sOutResult = "";
            int iSizeOut = 0;
            if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
            {
                this.Log("The instrument has been disconnected.");
                
            }
          
        }
        #endregion

        #region 仪器
        #region 开始离心
        /// <summary>
        /// 执行离心
        /// </summary>
        /// <param name="byCentriMode">离心模式</param>
        /// <param name="wCentriSec">离心时间</param>
        /// <param name="wCentriSpeed">离心速度</param>
        /// <param name="byCentriRamp">离心加速度</param>
        /// <param name="timeout">超时时间</param>
        public bool Start(int wCentriSec,int wCentriSpeed,int byCentriRamp,int timeout)
        {
         
            bool isRun = false;
            try
            {
                if (!isinitialization)
                {
                    throw new Exception("Instrument not initialized");
                }
                //关门 避免没关门
                ClsoeDoor();

                XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
                DispatchCmd.NodeName = "PlateCtri";
                DispatchCmd.CmdName = "Start";
                DispatchCmd.CmdArgs = "<PlateCentrifugeSetStateArgs>" +
                                             "<nLength>0</nLength>" +
                                             "<byCentriMode>"+0+"</byCentriMode>" +
                                             "<wCentriSec>"+wCentriSec+"</wCentriSec>" +
                                             "<wCentriSpeed>"+wCentriSpeed+"</wCentriSpeed>" +
                                             "<byCentriRamp>"+byCentriRamp+"</byCentriRamp>" +
                                       "</PlateCentrifugeSetStateArgs>";
                string sCmd = DispatchCmd.toXmlText;
                string sOutResult = "";
                int iSizeOut = 0;
                if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
                {
                    XMLResult Result = new XMLResult(sOutResult);
                    isRun=true;
                    this.Log("Centrifuge starts working");
                    //获取状态
                    timer = new System.Timers.Timer();
                    timer.Elapsed += new System.Timers.ElapsedEventHandler(WaitEndOfAction);
                    timer.Interval = 5000;  //设置的间隔
                    timer.Start();
                    if (WaitCommplate(timeout*60)==1)
                    {
                       
                        this.Log("Centrifuge work completed");
                    }
                    else
                    {
                        this.Log("Centrifuge work outtime");
                    }
                    timer.Stop();

                }
               
               
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+ "Reader: Failed Start");
            }
            return isRun;
        }
        /// <summary>
        /// 获取离心机的运行状态信息
        /// </summary>
        /// <returns></returns>
        private (int,int,int) CurrInfo()
        {
           
            //ApiDef.CallBackFuns += fnCallBackSendData;
            int PlatePos = 0 ;
            int leftTime = 0;
            int Spd = 0;
          
            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
            DispatchCmd.NodeName = "PlateCtri";
            DispatchCmd.CmdName = "CurrInfo";
            DispatchCmd.CmdArgs = "<PlateCentrifugeCentriInfoArgs>" +
                                         "<nLength>0</nLength>" +
                                         "<byPlatePos>0</byPlatePos>" +
                                         "<wCentriLeftTime>0</wCentriLeftTime>" +
                                         "<wCurrCentriSpd>0</wCurrCentriSpd>" +
                                   "</PlateCentrifugeCentriInfoArgs>";
            string sCmd = DispatchCmd.toXmlText;
            string sOutResult = "";
            int iSizeOut = 0;
            if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
            {
                //XMLResult Result = new XMLResult(sOutResult);
                XmlDocument xmlDoc = new System.Xml.XmlDocument();
                xmlDoc.LoadXml(sOutResult);
                XmlElement element = xmlDoc.SelectSingleNode("Result").SelectSingleNode("lpRetInfo").SelectSingleNode("PlateCentrifugeCentriInfoArgs") as XmlElement;
                //string isrun = element.GetAttribute("byPlatePos");
                PlatePos=int.Parse(element.GetAttribute("byPlatePos"));
                string wCentriLeftTime= element.GetAttribute("wCentriLeftTime");//剩余时间
                leftTime=int.Parse(wCentriLeftTime);
                string wCurrCentriSpd= element.GetAttribute("wCurrCentriSpd");//离心速度
                Spd=int.Parse(wCurrCentriSpd);
               
                
            }
            //this.Log(sOutResult);
            return (PlatePos, leftTime,Spd);
           
           
        }



        #endregion

        #region 停止离心
        public void Stop()
        {
          
            try
            {
               
                XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
                DispatchCmd.NodeName = "PlateCtri";
                DispatchCmd.CmdName = "Stop";
                DispatchCmd.CmdArgs = "";
                string sCmd = DispatchCmd.toXmlText;
                string sOutResult = "";
                int iSizeOut = 0;
                if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
                {
                    if (WaitCommplate(StopTime)==1)
                    { 
                        this.Log("Centrifuge manual stop completion");
                    }
                   
                }

            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed Stop");
            }
        }
        #endregion

        #region 门控制
        private int WaitCommplate(int second)
        {
            
            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
            DispatchCmd.NodeName = "PlateCtri";
            DispatchCmd.CmdName = "WaitEndOfAction";
            DispatchCmd.CmdArgs = "<WaitForArgs>" +
                                         "<nTimeOut>"+second*1000+"</nTimeOut>" +
                                   "</WaitForArgs>";
            string sCmd = DispatchCmd.toXmlText;
            string sOutResult = "";
            int iSizeOut = 0;
            return  ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut);
            
        }
        public void OpenA()
        {
            try
            {
                if (ControlCover(1))
                {
                    this.Log("The action to open position A is being performed");
                    if (WaitCommplate(OpenAwaitTiem)==1)
                    {
                        this.Log("Execution of the action to open position A is complete");
                    }
                    else
                    {
                        this.Log("Execution of the action to open position A is timout");
                    }
                    
                    
                }
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed OpenA");
            }
        }
        public void OpenB()
        {
            try
            {
                if (ControlCover(2))
                {
                    this.Log("The action to open position B is being performed");
                    if (WaitCommplate(OpenBwaitTiem)==1)
                    {
                        this.Log("Execution of the action to open position B is complete");
                    }
                    else
                    {
                        this.Log("Execution of the action to open position B is timeout");
                    }
                    
                  
                }
              
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed OpenB");
            }
        }
        public void ClsoeDoor()
        {
            try
            {
                if (ControlCover(0))
                {

                    if (WaitCommplate(ClosDoorwaitTiem) == 1)
                    {
                        this.Log("Door closing action is being performed.");
                    }
                    else
                    {
                        this.Log("Closing of the door is timeout.");
                    }
                    
                } 
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed ClsoDoor");
            }

        }
        /// <summary>
        /// 门控制
        /// </summary>
        /// <param name="byOpenCoverMode">0 is close ;1 open is A ;2 is OpenB</param>
        private bool ControlCover(int byOpenCoverMode)
        {
            bool isRun = false;
            try
            {
                this.Log(isinitialization.ToString());
                if (!isinitialization)
                {
                    throw new Exception("Instrument not initialized");
                }
                XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
                DispatchCmd.NodeName = "PlateCtri";
                DispatchCmd.CmdName = "ControlCover";
                DispatchCmd.CmdArgs = "<PlateCentrifugeSetCoverModeArgs>" +
                                             "<nLength>0</nLength>" +
                                             "<byOpenCoverMode>"+byOpenCoverMode+"</byOpenCoverMode>" +
                                       "</PlateCentrifugeSetCoverModeArgs>";
                string sCmd = DispatchCmd.toXmlText;
                string sOutResult = "";
                int iSizeOut = 0;
                if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
                {
                    //XMLResult Result = new XMLResult(sOutResult);
                    isRun=true;
                }
                //this.Log(sOutResult);
               
            }
            catch (Exception ex)
            {
                this.Log(ex.ToString());
                isRun=false;
            }
            return isRun;
        }
        #endregion

        #region 获取离心速度
        public int CurrSpeed()
        {
            //CurrInfo();
            int CurrSpeed = 0;
            try
            {
                XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
                DispatchCmd.NodeName = "PlateCtri";
                DispatchCmd.CmdName = "CurrSpeed";
                DispatchCmd.CmdArgs = "";
                string sCmd = DispatchCmd.toXmlText;
                string sOutResult = "";
                int iSizeOut = 0;
              
                if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
                {
                    XMLResult Result = new XMLResult(sOutResult);
                    if (Result!=null)
                    {
                        CurrSpeed=Result.RetValue;
                    }
                }
               // this.Log(sOutResult);
               
                
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed CurrSpeed");
            }

            return CurrSpeed;
        }

        #endregion

        #region 获取离心剩余时间
        public int CurrTime()
        {
            //CurrInfo();
            int CurrTime = 0;
            try
            {
               
                XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
                DispatchCmd.NodeName = "PlateCtri";
                DispatchCmd.CmdName = "CurrTime";
                DispatchCmd.CmdArgs = "";
                string sCmd = DispatchCmd.toXmlText;
                string sOutResult = "";
                int iSizeOut = 0;
                if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
                {
                    XMLResult Result = new XMLResult(sOutResult);
                    if (Result!=null)
                    {
                        CurrTime=Result.RetValue;
                    }
                }
               // this.Log(sOutResult);
               

            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed CurrTime");
            }

            return CurrTime;
        }

        #endregion

        #region 获取离心机温度
        public double CurrIncubate()
        {
            //CurrInfo();
            double CurrIncubate = 0;
            try
            {
              
                XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
                DispatchCmd.NodeName = "PlateCtri";
                DispatchCmd.CmdName = "CurrIncubate";
                DispatchCmd.CmdArgs = "";
                string sCmd = DispatchCmd.toXmlText;
                string sOutResult = "";
                int iSizeOut = 0;
                if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
                {
                    XMLResult Result = new XMLResult(sOutResult);
                    if (Result!=null)
                    {
                        CurrIncubate=Result.RetValue/10;
                    }
                    //this.Log(sOutResult);
                }
                //this.Log(sOutResult);
                

            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed CurrTime");
            }

            return CurrIncubate;
        }

        #endregion
        
        private void WaitEndOfAction(object sender, EventArgs e)
        {
            int CurrSpeed1 = CurrSpeed();
            this.Log($"Current operating speed of the centrifuge:{CurrSpeed1}");
            int CurrTime1 = CurrTime();
            this.Log($"Remaining time of centrifuge operation:{CurrTime1}");
            double CurrIncubate1= CurrIncubate();
            this.Log($"Current temperature of the centrifuge:{CurrIncubate1}");
        }

        /// <summary>
        /// 清除错误
        /// </summary>
        public void ClearEroor()
        {
            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
            DispatchCmd.NodeName = "PlateCtri";
            DispatchCmd.CmdName = "ClearError";
            DispatchCmd.CmdArgs = "";
            string sCmd = DispatchCmd.toXmlText;
            string sOutResult = "";
            int iSizeOut = 0;
            if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
            {
                XMLResult Result = new XMLResult(sOutResult);
                //if (Result!=null)
                //{
                //    CurrSpeed=Result.RetValue;
                //}
                this.Log("Error clearing execution complete");
            }
            //this.Log(sOutResult);
        }

       
        public  void GoClearEroor()
        {
            EventClearEroorNotify?.Invoke();
        }
        /// <summary>
        /// 重置状态
        /// </summary>
        public void ResetState()
        {
         
            if (!isinitialization)
            {
                throw new Exception("Instrument not initialized");
            }
            XMLDispatchCmd DispatchCmd = new XMLDispatchCmd();
            DispatchCmd.NodeName = "PlateCtri";
            DispatchCmd.CmdName = "ResetState";
            DispatchCmd.CmdArgs = "<ResetModuleStateArgs>" +
                                       "<nLength>0</nLength>" +
                                       "<bResetActive>0</bResetActive>" +
                                       "<bResetReply>0</bResetReply>" +
                                 "</ResetModuleStateArgs>";
            string sCmd = DispatchCmd.toXmlText;
            string sOutResult = "";
            int iSizeOut = 0;
            if (ApiDef.SendData(sCmd, sCmd.Length, ref sOutResult, ref iSizeOut) == 1)
            {
                if (WaitCommplate(ResetStateTime)==1)
                {
                    this.Log("Instrument status reset complete");
                }
                else
                {
                    this.Log("Instrument status reset timeout");
                }
            }
           
        }
        #endregion



        // 声明INI文件的写操作函数 WritePrivateProfileString()
        [System.Runtime.InteropServices.DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

        // 声明INI文件的读操作函数 GetPrivateProfileString()
        [System.Runtime.InteropServices.DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, System.Text.StringBuilder retVal, int size, string filePath);

        /// 写入INI的方法
        public void INIWrite(string section, string key, string value, string path)
        {
            // section=配置节点名称，key=键名，value=返回键值，path=路径
            WritePrivateProfileString(section, key, value, path);
        }
       
      
        //读取INI的方法
        public string INIRead(string section, string key, string path)
        {
            // 每次从ini中读取多少字节
            System.Text.StringBuilder temp = new System.Text.StringBuilder(255);

            // section=配置节点名称，key=键名，temp=上面，path=路径
            GetPrivateProfileString(section, key, "", temp, 255, path);
            return temp.ToString();

        }

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);



    }
}
