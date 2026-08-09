using Infragistics.Win;
using Infragistics.Win.UltraWinGrid;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Linq;

using Tecan.At.Common.DocumentManagement;
using Tecan.At.Common.DocumentManagement.Reader;
using Tecan.At.Common.FileManagement;
using Tecan.At.Common.Settings;
using Tecan.At.Instrument.Common;
using Tecan.At.Instrument.Common.Reader;
using Tecan.At.Measurement;
using Tecan.At.XFluor.Connect;
using Tecan.At.XFluor.Core;
using Tecan.At.XFluor.ExcelOutput;
using Microsoft.Office.Interop.Excel;

namespace TecanServerApp
{
    public class CommaD
    {
        public ServerSocketAsync ServerSocket;
        public  log4net.ILog _Log;//日志
        //public  Socket socketWatch;//客户端的对象
        //最小化的常数
        public const int WM_SYSCOMMAND = 0x112;
        public const int SC_MINIMIZE = 0xF020;
        public const int SC_MAXIMIZE = 0xF030;
        public string m_sSerialNumber;//仪器的序列号
        public bool isTimeOut=false;//是否超时
        public int NumberOfMeasurements = 0;//测量次数
        //测量的委托
        public  delegate void Intervaldg();
        #region Icontorl控制
        //测量服务器
        public MeasurementServer m_oServer = new MeasurementServer();
        //配置文件
        public string m_sConfigFile = System.Environment.CurrentDirectory+"\\TecanServerApp_Config.xml";
        public AppSettings m_oSettings = null;//仪器配置
        public Guid m_oGuid;//测量服务需要的ID
        #endregion
        #region 测量
        public ResultOutput m_oOutput;//测量输出结果
        //XML文件地址
        public string m_sXmlFile;
        public string m_sOutputFolder;

        public XmlReaderData m_oXmlReaderData;//xml阅读器数据
        public string strResult = "Watting";//测量结果状态
        #endregion
        #region 板材
        public PlateListItem m_oPlate;
        public string m_sFromWell;
        public string m_sToWell;
        public bool m_isUse96Well = false;//是否启用96孔板
        public string m_sAvailablePlateRange;//板材的范围
        #endregion

        #region Magellan;
        //public Magellan2.IOleMagellan _iMagellan;
        //public dynamic _iReaderServer;
        //public dynamic _iInstrument;
        //public Magellan2.IOleWorkspace _iWorkspace;
        #endregion


        public void Log(string message)
        {
            _Log.Info(message);
        }

        public CommaD(ServerSocketAsync server)
        {   
            //读取日志配置文件
            ConfigureLog4net(null);
            this.ServerSocket=server;
        }
        public void MeasurementExceptionListener(object sender, Exception e)
        {
            _Log.Info(e.ToString()+ "Reader: Error during Measurement");
        }

        #region 创建连接
        /// <summary>
        /// 读取日志配置文件
        /// </summary>
        /// <param name="sSerialNr">连接仪器序列号</param>
        public  void ConfigureLog4net(string sSerialNr)
        {
            // Shutdown log4net first
            log4net.LogManager.Shutdown();

            string sNr = sSerialNr;
            if (!string.IsNullOrEmpty(sSerialNr))
            {
                sNr = ConvertSerialToPath(sSerialNr);
            }
            SpecialFolderConverter.SerialNumber = sNr;
            //LogManager.GetLogger();
            // Determine Path of this assembly
            string sPath = Assembly.GetExecutingAssembly().Location;
            sPath = Path.GetFullPath(sPath);
            sPath = Path.GetDirectoryName(sPath);
            sPath = Path.Combine(sPath, @"log4net_config.xml");
            log4net.Config.XmlConfigurator.ConfigureAndWatch(new System.IO.FileInfo(sPath));
        }

        private  string ConvertSerialToPath(string sSerialNr)
        {
            string sSerialNumber = sSerialNr;
            sSerialNumber = ConvertToPath(sSerialNr, '_');

            return sSerialNumber;
        }

        public  string ConvertToPath(string sPath, char sReplacement)
        {
            char[] oArrInvalidChars = Path.GetInvalidPathChars();
            string sNewPath = sPath;

            foreach (char s in oArrInvalidChars)
            {
                sNewPath = sNewPath.Replace(s, sReplacement);
            }
            return sNewPath;
        }
        /// <summary>
        /// 连接到仪器
        /// </summary>
        public void CreateConnect()
        {
            
            ObjectFactory.AddEntryPoint(new DocumentEntryPoint());

            // Set FP output scheme
            XFluorSettings.ResultPresentationSettings.PolarShowPolarization = true;
            XFluorSettings.ResultPresentationSettings.PolarShowAnisotropy = true;
            XFluorSettings.ResultPresentationSettings.PolarShowTotalIntensity = true;
            XFluorSettings.ResultPresentationSettings.PolarShowParallelIntensity = true;
            XFluorSettings.ResultPresentationSettings.PolarShowPerpendicularIntensity = true;
            XFluorSettings.ResultPresentationSettings.PolarShowParallelRawData = true;
            XFluorSettings.ResultPresentationSettings.PolarShowPerpendicularRawData = true;
            XFluorSettings.ResultPresentationSettings.GeneralDestination=ResultPresentationSettings.ResultDestination.NewWorksheet;

            m_oSettings = new AppSettings();
            m_oSettings.Load(m_sConfigFile);
            m_oServer = new MeasurementServer(m_oSettings, null);
            XFluorSettings.LoadSettings(m_oSettings, m_oSettings);
            //注意： 在请求配置文件中的值之前，测量服务器必须断开连接
            // "porttype=USB|SIM" in the connection string means: 搜索 USB 端口以查找设备，并在连接对话框中显示模拟器
            // "type=reader" means: 只显示读者
            // "option=default" means:像 i-Control 一样连接
            // "name=AMR" means: 只显示 "无限 200 "类型的读者（"GUL "代表无限 500，"*"代表全部）。
            //Connect(InstrumentConnectionMethod.Manually, "porttype=USB, type=reader, option=default, name=BIO");
            string strConnect = "PortType=USB|SIM,Type=READER|STACKER,Option=default,Name=AMR";
            Connect(Tecan.At.Instrument.Common.InstrumentConnectionMethod.Manually, strConnect);

           
        


        }

        #endregion

        #region 连接的方法

        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="connectionMethod"></param>
        /// <example>.UserDialog  Manually  .LastConnection</example>
        /// <param name="connectString">连接字符串</param>
        /// <example>porttype=USB|SIM, type=READER, option=default, name=AMR</example>
        public void Connect(InstrumentConnectionMethod connectionMethod, string connectString)
        {
           
            try
            {
                //this.m_oSettings.Load(m_sConfigFile);
                //this.m_oServer = new MeasurementServer(this.m_oSettings, null);
               this.m_oServer = new MeasurementServer();
               bool  m_isConnected = m_oServer.Connect(connectionMethod, connectString);
                if (m_isConnected)
                {
                  
                    //添加异常监听
                    Tecan.At.Common.ExceptionListener MeasurementException = new Tecan.At.Common.ExceptionListener(MeasurementExceptionListener);
                    m_oServer.AddExceptionListener(MeasurementException);
                    //添加外部动作监视
                    // m_oServer.AddExternalActionListener(MeasurementActionListener);
                    //获取仪器的序列号 
                    m_sSerialNumber =  m_oServer.ConnectedReader.Information.GetInstrumentSerial();
                    // Reconfigure the logging system to use an extra folder for this serial number! 日志文件夹以 m_sSerialNumber命名
                    //Helper.ConfigureLog4net( m_sSerialNumber);
                    //获取仪器的所有信息
                    TecanFile oInstrumentDefinitions = m_oServer.ConnectedReader.Information.GetInstrumentDefinitions();
                    TecanReaderDefinition oReaderDef = oInstrumentDefinitions.DocumentContent as TecanReaderDefinition;
                    if (oReaderDef!=null) ReaderDefinition = oReaderDef;
                    ConfigureLog4net(m_sSerialNumber);
                    Reader =  m_oServer.ConnectedReader;
                    SocketMessager messager = new SocketMessager("CreateConnect", true);
                    ServerSocket.Write(messager);
                    //socketWatch.Send(GetBytes("CreateConnectSucess！仪器的序列号为:"+m_sSerialNumber));
                    messager = new SocketMessager("仪器的序列号为:"+m_sSerialNumber, 1);
                    ServerSocket.Write(messager);
                    _Log.Info("已连接到设备"+m_sSerialNumber);
                }
                else
                    ServerSocket.Write(new SocketMessager("Instrument not found"));
            }
            catch (Exception objExeception)
            {
                _Log.Error("连接出错"+objExeception.ToString());
                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"ConnectFiled"));
            }
            
            
        }

        #endregion

        #region 断开连接

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Disconnect()
        {
            if (m_oServer!=null)
            {
                m_oServer.RemoveAllExceptionListeners();
                m_oServer.Disconnect();
                //m_oSettings.Save();
               

            }
            _Log.Info("断开设备");
        }

        #endregion

        #region 仪器
        #region PlateIn
       /// <summary>
       /// 板入
       /// </summary>
        public void PlateIn()
        {
            try
            {
                m_oServer.ConnectedReader.Movement.PlateIn();
                if (m_oServer.ConnectedReader.Movement.IsPlateIn())
                    ServerSocket.Write(new SocketMessager("Reader:Sucess to move Plate In "));
                else
                    ServerSocket.Write(new SocketMessager("Reader:Failed to move Plate In "));
                
            }
            catch (Exception objExeception)
            {
                ServerSocket.Write(new SocketMessager(objExeception.ToString()+ "Reader: Failed to move Plate In"));
               
            }
            
        }
        #endregion

        #region PlateOut
        /// <summary>
        /// 板出
        /// </summary>
        public void PlateOut()
        {
            try
            {
                m_oServer.ConnectedReader.Movement.PlateOut();
                if (m_oServer.ConnectedReader.Movement.IsPlateOut())
                      ServerSocket.Write(new SocketMessager("Reader:Sucess to move Plate Out",true));
                    //socketWatch.Send(GetBytes("Reader:Sucess to move Plate Out "));
                else
                    ServerSocket.Write(new SocketMessager("Reader:Failed to move Plate Out"));
            }
            catch (Exception objExeception)
            {
                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"Reader: Failed to move Plate Out"));
                
            }
        }
        #endregion

        #region ExFilterOut
        public void ExFilterOut()
        {
            try
            {
                m_oServer.ConnectedReader.Movement.ExSlideOut();
                if (m_oServer.ConnectedReader.Movement.IsExSlideOut()) _Log.Info(" ExFilterOut Sucess ");
                else _Log.Info("ExFilterOut Failed");
            }
            catch (Exception objExeception)
            {
                _Log.Info(objExeception.ToString()+"Reader: Failed to move ExSlide Out");
            }
        }

        #endregion ExFilterOut

        #region EmSlideOut
        public void EmSlideOut()
        {

            try
            {
                m_oServer.ConnectedReader.Movement.EmSlideOut();
                if (m_oServer.ConnectedReader.Movement.IsExSlideOut()) _Log.Info(" EmSlideOut Sucess ");
                else _Log.Info("EmSlideOut Failed");
            }
            catch (Exception objExeception)
            {
                _Log.Info(objExeception.ToString()+"Reader: Failed to move EmSlide Out");
            }
        }
        #endregion

        #region CuvetteOut
        public void CuvetteOut()
        {

            try
            {
                m_oServer.ConnectedReader.Movement.CuvetteOut();
                if (m_oServer.ConnectedReader.Movement.IsCuvetteOut()) Log(" CuvetteOut Sucess ");
                else Log("CuvetteOut Failed");
            }
            catch (Exception objExeception)
            {
                Log(objExeception.ToString()+"Reader: Failed to move Cuvette Out");
            }
        }
        #endregion

        #region CuvetteIn
        public void CuvetteIn()
        {

            try
            {
                m_oServer.ConnectedReader.Movement.CuvetteIn();
                if (m_oServer.ConnectedReader.Movement.IsCuvetteIn()) Log(" IsCuvetteIn Sucess ");
                else Log("IsCuvetteIn Failed");
            }
            catch (Exception objExeception)
            {
                Log(objExeception.ToString()+"Reader: Failed to move Cuvette In");
            }
        }
        #endregion



        #endregion

        #region 测量
        /// <summary>
        /// 执行测量脚本 弃用
        /// </summary>
        /// <param name="FilePath">脚本的地址</param>
        /// <param name="isExcelOut">是否输出Excel文档</param>
        /// <returns></returns>
        public string StartMeasurementOne(string FilePath, bool isExcelOut)
        {
            TimeSpan start = new TimeSpan(DateTime.Now.Ticks);  //获取当前时间的刻度数
            try
            {
                
               
                if (m_oServer==null) throw new Exception("Unconnected  m_oServer is Null");
                //读取设置好的脚本
                string m_sScript = File.ReadAllText(FilePath);
                TecanFile oTecanFile = FileHandling.LoadXml(m_sScript) as TecanFile;
                m_oGuid = Guid.NewGuid();
                // Set script to measurement server
                m_oServer.ActionsAsObjects = oTecanFile;

                // Setup the output mechanism
                SetupOutput(m_oServer, oTecanFile, isExcelOut, m_oGuid);
                ServerSocket.Write(new SocketMessager("Wait for the result output to complete ...."));
               
                // Now start the measurement
                m_oServer.ConnectedReader.Movement.PlateIn();
                
                m_oServer.NewRunState(m_oGuid);
                m_oServer.Run(m_oGuid);
            }
            catch (Exception objExeception)
            {
                strResult="Error";
                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"Reader: Failed to StartMeasurement"));
              
               
            }
            finally
            {
                //In real world applications, a thread would be appropriate to support UI update while output is not yet finished
                // (Controlling excel via COM-interop needs message pumping)
                // For this test-app we just wait 10 seconds
                while (!m_oOutput.MeasurementFinished)
                {
                    TimeSpan oTimeSpan = new TimeSpan(0, 0, 0, 0, 60000*3);
                    DateTime oDateTime = DateTime.Now;
                    DateTime oDT = DateTime.Now;
                    if (((oDT - oDateTime) > oTimeSpan) && 60000*3 > 0)
                    {
                        break;
                    }
                    System.Windows.Forms. Application.DoEvents();
                    Thread.Sleep(10);
                }
                if (m_oOutput.MeasurementFinished)
                {
                    strResult="Finished";
                    StopOutput();
                    TimeSpan end = new TimeSpan(DateTime.Now.Ticks);    //获取当前时间的刻度数
                    TimeSpan abs = end.Subtract(start).Duration();      //时间差的绝对值
                    ServerSocket.Write(new SocketMessager("StartMeasurement", "Finished"));
                    GetExeclWorkbooks();
                   
                    //Log(string.Format("程序执行时间：{0}秒", abs.Seconds));
                }
                else
                {
                    ServerSocket.Write(new SocketMessager("StartMeasurement", "unfinished"));
                    StopOutput();
                    StopMeasurement();
                }

                
            }

            return strResult;
        }

        /// <summary>
        /// 执行测量脚本
        /// </summary>
        /// <param name="FilePath">脚本文件地址</param>
        /// <param name="isExcelOut">是否输出Excel文档</param>
        /// <param name="ExcelWorkingMode">Excel的工作模式 New workbook or New worksheet</param>
        /// <param name="NumberOfMeasurements">执行测量脚本的次数</param>
        /// <param name="MeasurementInterval">测量的时间间隔</param>
        /// <param name="MeasurementTimeoutThreshold">测量超时时间</param>
        /// <returns>测量结果</returns>
        public string StartMeasurement(string FilePath, bool isExcelOut, string ExcelWorkingMode, int NumberOfMeasurements, int MeasurementInterval, int MeasurementTimeoutThreshold)
        {
            _Log.Info("开始测量");
            int ExcueNum = 0;
            try
            {
                    this.NumberOfMeasurements = NumberOfMeasurements;
                    Intervaldg dgCase = () =>
                    {
                        try
                        {
                            if (m_oServer==null) throw new Exception("Unconnected  m_oServer is Null");
                            if (ExcelWorkingMode.Equals("New Workbook"))
                            {
                                XFluorSettings.ResultPresentationSettings.GeneralDestination=ResultPresentationSettings.ResultDestination.NewWorkbook;
                            }
                            else
                            {
                                XFluorSettings.ResultPresentationSettings.GeneralDestination=ResultPresentationSettings.ResultDestination.NewWorksheet;
                            }
                            string m_sScript = File.ReadAllText(FilePath);
                            TecanFile oTecanFile = FileHandling.LoadXml(m_sScript) as TecanFile;
                            m_oServer.ActionsAsObjects = oTecanFile;
                            for (int i = 0; i < this.NumberOfMeasurements; i++)
                            {
                                m_oGuid = Guid.NewGuid();
                                SetupOutput(m_oServer, oTecanFile, isExcelOut, m_oGuid);
                                ServerSocket.Write(new SocketMessager("第"+(i+1)+"次 Wait for the result output to complete ...."));

                                // Now start the measurement
                                m_oServer.ConnectedReader.Movement.PlateIn();

                                m_oServer.NewRunState(m_oGuid);
                                m_oServer.Run(m_oGuid);
                                while (!m_oOutput.MeasurementFinished)
                                {
                                    Wait(10000);
                                    System.Windows.Forms.Application.DoEvents();
                                    Thread.Sleep(10);
                                }
                                if (m_oOutput.MeasurementFinished)
                                {
                                    ExcueNum++;

                                    StopOutput();
                                    GetExeclWorkbooks();
                                    ServerSocket.Write(new SocketMessager("第"+(i+1)+"次Finished"));


                                    //Log(string.Format("程序执行时间：{0}秒", abs.Seconds));
                                }
                                else
                                {
                                    ServerSocket.Write(new SocketMessager("第"+(i+1)+"unfinished"));
                                    StopOutput();
                                    StopMeasurement();


                                }
                                Wait(MeasurementInterval*1000);//S
                            }
                        }
                        catch (Exception  ex)
                        {
                            _Log.Error(ex.ToString());
                            ServerSocket.Write(new SocketMessager(ex.ToString()));
                        }
                          
                        
                    };
                    IAsyncResult ar = dgCase.BeginInvoke(null, null);
                    WaitHandle wh = ar.AsyncWaitHandle;
                    if (!wh.WaitOne(1000*60*MeasurementTimeoutThreshold))
                    {
                        isTimeOut=true;
                        this.NumberOfMeasurements=-1;
                        StopMeasurement();
                        StopOutput();
                    ServerSocket.Write(new SocketMessager("执行已过"+MeasurementTimeoutThreshold.ToString()+"分钟了!"));
                        

                    }

            }
            catch (Exception  ex)
            {
                _Log.Error(ex.ToString());
                ServerSocket.Write(new SocketMessager(ex.ToString()));
            }
            finally
            {
                if (ExcueNum==NumberOfMeasurements)
                {
                    strResult ="Finished";
                    ServerSocket.Write(new SocketMessager("StartMeasurement", "Finished"));
                    _Log.Info(NumberOfMeasurements.ToString()+"次测量完成");
                }
                else if (isTimeOut)
                {
                    strResult ="TimeOut";
                    ServerSocket.Write(new SocketMessager("StartMeasurement", "TimeOut"));
                    _Log.Info("剩余"+(NumberOfMeasurements-ExcueNum)+"次未完成,已超时");
                }
                else
                {
                    strResult ="unfinished";
                    ServerSocket.Write(new SocketMessager("StartMeasurement","unfinished"));
                    _Log.Info("程序错误导致测量未完成");
                }
            }
           
            return strResult;
           
        }
      
        /// <summary>
        /// 停止测量
        /// </summary>
        public void StopMeasurement()
        {

            try
            {
                //停止结果的输出
                StopOutput();
                m_oServer.Stop();//测量停止
                ServerSocket.Write(new SocketMessager("send stop message"));
                _Log.Info("停止测量");
                GC.Collect();


            }
            catch (Exception objExeception)
            {
                _Log.Error("停止测量出错"+objExeception.ToString());
                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"Reader: Failed to move StopMeasurement"));
              
              
            }
            
        }
        #endregion

        #region 温度

        public string[] GetTemperatureModul()
        {
            return new string[] { "Plate", "CUVETTE" };
        }

        #region 温度设置
        /// <summary>
        /// 温度设置
        /// </summary>
        /// <param name="Temperature">温度数值</param>
        public void SetTemperatureTarget(double Temperature)
        {
            try
            {

                int nTemp = (int)(Temperature * 10);
                m_oServer.ConnectedReader.Temperature.SetTemperatureTarget(TEMPERATURE.Plate, nTemp);//设置温度
                ServerSocket.Write(new SocketMessager("Set TemperatureTarget Sucess"));
                //int resTemp = m_oServer.ConnectedReader.Temperature.GetTemperatureTarget(TEMPERATURE.Plate);
                //Log("SetTemperatureTarget Sucess this Temperature is "+Math.Round((Convert.ToDouble(resTemp)/Convert.ToDouble(10)), 1));

            }
            catch (Exception objExeception)
            {

                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"Reader: Failed to SetTemperatureTarget----"+(int)(Temperature * 10)));
                _Log.Error("SetTemperatureTarget:"+objExeception.ToString());
            }
            
        }
        #endregion

        #region 开启温度
        public void TemperatureOn()
        {
            try
            {
                m_oServer.ConnectedReader.Temperature.TemperatureOn(TEMPERATURE.Plate);
                ServerSocket.Write(new SocketMessager("Set TemperatureOn Sucess"));
            }
            catch (global::System.Exception objExeception)
            {

                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"Reader: Failed to TemperatureOn"));
                _Log.Error("TemperatureOn:"+objExeception.ToString());
            }
            
        }
        #endregion

        #region 关闭温度
        public void TemperatureOff()
        {
            try
            {
                m_oServer.ConnectedReader.Temperature.TemperatureOff(TEMPERATURE.Plate);
                ServerSocket.Write(new SocketMessager("Set TemperatureOff Sucess"));
            }
            catch (global::System.Exception objExeception)
            {

                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"Reader: Failed to TemperatureOff"));
                _Log.Error("TemperatureOff:"+objExeception.ToString());
            }
            
        }
        #endregion

        #region 获取温度
        public void GetTemperatureTarget()
        {
            try
            {
                double decTemperature = (double)(Math.Round((decimal)(m_oServer.ConnectedReader.Temperature.GetTemperatureCurrent(TEMPERATURE.Plate)/10.0), 3));
                ServerSocket.Write(new SocketMessager("GetTemperatureTarget",decTemperature.ToString()));
            }
            catch (Exception objExeception)
            {

                ServerSocket.Write(new SocketMessager(objExeception.ToString()+"Reader: Failed to GetTemperatureTarget"));
                _Log.Error("GetTemperatureTarget:"+objExeception.ToString());
            }
            
        }

        #endregion


        #endregion

        #region 板材

        #region 设置From Well To Well
        public void SetPlateRange(bool isUse96Well, string sFromWell, string sToWell)
        {
            try
            {
                if (isUse96Well)
                    m_sAvailablePlateRange = "A1:B2|A5:B6|A9:B10|C3:D4|C7:D8|C11:D12|E1:F2|E5:F6|E9:F10|G3:H4|G7:H8|G11:H12";
                else
                    m_sAvailablePlateRange = sFromWell + ":" + sToWell;

            }
            catch (global::System.Exception)
            {

                throw;
            }
        }
        #endregion

        #region 获取PlateList
        public object[] GetPlateList()
        {
            try
            {
                FileHandling oH = new FileHandling();
                PlateListItem[] oPlateListItems = oH.PlateDecriptionList();

                return oPlateListItems;
            }
            catch (Exception objException)
            {
                Log(objException.Message.ToString() + " GetPlateList  Failed ");
            }
            return null;
        }

        #endregion

        #region 获取FromWell
        public List<string> GetFromWell(object PlateListItem)
        {
            try
            {
                m_oPlate = (PlateListItem)PlateListItem;
                return FillWithWellIdentifiers(m_oPlate.FullPath);
            }
            catch (global::System.Exception)
            {
                throw;

            }
        }
        #endregion

        #endregion

        #region  Beam光束  Calibration校正 Emission排放  Polarization偏振 Mirror镜面 Injector注射器   Excitation振荡 

        #endregion

        #region Helper

        public void Wait(int nTimeoutMillis)
        {
            TimeSpan oTimeSpan = new TimeSpan(0, 0, 0, 0, nTimeoutMillis);
            DateTime oDateTime = DateTime.Now;
            while (true)
            {
                DateTime oDT = DateTime.Now;
                if (((oDT - oDateTime) > oTimeSpan) && nTimeoutMillis > 0)
                {
                    break;
                }
                System.Windows.Forms.Application.DoEvents();
                Thread.Sleep(10);
            }
        }


        #region Members

        // Simulated instrument?
        public const string SIM_INDICATOR = "SIM:";
        // Reader definitions (ranges, limits, capability)
        public TecanReaderDefinition m_oReaderDefinition = null;
        public IReader m_oReader = null;


        #endregion Members

        #region Properties

        public TecanReaderDefinition ReaderDefinition
        {
            get { return m_oReaderDefinition; }
            set { m_oReaderDefinition = value; }
        }

        public Tecan.At.Instrument.Common.Reader.IReader Reader
        {
            get { return m_oReader; }
            set { m_oReader = value; }
        }



        #endregion Properties

        #region Simulation

        public bool IsSimulated(MeasurementServer oServer)
        {
            return oServer.ConnectedReader.Information.IsSimulated();
        }

        //public static bool IsSimulatedDevices(InstrumentOnPort oInstrument)
        //{
        //    Tecan.At.Instrument.Common.Reader.IReader? oReader = oInstrument.Instrument as Tecan.At.Instrument.Common.Reader.IReader;
        //    System.Diagnostics.Debug.Assert(oReader == null, "Invalid Instrument");
        //    System.Diagnostics.Debug.Assert(oReader.Information == null, "Invalid Instrument");
        //    return oReader.Information.IsSimulated();
        //}

        #endregion Simulation

        #region Has Capability

        /// <summary>
        /// Returns true when the instrument supports luminescence measurements
        /// </summary>
        public bool HasLuminescenceFixed()
        {
            return m_oReader.ReaderCapabilities.HasLuminescenceFixed();
        }

        /// <summary>
        /// Returns true when the instrument supports absorbance measurements
        /// </summary>
        public bool HasAbsorbanceFixed()
        {
            return m_oReader.ReaderCapabilities.HasAbsorbanceFixed();
        }

        /// <summary>
        /// Returns true if the instrument supports cuvette measurements
        /// </summary>
        /// <returns></returns>
        public bool HasCuvette()
        {
            return m_oReader.ReaderCapabilities.HasCuvette();
        }

        /// <summary>
        /// Returns true when the instrument supports absorbance measurements
        /// </summary>
        public bool HasAbsorbanceScan()
        {
            return m_oReader.ReaderCapabilities.HasAbsorbanceScan();
        }

        /// <summary>
        /// Returns true when the instrument supports fluorecence measurements
        /// </summary>
        public bool HasFluoresenceFixed()
        {
            return m_oReader.ReaderCapabilities.HasFluoresenceFixed();
        }

        /// <summary>
        /// Returns true when the instrument supports fluorecence measurements
        /// </summary>
        public bool HasFluoresenceScan()
        {
            return m_oReader.ReaderCapabilities.HasFluoresenceScan();
        }

        /// <summary>
        /// Returns true when the instrument supports fluorecence measurements
        /// </summary>
        public bool HasFluorescencePolarization()
        {
            return m_oReader.ReaderCapabilities.HasFluorescencePolarization();
        }

        /// <summary>
        /// Returns true when the instrument supports heating
        /// </summary>
        public bool HasHeating()
        {
            return m_oReader.ReaderCapabilities.HasHeating();
        }

        /// <summary>
        /// Returns true when the instrument supports shaking
        /// </summary>
        public bool HasShaking()
        {
            return m_oReader.ReaderCapabilities.HasShaking();
        }

        /// <summary>
        /// Returns true when the instrument supports a stacker
        /// </summary>
        public bool HasInjection()
        {
            return m_oReader.ReaderCapabilities.HasInjection();
        }

        public bool IsMonochromator()
        {
            return m_oReader.ReaderCapabilities.IsMonochromator();
        }

        public bool HasBarcode()
        {
            CommonDef def = GetCommonDefs();
            if (def != null&&def.Functions!=null)
            {

                return (def.GetFunctionList().IsAvailable(FUNCTION.Barcode));
            }
            return (false);
        }

        #endregion Has Capability

        #region TemperatureRange
        /// <summary>
        /// Get the common defintions from the instrument definitions... 
        /// </summary>
        public CommonDef GetCommonDefs()
        {
            if (m_oReaderDefinition != null)
            {
                return m_oReaderDefinition.CommonDef;
            }
            return null;
        }

        public void GetTemperatureRange(ref int nMin, ref int nMax)
        {
            TemperatureDef oTempDef = m_oReaderDefinition.TemperatureDef;
            if (oTempDef != null)
            {
                // Get the temperature range for the plate
                string sResult;
                if (oTempDef.TemperatureTargetDef.TryGetValue(TEMPERATURE.Plate, out sResult) == true)
                {
                    Tecan.At.Common.NumRange oRange = new Tecan.At.Common.NumRange(sResult);
                    nMin = oRange.Min;
                    nMax = oRange.Max;
                }
            }
        }
        #endregion 

        #region Creation Helpers

        public TecanFile CreateTecanFile()
        {
            TecanFile oFile = new TecanFile();
            oFile.FileFormat = "Tecan.At.Measurement";
            oFile.FileVersion = "1.0";

            oFile.TecanFileInfo = new Tecan.At.Common.DocumentManagement.FileInfo();
            oFile.TecanFileInfo.InfoCreatedFrom = "Your name";
            oFile.TecanFileInfo.InfoCreatedAt = DateTime.Now;
            oFile.TecanFileInfo.InfoCreatedWith = "Your App";
            oFile.TecanFileInfo.InfoDescription = "Optional description";
            oFile.TecanFileInfo.InfoType = "";
            oFile.TecanFileInfo.InfoVersion = "1.0";

            return oFile;
        }

        public TecanMeasurement CreateTecanMeasurement(int nID)
        {
            TecanMeasurement oMeasurement = new TecanMeasurement();
            oMeasurement.ID = nID;
            oMeasurement.MeasurementClass = "Measurement";

            return oMeasurement;
        }

        public MeasurementManualCycle CreateManualCycle(int nID)
        {
            MeasurementManualCycle oCycle = new MeasurementManualCycle();
            oCycle.CycleType = CycleType.Standard;
            oCycle.Number = 1;
            oCycle.ID = nID;

            return oCycle;
        }

        public CyclePlate CreatePlate(string sName, int nID)
        {
            CyclePlate oPlate = new CyclePlate();
            oPlate.PlateName = sName;
            oPlate.ID = nID;
            return oPlate;
        }

        public PlateRange CreateRange(string sRange, int nID)
        {
            PlateRange oRange = new PlateRange();
            oRange.Range = sRange;
            oRange.Auto = true;
            oRange.ID = nID;

            return oRange;
        }

        public Well CreateWell(int nID)
        {
            Well oWell = new Well();
            oWell.ID = nID;

            return oWell;
        }

        #endregion Creation Helpers

        #region Well selection Helpers

        public List<string> FillWithWellIdentifiers(string sFullPath)
        {
            List<string> WellIdentifiersList = new List<string>();
            TecanFile oFile;
            FileHandling oFileHandling = new FileHandling();
            oFile = FileHandling.Load(sFullPath);
            TecanPlateDefinition oPlateDef = oFile.DocumentContent as TecanPlateDefinition;
            if (oPlateDef != null)
            {
                int nRows = oPlateDef.RectangleBaseDimensions.NROfRows;
                int nCols = oPlateDef.RectangleBaseDimensions.NROfColumns;
                string sTopLeft = Tecan.At.Common.GridPositionName.NumericsToAlphaNumericString(1, 1, Tecan.At.Common.GridBasedTo.One);
                string sRightBottom = Tecan.At.Common.GridPositionName.NumericsToAlphaNumericString((int)nRows, (int)nCols, Tecan.At.Common.GridBasedTo.One);

                int nTopRow = 0;
                int nTopCol = 0;
                int nBottomRow = 0;
                int nBottomCol = 0;
                int n = Tecan.At.Common.GridPositionName.AlphaNumericStringToNumerics(sTopLeft, Tecan.At.Common.GridBasedTo.Zero, ref nTopRow, ref nTopCol);
                int n1 = Tecan.At.Common.GridPositionName.AlphaNumericStringToNumerics(sRightBottom, Tecan.At.Common.GridBasedTo.Zero, ref nBottomRow, ref nBottomCol);

                for (int j = nTopRow; j <= nBottomRow; j++)
                {
                    for (int i = nTopCol; i <= nBottomCol; i++)
                    {
                        WellIdentifiersList.Add(Tecan.At.Common.GridPositionName.NumericsToAlphaNumericString(j, i, Tecan.At.Common.GridBasedTo.Zero));
                    }
                }
            }
            return WellIdentifiersList;
        }

        #endregion Well selection Helpers

        #region Query Script Helpers

        public string GetPlate(IItemList iList)
        {
            CyclePlate oPlate = QueryNode(iList, typeof(CyclePlate)) as CyclePlate;
            if (oPlate != null)
            {
                return oPlate.PlateName;
            }
            return "";
        }

        public string GetRange(IItemList iList)
        {
            PlateRange oRange = QueryNode(iList, typeof(PlateRange)) as PlateRange;
            if (oRange != null)
            {
                return oRange.Range;
            }
            return "";
        }

        public string GetKinetic(IItemList iList)
        {
            MeasurementKinetic oKinetic = QueryNode(iList, typeof(MeasurementKinetic)) as MeasurementKinetic;
            if (oKinetic != null)
            {
                return oKinetic.NrOfLoops.ToString();
            }
            return "";
        }

        public string GetWavelength(IItemList iList)
        {
            MeasurementReading oReading = QueryNode(iList, typeof(MeasurementReading)) as MeasurementReading;
            if (oReading == null) return "";

            foreach (ReadingLabel oLabel in oReading.ReadingLabels)
            {
                string sFilter = "";
                ReadingFilter oExFilter = oLabel.ExFilter;
                if (oExFilter != null)
                {
                    sFilter = "Ex: ";
                    sFilter += "Wavelength = " + oExFilter.Wavelength.ToString() + ", ";
                    sFilter += "Bandwidth = " + oExFilter.Bandwidth.ToString();
                }
                ReadingFilter oEmFilter = oLabel.EmFilter;
                if (oEmFilter != null)
                {
                    sFilter += "; ";
                    sFilter += "Em: ";
                    sFilter += "Wavelength = " + oEmFilter.Wavelength.ToString() + ", ";
                    sFilter += "Bandwidth = " + oEmFilter.Bandwidth.ToString();
                }
                return sFilter;
            }
            return "";
        }

        public string GetMeasurementMode(IItemList iList)
        {
            RangeMeasurement oMeas = QueryNode(iList, typeof(RangeMeasurement)) as RangeMeasurement;
            if (oMeas != null)
            {
                string sType;
                if (oMeas.GetType() == typeof(MeasurementFluoInt))
                {
                    sType = "Fluorescence";
                }
                else if (oMeas.GetType() == typeof(MeasurementFluoPol))
                {
                    sType = "Fluorescence Polarization";
                }
                else if (oMeas.GetType() == typeof(MeasurementAbsorbance))
                {
                    sType = "Absorbance";
                }
                else if (oMeas.GetType() == typeof(MeasurementLuminescence))
                {
                    sType = "Luminescence";
                }
                else
                {
                    sType = "Unknown";
                }
                return sType;
            }
            return "";
        }

        public IItemList QueryNode(IItemList iList, Type oTypeToFind)
        {
            foreach (object o in iList.Actions)
            {
                IItemList iList2 = o as IItemList;
                if (iList2 != null)
                {
                    if (iList2.GetType() == oTypeToFind || iList2.GetType().BaseType == oTypeToFind)
                    {
                        return iList2;
                    }
                    return QueryNode(iList2, oTypeToFind);
                }
            }
            return null;
        }

        #endregion Query Script Helpers

        #region Output Helpers

        public void SetupOutput(MeasurementServer oServer, TecanFile oTecanFile, bool isExcleOut, Guid guid)
        {

            Dictionary<string, string> oAssemblies = new Dictionary<string, string>();

            // Get instrument versions (to provide the output mechanism with some additional information about the instrument, e.g. Version information about various modules)
            TecanFile oInstrumentDefinitions = oServer.ConnectedReader.Information.GetInstrumentDefinitions();
            TecanReaderDefinition oDefinitions = (TecanReaderDefinition)oInstrumentDefinitions.DocumentContent;

            // Create an output "worker"
            m_oOutput = new ResultOutput(oTecanFile, oAssemblies, oDefinitions, guid);

            string sDeviceName = oServer.ConnectedReader.Information.GetProductName();
            string sFileName = sDeviceName + "_" + DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss", DateTimeFormatInfo.InvariantInfo) + ".xml";
            m_sOutputFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            m_sOutputFolder = Path.Combine(m_sOutputFolder, @"YourCompany");
            if (!Directory.Exists(m_sOutputFolder))
            {
                // Creates the directory, e.g.
                // C:\Documents and Settings\<User>\My Documents\YourCompany
                Directory.CreateDirectory(m_sOutputFolder);
            }
            if (isExcleOut)
            {
                bool bIsMonochromator = false;
                IReaderCapabilities oCap = oServer.ConnectedReader as IReaderCapabilities;
                if (oCap != null)
                {
                    bIsMonochromator = oCap.IsMonochromator();
                }
                MultipleOutput oMultiOutput = new MultipleOutput();
                oMultiOutput.IsMonochromator = bIsMonochromator;
                // Add the Excel Output

                ExcelOutput oExcelOutput = new ExcelOutput();
                oExcelOutput.IsMonochromator = bIsMonochromator;
                oMultiOutput.OutputList.Add(oExcelOutput);
                // Add the Xml Output
                m_sXmlFile = Path.Combine(m_sOutputFolder, sFileName);
                XmlOutput oXmlOutput = new XmlOutput(m_sXmlFile);
                m_oXmlReaderData = oXmlOutput.ReaderData;
                oXmlOutput.IsMonochromator = bIsMonochromator;
                oMultiOutput.OutputList.Add(oXmlOutput);
                m_oOutput.MeasurementDataOutput = oMultiOutput;
            }
            else
            {
                m_sXmlFile = Path.Combine(m_sOutputFolder, sFileName);
                XmlOutput oXmlOutput = new XmlOutput(m_sXmlFile);
                m_oXmlReaderData = oXmlOutput.ReaderData;
                m_oOutput.MeasurementDataOutput = oXmlOutput;
            }


            m_oOutput.DeviceName = sDeviceName;

            // Simulation mode?
            //m_oOutput.Simulation =oServer.ConnectedReader.Information.IsSimulated();
          
            // Exception listener (must not be null!)
            m_oOutput.AddExceptionListener(new Tecan.At.Common.ExceptionListener(OutputExceptionListener));

            bool bOutputOK = m_oOutput.Init();
            //最小化窗口
            MinWindow("Excel");
            Thread.Sleep(3000);
            // Feed the progress mechanism with data during measurement
            m_oOutput.UpdateDataDelegate = new QueueProcessor.UpdateData(MeasurementProgress);

            // Start listening
            //m_oOutput.StartListening();
            oServer.UseInprocMessagingService = true;
            m_oOutput.StartListening(oServer.MessagingService);



            // Get all versions of software components


           


        }
        public void StopOutput()
        {
            if (m_oOutput != null)
            {
                m_oOutput.StopListening(false);
                m_oOutput.RemoveAllExceptionListeners();
            }

        }
        public void OutputExceptionListener(object sender, Exception e)
        {
            MeasurementExceptionListener(sender, e);
        }

        private void GetExeclWorkbooks()
        {
            // 声明一个对象
            Microsoft.Office.Interop.Excel._Application objExcel;

            try
            {
                // 获取到当前处于活跃状态的Excel对象（即已经打开的）
                objExcel = (Microsoft.Office.Interop.Excel.Application)System.Runtime.InteropServices.Marshal.GetActiveObject("Excel.Application");
                // 根据选择到的文件名去匹配工作对象
                foreach (Microsoft.Office.Interop.Excel.Workbook wb in objExcel.Workbooks)
                {
                    if (wb.Sheets.Count==1)
                    {
                        wb.Close();
                        Wait(3000);
                        continue;
                    }
                    string FileName = "C:\\Users\\it192\\Documents\\YourCompany\\"+DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss", DateTimeFormatInfo.InvariantInfo)+ ".xlsx";
                    if (!File.Exists(FileName))
                    {
                        wb.SaveAs(FileName);
                        ServerSocket.Write(new SocketMessager("文件保存地址:"+FileName));
                    }
                }
                
            }
            catch (System.Runtime.InteropServices.COMException e)
            {
                ServerSocket.Write(new SocketMessager(e.ToString()));
            }
           
        }
        #endregion Output Helpers

        #endregion

        public void MeasurementProgress(Tecan.At.Common.Results.ProgressArguments oArgs)
        {

            UpdateData(oArgs);
        }

        public void UpdateData(Tecan.At.Common.Results.ProgressArguments oArgs)
        {
            
            switch (oArgs.ChangeReason)
            {
                case Tecan.At.Common.Results.ProgressArguments.ChangeType.Action:
                    switch (oArgs.ActionTag)
                    {
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.CYCLE_WAIT:
                            ServerSocket.Write(new SocketMessager("Wait between Cycles ..."));
                            break;
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.CYCLE_START:
                            {
                                ServerSocket.Write(new SocketMessager(string.Format("Start Cycle {0}", oArgs.CurrentCycle)));
                                break;
                            }
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.LABEL_START:
                            {
                                ServerSocket.Write(new SocketMessager("Start new Label ..."));
                                break;
                            }
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.MEASUREMENT_FINISHED:
                            {
                                ServerSocket.Write(new SocketMessager("Measurement finished"));
                                //strResult="Finished";
                                break;
                            }
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.WAIT:
                            {
                                ServerSocket.Write(new SocketMessager("Waiting ..."));
                                break;
                            }
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.TEMPERATURE_WAIT:
                            {
                                ServerSocket.Write(new SocketMessager("Wait until temperature reached ..."));
                                break;
                            }
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.SHAKING:
                            {
                                ServerSocket.Write(new SocketMessager("Shaking ..."));
                                break;
                            }
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.LABEL_PREPARE:
                            {
                                ServerSocket.Write(new SocketMessager("Initialising measurement ..."));
                                break;
                            }
                        case Tecan.At.Common.Results.ActivityNotification.ActionTag.DISPENSE:
                            {
                                ServerSocket.Write(new SocketMessager("Dispensing ..."));
                                break;
                            }
                        default:
                            ServerSocket.Write(new SocketMessager("Measuring ..."));
                            break;
                    }
                    break;
                case Tecan.At.Common.Results.ProgressArguments.ChangeType.Data:
                    {
                        ServerSocket.Write(new SocketMessager("Measuring ..."));

                        UpdateCycleText(oArgs);
                        UpdateWell(oArgs);
                        break;
                    }
                default:
                    break;
            }
           
            UpdateCycleText(oArgs);

        }

        public void UpdateCycleText(Tecan.At.Common.Results.ProgressArguments oArgs)
        {
            if (oArgs.NrOfCycles > 1)
            {
                ServerSocket.Write(new SocketMessager(string.Format("Cycle {0} of {1}", oArgs.CurrentCycle, oArgs.NrOfCycles)));
            }
            else
            {
                Log("");
            }
            
        }

        public void UpdateWell(Tecan.At.Common.Results.ProgressArguments oArgs)
        {
            // Update the value of the received data
            string strWell = WellToString(oArgs.Column, oArgs.Row);
            string strValue = "";

            int nTime = (int)(oArgs.Time / 1000.0F);	// In seconds
            double fValue = oArgs.Value;

            if (oArgs.Value < 3.0f)
            {
                strValue = fValue.ToString("0.###");
            }
            else
            {
                strValue = fValue.ToString("0");
            }

            // Format the string and put it in the static text
            ServerSocket.Write(new SocketMessager(string.Format("Last value from well {0}: {1}", strWell, strValue)));
          

        }

        public string WellToString(int nCol, int nRow)
        {
            string strRow = PosToString(nRow);
            string strCol = PosToNumber(nCol);

            return (strRow + strCol);
        }

        public string PosToString(int nValue)
        {
            string strResult = "";

            while (nValue > 0)
            {
                strResult += Convert.ToChar((nValue % 26) + 64);
                nValue = nValue / 26;
            }
            return (strResult);
        }

        public string PosToNumber(int nValue)
        {
            return (nValue.ToString());
        }

        public void MinWindow(string ProcessName)
        {

            try
            {
                //最小化Excle窗口
                Process[] processs = Process.GetProcessesByName(ProcessName);//"Excel"
                if (processs != null)
                {
                    foreach (Process p in processs)
                    {
                        IntPtr handle = FindWindow(null, p.MainWindowTitle);
                        //IntPtr handle = FindWindow("YodaoMainWndClass",null);
                        PostMessage(handle, WM_SYSCOMMAND, SC_MINIMIZE, 0);
                        Thread.Sleep(100);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }



      

     

        public void MinimizeConsoleWindow()
        {
            IntPtr hWndConsole = GetConsoleWindow();
            ShowWindow(hWndConsole, 6);
        }
        [DllImport("Kernel32.dll", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        private static extern IntPtr GetConsoleWindow();

        [DllImport("User32.dll", CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowWindow([In] IntPtr hWnd, [In] Int32 nCmdShow);



        [DllImport("user32.dll", EntryPoint = "PostMessage")]
        public static extern int PostMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);
        [DllImport("User32.dll ", EntryPoint = "FindWindow")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);//关键方法
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SendMessage(IntPtr HWnd, uint Msg, int WParam, int LParam);
       
    }
}
