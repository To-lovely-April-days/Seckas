using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Tecan.At.Common;
using Tecan.At.Common.DocumentManagement;
using Tecan.At.Common.DocumentManagement.Reader;
using Tecan.At.Common.FileManagement;
using Tecan.At.Common.Results;
using Tecan.At.Common.Settings;
using Tecan.At.Common.Xml;
using Tecan.At.Instrument.Common;
using Tecan.At.Instrument.Common.Reader;
using Tecan.At.Measurement;
using Tecan.At.XFluor.Connect;
using Tecan.At.XFluor.Core;
using Tecan.At.XFluor.ExcelOutput;
using static Tecan.At.XFluor.ReaderEditor.XFluorReaderEditor;

namespace Tecan.Infinite200.Driver
{
    public class TecanInfinite200Driver
    {
        #region Icontorl控制
        private MeasurementServer m_oServer;
        private bool StopHasBeenRequested;
        private string  m_sSerialNumber;
        private string  m_sConfigFile;
        private Action<string> TraceLog;
        private AppSettings  m_oSettings = null;
        #endregion
        #region 测量
        private string  m_PlateRange;//板材范围
        private string  m_ShakingAmplitude;//振幅
        private string  m_ShakingTime;//震动时间
        private string  m_Wavelength;//波长
        private string  m_ReadingMode;//读取模式
        private string  m_Script;
        private ResultOutput  m_oOutput;
        private bool m_isExcelOutput = true;
        private string  m_sXmlFile;
        private string  m_sOutputFolder;
        private XmlReaderData  m_oXmlReaderData;
        private string strResult = "Watting";
        #endregion
        #region 板材
        private PlateListItem  m_oPlate;
        private string  m_sFromWell;
        private string  m_sToWell;
        private bool m_isUse96Well = false;//是否启用96孔板
        private string  m_sAvailablePlateRange;//板材的范围
        #endregion

        #region Magellan;
        private Magellan2.IOleMagellan  _iMagellan;
        private dynamic _iReaderServer;
        private dynamic _iInstrument;
        Magellan2.IOleWorkspace _iWorkspace;
        #endregion
        public void Log(string message)
        {
            if (this.TraceLog != null)
            {
                this.TraceLog(message);
            }
        }
        public TecanInfinite200Driver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
            //加载参数
        }
        public void MeasurementExceptionListener(object sender, Exception e)
        {
            this.Log(e.ToString()+ "Reader: Error during Measurement");
        }

        public void Stop()
        {
            this.StopHasBeenRequested = true;
        }

        public void Pause(bool isPaused)
        {

        }

        public void SystemReset() { }

        #region 创建连接

        public void CreteConnect()
        {
            this.m_oSettings = new AppSettings();

            this.m_oServer = new MeasurementServer(m_oSettings, null);
            ObjectFactory.AddEntryPoint(new DocumentEntryPoint());

            // Set FP output scheme
            XFluorSettings.ResultPresentationSettings.PolarShowPolarization = true;
            XFluorSettings.ResultPresentationSettings.PolarShowAnisotropy = true;
            XFluorSettings.ResultPresentationSettings.PolarShowTotalIntensity = true;
            XFluorSettings.ResultPresentationSettings.PolarShowParallelIntensity = true;
            XFluorSettings.ResultPresentationSettings.PolarShowPerpendicularIntensity = true;
            XFluorSettings.ResultPresentationSettings.PolarShowParallelRawData = true;
            XFluorSettings.ResultPresentationSettings.PolarShowPerpendicularRawData = true;
            XFluorSettings.NQResultPresentation=true;
            //注意： 在请求配置文件中的值之前，测量服务器必须断开连接
            // "porttype=USB|SIM" in the connection string means: 搜索 USB 端口以查找设备，并在连接对话框中显示模拟器
            // "type=reader" means: 只显示读者
            // "option=default" means:像 i-Control 一样连接
            // "name=AMR" means: 只显示 "无限 200 "类型的读者（"GUL "代表无限 500，"*"代表全部）。
            //Connect(InstrumentConnectionMethod.Manually, "porttype=USB, type=reader, option=default, name=BIO");
            this.Connect(InstrumentConnectionMethod.Manually, "porttype=USB|SIM, type=reader, option=default, name=*");
            // Initialize DocumentManagement.Reader
            

            // Folder where results should be written to
            //this.m_sOutputFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            //this.m_sOutputFolder = Path.Combine(m_sOutputFolder, @"YourCompany");
            //if (!Directory.Exists(this.m_sOutputFolder))
            //{
            //    // Creates the directory, e.g.
            //    // C:\Documents and Settings\<User>\My Documents\YourCompany
            //    Directory.CreateDirectory(this.m_sOutputFolder);
            //}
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
        private void Connect(InstrumentConnectionMethod connectionMethod, string connectString)
        {
            try
            {
                //this.m_oServer=new MeasurementServer();
                bool m_isConnected = this.m_oServer.Connect(connectionMethod, connectString);
                if (m_isConnected)
                {
                    //添加异常监听
                    ExceptionListener MeasurementException = new ExceptionListener(MeasurementExceptionListener);
                    this.m_oServer.AddExceptionListener(MeasurementException);
                    //添加外部动作监视
                    //this.m_oServer.AddExternalActionListener(MeasurementActionListener);
                    //获取仪器的序列号 
                    this.m_sSerialNumber = this.m_oServer.ConnectedReader.Information.GetInstrumentSerial();
                    // Reconfigure the logging system to use an extra folder for this serial number! 日志文件夹以this.m_sSerialNumber命名
                    //Helper.ConfigureLog4net(this.m_sSerialNumber);
                    //获取仪器的所有信息
                    TecanFile oInstrumentDefinitions = this.m_oServer.ConnectedReader.Information.GetInstrumentDefinitions();
                    TecanReaderDefinition  oReaderDef = oInstrumentDefinitions.DocumentContent as TecanReaderDefinition;
                    if (oReaderDef!=null) ReaderDefinition = oReaderDef;

                    Reader = this.m_oServer.ConnectedReader;
                    this.StopHasBeenRequested = false;
                    this.Log("Connect Sucess ");
                }
                else
                    this.Log("Instrument not found");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"ConnectFiled");
            }
        }

        #endregion

        #region 断开连接

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Disconnect()
        {
            if (this.m_oServer!=null)
            {
                this.m_oServer.RemoveAllExceptionListeners();
                this.m_oServer.Disconnect();
                //m_oSettings.Save();
                this.StopHasBeenRequested = true;
            }

        }

        #endregion

        #region 仪器
        #region PlateIn
        public void PlateIn()
        {
            try
            {
                this.m_oServer.ConnectedReader.Movement.PlateIn();
                if (m_oServer.ConnectedReader.Movement.IsPlateIn()) this.Log("  Plate In Sucess ");
                else this.Log("Plate In Failed");
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+ "Reader: Failed to move Plate In");
            }
        }
        #endregion

        #region PlateOut
        public void PlateOut()
        {
            try
            {
                this.m_oServer.ConnectedReader.Movement.PlateOut();
                if (m_oServer.ConnectedReader.Movement.IsPlateOut()) this.Log(" Plate Out Sucess ");
                else this.Log("Plate Out Failed");
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to move Plate Out");
            }
        }
        #endregion

        #region ExFilterOut
        public void ExFilterOut()
        {
            try
            {
                this.m_oServer.ConnectedReader.Movement.ExSlideOut();
                if (m_oServer.ConnectedReader.Movement.IsExSlideOut()) this.Log(" ExFilterOut Sucess ");
                else this.Log("ExFilterOut Failed");
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to move ExSlide Out");
            }
        }

        #endregion ExFilterOut

        #region EmSlideOut
        public void EmSlideOut()
        {

            try
            {
                this.m_oServer.ConnectedReader.Movement.EmSlideOut();
                if (m_oServer.ConnectedReader.Movement.IsExSlideOut()) this.Log(" EmSlideOut Sucess ");
                else this.Log("EmSlideOut Failed");
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to move EmSlide Out");
            }
        }
        #endregion

        #region CuvetteOut
        public void CuvetteOut()
        {

            try
            {
                this.m_oServer.ConnectedReader.Movement.CuvetteOut();
                if (m_oServer.ConnectedReader.Movement.IsCuvetteOut()) this.Log(" CuvetteOut Sucess ");
                else this.Log("CuvetteOut Failed");
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to move Cuvette Out");
            }
        }
        #endregion

        #region CuvetteIn
        public void CuvetteIn()
        {

            try
            {
                this.m_oServer.ConnectedReader.Movement.CuvetteIn();
                if (m_oServer.ConnectedReader.Movement.IsCuvetteIn()) this.Log(" IsCuvetteIn Sucess ");
                else this.Log("IsCuvetteIn Failed");
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to move Cuvette In");
            }
        }
        #endregion



        #endregion

        #region 测量

        public string StartMeasurement(string FilePath, bool isExcleOut)
        {
            TimeSpan start = new TimeSpan(DateTime.Now.Ticks);  //获取当前时间的刻度数
            try
            {
                

                if (this.m_oServer==null) throw new Exception("Unconnected this.m_oServer is Null");
                //读取设置好的脚本
                string m_sScript = File.ReadAllText(FilePath);
                TecanFile oTecanFile = FileHandling.LoadXml(m_sScript) as TecanFile;
                Guid m_oGuid = Guid.NewGuid();
                // Set script to measurement server
                this.m_oServer.ActionsAsObjects = oTecanFile;

                // Setup the output mechanism
                SetupOutput(this.m_oServer, oTecanFile, isExcleOut,m_oGuid);
                this.Log("Wait for the result output to complete ....");
                // Now start the measurement
                this.m_oServer.ConnectedReader.Movement.PlateIn();
                //this.m_oServer.NewRunState(m_oGuid);
                this.m_oServer.Run(m_oGuid);
            }
            catch (Exception objExeception)
            {
                strResult="Error";
                this.Log(objExeception.ToString()+"Reader: Failed to StartMeasurement");
            }
            finally
            {
                // In real world applications, a thread would be appropriate to support UI update while output is not yet finished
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
                    Application.DoEvents();
                    Thread.Sleep(10);
                }
                if (m_oOutput.MeasurementFinished)
                {
                    strResult="Finished";
                    this.StopOutput();
                    TimeSpan end = new TimeSpan(DateTime.Now.Ticks);    //获取当前时间的刻度数
                    TimeSpan abs = end.Subtract(start).Duration();      //时间差的绝对值
                    this.Log(string.Format("程序执行时间：{0}秒", abs.Seconds));
                }
                
               
                //StopOutput();
            }

            return strResult;
        }


        public  object GenerateObjectFromNode1(XmlNode node)
        {
            object obj = null;
            obj = ObjectFactory.GenerateObjectFromNode(node);
            if (obj == null)
            {
                obj = GenerateObjectFromNode1(node, "Tecan.At.Common.DocumentManagement.");
            }

            if (obj == null)
            {
                throw new NotImplementedException($"GenerateObjectFromNode(): {node.Name} neither in default nor in user defined type class instances found.");
            }

            return obj;
        }
      
        public  object GenerateObjectFromNode1(XmlNode node, string instance)
        {
            object obj = null;
            try
            {
                string typeName = $"{instance}{node.Name}";
                this.Log(typeName);
                ObjectHandle objectHandle = Activator.CreateInstance(null, typeName);
                obj = objectHandle.Unwrap();
                if (obj != null)
                {
                    ((IXmlSupport)obj).SetXmlNode(node);
                    return obj;
                }

                return obj;
            }
            catch (TypeLoadException ex)
            {
                this.Log(ex.ToString());
                return obj;
            }
            catch (Exception ex2)
            {
                this.Log(ex2.ToString());
                return obj;
            }
        }
        public void StopMeasurement()
        {

            try
            {
                StopOutput();
                this.m_oServer.Stop();
                this.Log("send stop message ");
                GC.Collect();

               
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+"Reader: Failed to move StopMeasurement");
            }
        }
        #endregion

        #region 温度

        public string[] GetTemperatureModul()
        {
            return new string[] { "Plate", "CUVETTE" };
        }

        #region 温度设置
        public void SetTemperatureTarget(double Temperature)
        {
            try
            {

                int nTemp = (int)(Temperature * 10);
                this.m_oServer.ConnectedReader.Temperature.SetTemperatureTarget(TEMPERATURE.Plate, nTemp);//设置温度

                int resTemp = this.m_oServer.ConnectedReader.Temperature.GetTemperatureTarget(TEMPERATURE.Plate);
                this.Log("SetTemperatureTarget Sucess this Temperature is "+Math.Round((Convert.ToDouble(resTemp)/Convert.ToDouble(10)), 1));

            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed to SetTemperatureTarget----"+(int)(Temperature * 10));
            }

        }
        #endregion

        #region 开启温度
        public void TemperatureOn()
        {
            try
            {
                this.m_oServer.ConnectedReader.Temperature.TemperatureOn(TEMPERATURE.Plate);
            }
            catch (global::System.Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed to TemperatureOn");
            }
        }
        #endregion

        #region 关闭温度
        public void TemperatureOff()
        {
            try
            {
                this.m_oServer.ConnectedReader.Temperature.TemperatureOff(TEMPERATURE.Plate);
            }
            catch (global::System.Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed to TemperatureOff");
            }
        }
        #endregion

        #region 获取温度
        public decimal  GetTemperatureTarget()
        {
            try
            {
                decimal decTemperature = this.m_oServer.ConnectedReader.Temperature.GetTemperatureTarget(TEMPERATURE.Plate)/10;
                return decTemperature;
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"Reader: Failed to GetTemperatureTarget");
            }
            return 0;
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
                this.Log(objException.Message.ToString() + " GetPlateList  Failed ");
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

        private void Wait(int nTimeoutMillis)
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
                Application.DoEvents();
                Thread.Sleep(10);
            }
        }


        #region Members

        // Simulated instrument 
        private const string SIM_INDICATOR = "SIM:";
        // Reader definitions (ranges, limits, capability)
        private TecanReaderDefinition  m_oReaderDefinition = null;
        private IReader  m_oReader = null;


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

        public  bool IsSimulated(MeasurementServer oServer)
        {
            return oServer.ConnectedReader.Information.IsSimulated();
        }

        //private static bool IsSimulatedDevices(InstrumentOnPort oInstrument)
        //{
        //    Tecan.At.Instrument.Common.Reader.IReader  oReader = oInstrument.Instrument as Tecan.At.Instrument.Common.Reader.IReader;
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
            CommonDef  def = GetCommonDefs();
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
        public CommonDef  GetCommonDefs()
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
                    NumRange oRange = new NumRange(sResult);
                    nMin = oRange.Min;
                    nMax = oRange.Max;
                }
            }
        }
        #endregion 

        #region Creation Helpers

        public  TecanFile CreateTecanFile()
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

        public  TecanMeasurement CreateTecanMeasurement(int nID)
        {
            TecanMeasurement oMeasurement = new TecanMeasurement();
            oMeasurement.ID = nID;
            oMeasurement.MeasurementClass = "Measurement";

            return oMeasurement;
        }

        public  MeasurementManualCycle CreateManualCycle(int nID)
        {
            MeasurementManualCycle oCycle = new MeasurementManualCycle();
            oCycle.CycleType = CycleType.Standard;
            oCycle.Number = 1;
            oCycle.ID = nID;

            return oCycle;
        }

        public  CyclePlate CreatePlate(string sName, int nID)
        {
            CyclePlate oPlate = new CyclePlate();
            oPlate.PlateName = sName;
            oPlate.ID = nID;
            return oPlate;
        }

        public  PlateRange CreateRange(string sRange, int nID)
        {
            PlateRange oRange = new PlateRange();
            oRange.Range = sRange;
            oRange.Auto = true;
            oRange.ID = nID;

            return oRange;
        }

        public  Well CreateWell(int nID)
        {
            Well oWell = new Well();
            oWell.ID = nID;

            return oWell;
        }

        #endregion Creation Helpers

        #region Well selection Helpers

        private List<string> FillWithWellIdentifiers(string sFullPath)
        {
            List<string> WellIdentifiersList = new List<string>();
            TecanFile oFile;
            FileHandling oFileHandling = new FileHandling();
            oFile = FileHandling.Load(sFullPath);
            TecanPlateDefinition  oPlateDef = oFile.DocumentContent as TecanPlateDefinition;
            if (oPlateDef != null)
            {
                int nRows = oPlateDef.RectangleBaseDimensions.NROfRows;
                int nCols = oPlateDef.RectangleBaseDimensions.NROfColumns;
                string sTopLeft = GridPositionName.NumericsToAlphaNumericString(1, 1, GridBasedTo.One);
                string sRightBottom = GridPositionName.NumericsToAlphaNumericString((int)nRows, (int)nCols, GridBasedTo.One);

                int nTopRow = 0;
                int nTopCol = 0;
                int nBottomRow = 0;
                int nBottomCol = 0;
                int n = GridPositionName.AlphaNumericStringToNumerics(sTopLeft, GridBasedTo.Zero, ref nTopRow, ref nTopCol);
                int n1 = GridPositionName.AlphaNumericStringToNumerics(sRightBottom, GridBasedTo.Zero, ref nBottomRow, ref nBottomCol);

                for (int j = nTopRow; j <= nBottomRow; j++)
                {
                    for (int i = nTopCol; i <= nBottomCol; i++)
                    {
                        WellIdentifiersList.Add(GridPositionName.NumericsToAlphaNumericString(j, i, GridBasedTo.Zero));
                    }
                }
            }
            return WellIdentifiersList;
        }

        #endregion Well selection Helpers

        #region Query Script Helpers

        public string GetPlate(IItemList iList)
        {
            CyclePlate  oPlate = QueryNode(iList, typeof(CyclePlate)) as CyclePlate;
            if (oPlate != null)
            {
                return oPlate.PlateName;
            }
            return "";
        }

        public string GetRange(IItemList iList)
        {
            PlateRange  oRange = QueryNode(iList, typeof(PlateRange)) as PlateRange;
            if (oRange != null)
            {
                return oRange.Range;
            }
            return "";
        }

        public string GetKinetic(IItemList iList)
        {
            MeasurementKinetic  oKinetic = QueryNode(iList, typeof(MeasurementKinetic)) as MeasurementKinetic;
            if (oKinetic != null)
            {
                return oKinetic.NrOfLoops.ToString();
            }
            return "";
        }

        public string GetWavelength(IItemList iList)
        {
            MeasurementReading  oReading = QueryNode(iList, typeof(MeasurementReading)) as MeasurementReading;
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
            RangeMeasurement  oMeas = QueryNode(iList, typeof(RangeMeasurement)) as RangeMeasurement;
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

        private IItemList  QueryNode(IItemList iList, Type oTypeToFind)
        {
            foreach (object o in iList.Actions)
            {
                IItemList  iList2 = o as IItemList;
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

        private void SetupOutput(MeasurementServer oServer, TecanFile  oTecanFile, bool isExcleOut,Guid guid)
        {
            
                Dictionary<string, string> oAssemblies = new Dictionary<string, string>();

                // Get instrument versions (to provide the output mechanism with some additional information about the instrument, e.g. Version information about various modules)
                TecanFile oInstrumentDefinitions = oServer.ConnectedReader.Information.GetInstrumentDefinitions();
                TecanReaderDefinition oDefinitions = (TecanReaderDefinition)oInstrumentDefinitions.DocumentContent;

                // Create an output "worker"
                this.m_oOutput = new ResultOutput(oTecanFile, oAssemblies, oDefinitions, guid);

                string sDeviceName = oServer.ConnectedReader.Information.GetProductName();
                string sFileName = sDeviceName + "_" + DateTime.Now.ToString("yyyy-MM-dd HH_mm_ss", DateTimeFormatInfo.InvariantInfo) + ".xml";
                this.m_sOutputFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                this.m_sOutputFolder = Path.Combine(this.m_sOutputFolder, @"YourCompany");
                if (!Directory.Exists( this.m_sOutputFolder))
                {
                    // Creates the directory, e.g.
                    // C:\Documents and Settings\<User>\My Documents\YourCompany
                    Directory.CreateDirectory( this.m_sOutputFolder);
                }
                 Log("File Output Path:"+   this.m_sOutputFolder);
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
                      this.m_sXmlFile = Path.Combine(this.m_sOutputFolder, sFileName);
                      XmlOutput oXmlOutput = new XmlOutput(this.m_sXmlFile);
                      this.m_oXmlReaderData = oXmlOutput.ReaderData;
                      oXmlOutput.IsMonochromator = bIsMonochromator;
                      oMultiOutput.OutputList.Add(oXmlOutput);
                      this.m_oOutput.MeasurementDataOutput = oMultiOutput;
                }
                else
                {
                     this.m_sXmlFile = Path.Combine(this.m_sOutputFolder, sFileName);
                     XmlOutput oXmlOutput = new XmlOutput(this.m_sXmlFile);
                    this.m_oXmlReaderData = oXmlOutput.ReaderData;
                    this.m_oOutput.MeasurementDataOutput = oXmlOutput;
                }


                this.m_oOutput.DeviceName = sDeviceName;

                   // Simulation mode 
                this.m_oOutput.Simulation =oServer.ConnectedReader.Information.IsSimulated();

            // Exception listener (must not be null!)
                this.m_oOutput.AddExceptionListener(new  Tecan.At.Common.ExceptionListener(this.OutputExceptionListener));

                bool bOutputOK = this.m_oOutput.Init();
               


                // Feed the progress mechanism with data during measurement
                 this.m_oOutput.UpdateDataDelegate = new QueueProcessor.UpdateData(this.MeasurementProgress);
           
                // Start listening
                //m_oOutput.StartListening();
                oServer.UseInprocMessagingService = true;
                 this.m_oOutput.StartListening(oServer.MessagingService);



            // Get all versions of software components


          


        }
        private void StopOutput()
        {
            if (this.m_oOutput != null)
            {
                this.m_oOutput.StopListening(false);
                this.m_oOutput.RemoveAllExceptionListeners();
            }

        }
        private void OutputExceptionListener(object sender, Exception e)
        {
            MeasurementExceptionListener(sender, e);
        }
        #endregion Output Helpers

        #endregion

        private void MeasurementProgress(ProgressArguments oArgs)
        {
           
          this.UpdateData(oArgs);
        }

        public void UpdateData(ProgressArguments oArgs)
        {
            switch (oArgs.ChangeReason)
            {
                case ProgressArguments.ChangeType.Action:
                    switch (oArgs.ActionTag)
                    {
                        case ActivityNotification.ActionTag.CYCLE_WAIT:
                            this.Log("Wait between Cycles ...");
                            break;
                        case ActivityNotification.ActionTag.CYCLE_START:
                            {
                                this.Log(string.Format("Start Cycle {0}", oArgs.CurrentCycle));
                                break;
                            }
                        case ActivityNotification.ActionTag.LABEL_START:
                            {
                                this.Log("Start new Label ...");
                                break;
                            }
                        case ActivityNotification.ActionTag.MEASUREMENT_FINISHED:
                            {
                                this.Log("Measurement finished");
                                strResult="Finished";
                                break;
                            }
                        case ActivityNotification.ActionTag.WAIT:
                            {
                                this.Log("Waiting ...");
                                break;
                            }
                        case ActivityNotification.ActionTag.TEMPERATURE_WAIT:
                            {
                                this.Log("Wait until temperature reached ...");
                                break;
                            }
                        case ActivityNotification.ActionTag.SHAKING:
                            {
                                this.Log("Shaking ...");
                                break;
                            }
                        case ActivityNotification.ActionTag.LABEL_PREPARE:
                            {
                                this.Log("Initialising measurement ...");
                                break;
                            }
                        case ActivityNotification.ActionTag.DISPENSE:
                            {
                                this.Log("Dispensing ...");
                                break;
                            }
                        default:
                            this.Log("Measuring ...");
                            break;
                    }
                    break;
                case ProgressArguments.ChangeType.Data:
                    {
                        this.Log("Measuring ...");

                        UpdateCycleText(oArgs);
                        UpdateWell(oArgs);
                        break;
                    }
                default:
                    break;
            }

            UpdateCycleText(oArgs);
            
        }

        private void UpdateCycleText(ProgressArguments oArgs)
        {
            if (oArgs.NrOfCycles > 1)
            {
                this.Log(string.Format("Cycle {0} of {1}", oArgs.CurrentCycle, oArgs.NrOfCycles));
            }
            else
            {
                this.Log("");
            }
        }

        private void UpdateWell(ProgressArguments oArgs)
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
            this.Log(string.Format("Last value from well {0}: {1}", strWell, strValue));


        }

        private string WellToString(int nCol, int nRow)
        {
            string strRow = PosToString(nRow);
            string strCol = PosToNumber(nCol);

            return (strRow + strCol);
        }

        private string PosToString(int nValue)
        {
            string strResult = "";

            while (nValue > 0)
            {
                strResult += Convert.ToChar((nValue % 26) + 64);
                nValue = nValue / 26;
            }
            return (strResult);
        }

        private string PosToNumber(int nValue)
        {
            return (nValue.ToString());
        }



        #region Magellan Client

        public  string[] MagellaGetDevicNames()
        {
            return new string[] { "Sunrise", "Infinite Series", "Infinite Series:BIO:BIO_SIM_10000" };
        }
        public void MagellanConnect(string LoginName, string PassWord, string DevicName, int CommType)
        {
            try
            {
                this._iMagellan = new Magellan2.Application();
                if (_iMagellan == null) throw new Exception("Create Magellan failure");
                bool loginOk = this._iMagellan.Login(LoginName, PassWord, 0);
                if (loginOk) this.Log("Magellan Login successful");
                this._iReaderServer = _iMagellan.CreateRdrOleObject();
                if (this._iReaderServer==null) throw new Exception("Create Reader failure");
                this.Log(this._iReaderServer.ServerVersion);
                this._iReaderServer.InstrumentName=DevicName;
                this._iReaderServer.CommType=CommType;
                this._iInstrument=_iReaderServer.CreateInstrumentObject();
                this._iMagellan.InstrumentObject = _iInstrument;
                this.Log("iInstrument: " + this._iInstrument + "\n");
                this.Log("iInstrument: InstrumentName = " + this._iInstrument.InstrumentName + "\n");
                this._iWorkspace = (Magellan2.IOleWorkspace)this._iMagellan.CreateWorkspaceObject();
                this.Log("iWorkspace: " + this._iWorkspace + "\n");
                this.Log("iWorkspace: DocumentVersion = " + this._iWorkspace.DocumentVersion + "\n");
                //textBox_Filename.Text = "C:\\Temp\\MyWorkspace";
                this.Log("Magellan Connect Sucess");
            }
            catch (Exception objExeception)
            {
                this.Log(objExeception.ToString()+" Magellan Connect failure ");
            }

        }

        public void MagellanDisConnect()
        {
            this._iMagellan=null;
            GC.Collect();
        }

        public string MagellanGetLastError()
        {
            try
            {
                return this._iInstrument.GetLastError();
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" Failed to move MagellanGetLastError");
            }
            return "Error";
        }

        public void MagellanRestLastError()
        {
            try
            {
                this._iInstrument.ResetLastError();
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" Failed to move MagellanRestLastError");
            }
        }

        public void MallanPlateOut()
        {
            try
            {
                this._iInstrument.PlateInOut = "Out";
                this.Log("Plate is: " + (this._iInstrument.PlateInOut as string));

            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" Failed to move MallanPlateOut");
            }
        }

        public void MallanPlateIn()
        {
            try
            {
                this._iInstrument.PlateInOut = "In";
                this.Log("Plate is: " + (this._iInstrument.PlateInOut as string));

            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" Failed to move MallanPlateIn");
            }
        }

        public void MallanSetEmpty()
        {
            try
            {
                this._iWorkspace.Empty=true;
                this.Log("_iWorkspace.Empty:"+this._iWorkspace.Empty.ToString());

            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" iWorkspace: Failed to move  MallanSetEmpty");
            }
        }

        public string[] MallanGetMethodNames()
        {
            try
            {
                string sMethods =this. _iMagellan.AvailableMethodFiles(_iInstrument.InstrumentName);
                return sMethods.Split('\t');
              
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" iWorkspace: Failed to move  MallanGetMethodNames");
            }

            return null;
        }
        public void MallanInsertMethods(string MethodName)
        {
            try
            {
                bool bOk = this._iWorkspace.InsertMethod(MethodName);
                this.Log("iWorkspace: InsertMethod (" + MethodName + ") = " + bOk + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" iWorkspace: Failed to move  MallanInsertMethods");
            }
        }

        public void MallanSetFileName(string FileName)
        {
            try
            {
                this._iWorkspace.FileName=FileName;
                this.Log("iWorkspace: Filename = " + this._iWorkspace.FileName + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+" iWorkspace: Failed to move  MallanSetFileName");
            }
        }

        public void MallanStartRun()
        {
            try
            {
                this.Log("iWorkspace: Start Run\n");

                this._iWorkspace.ErrorProtocol = null;
                this.Log("iWorkspace: Method = " + this._iWorkspace.LoadedMethod + "\n");

                //int nRuntime = _iWorkspace.ExpectedRunTime;
                bool bOk = this._iWorkspace.StartRun();
                this.Log("iWorkspace: Start Run = " + bOk + "\n");
                while (this._iWorkspace.Status < 1)
                {
                    this.Log(".");
                    Thread.Sleep(1000);
                    Application.DoEvents();
                }
                this.Log("iWorkspace: Run finished with status: " + this._iWorkspace.Status + "\n");
                this.Log("iWorkspace: Run status = " + GetRunStatusAsText(this._iWorkspace.Status) + "\n");
                this.Log("iWorkspace: Run error protocol = " + this._iWorkspace.ErrorProtocol + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed to move   public void MallanStartRun()\r\n");
            }
        }

        private string GetRunStatusAsText(int nStatus)
        {
            string sStatus = "Run is active";
            switch (nStatus)
            {
                case 1:
                    sStatus = "Run finished successfully";
                    break;
                case 2:
                    sStatus = "Run finished not successfully";
                    break;
                case 3:
                    sStatus = "No raw data available";
                    break;
                case 4:
                    sStatus = "Validation failed";
                    break;
                case 5:
                    sStatus = "Not monotone standard curve";
                    break;
                case 6:
                    sStatus = "Validation failed and not monotone standard curve";
                    break;
                case 7:
                    sStatus = "Control moved";
                    break;
                case 8:
                    sStatus = "Control moved and validation failed";
                    break;
                case 9:
                    sStatus = "Control moved and standard curve not monotone";
                    break;
                case 10:
                    sStatus = "Control moved and validation failed and standard curve not monotone";
                    break;
                default:
                    sStatus = "Unknown";
                    break;
            }
            return sStatus;
        }

        public void MallanStopRun()
        {

            try
            {
                this._iInstrument.CreateMeasurementObject().StopMeasurement();
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallStopRun");
            }
        }

        public void MallanDataExport()
        {

            try
            {
                bool bOk = this._iWorkspace.AutomatedDataHandling();
                this.Log("iWorkspace: Automated Data Handling = " + bOk + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallanDataExport");
            }
        }

        public void MallanSaveWorkspace()
        {
            try
            {
                bool bOk = this._iWorkspace.DoSerialization(1);
                this.Log("iWorkspace: Save Workspace = " + bOk + "\n");
                this.Log("iWorkspace: Save Workspace error protocol = " + this._iWorkspace.ErrorProtocol + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallanSaveWorkspace");
            }
        }

        public void MallanSaveStandards(string FilePath,string FileRemark,string AuditTrailComment,double ExpGrp)
        {
            try
            {
                string sReturn = "iWorkspace: SaveStandards returned -> ";
                string sFileName = FilePath;
                string sFileRemark = FileRemark;
                string sAuditTrailComment = AuditTrailComment;
                short nExpGrp = (short)ExpGrp;
                int iResult = -10;
                iResult = this._iWorkspace.SaveStandardsToFile(nExpGrp, sFileName, sFileRemark, sAuditTrailComment);
                switch (iResult)
                {
                    case 1:
                        sReturn += "Ok";
                        break;
                    case -1:
                        sReturn += "Path string must not contain #";
                        break;
                    case -2:
                        sReturn += "Unsufficient Magellan user rights";
                        break;
                    case -3:
                        sReturn += "No curve points available";
                        break;
                    case -4:
                        sReturn += "Experimental group out of range";
                        break;
                    case -5:
                        sReturn += "CurveFitOle object is null";
                        break;
                    case -6:
                        sReturn += "Exception occured -->";
                        sReturn += _iWorkspace.ErrorProtocol;
                        break;
                    case -7:
                        sReturn += "Filename must not be empty";
                        break;
                    default:
                        sReturn = "Unknown";
                        break;
                }
                this.Log(sReturn + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallanSaveStandards");
            }
        }

        public void MallanModifyLayout(string LayoutPath)
        {
            try
            {
                string sNewLayout = "";
                StreamReader reader = File.OpenText(LayoutPath);//Layout.txt
                sNewLayout = reader.ReadToEnd();

                bool bOk = this._iWorkspace.ModifyLayout(sNewLayout);
                this.Log("iWorkspace: ModifyLayout = " + bOk + "\n");
                this.Log("iWorkspace: ModifyLayouts error protocol = " +this. _iWorkspace.ErrorProtocol + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallanModifyLayout");
            }
        }

        public string[] MallanGetDataNames()
        {
            try
            {
                string sNames =this._iWorkspace.DataNames;
                this.Log("iWorkspace: Data names = " + sNames + "\n");
                string[] sDataArray = sNames.Split('\t');
                this.Log("Available output names = ");
                foreach (string s in sDataArray)
                {
                    
                    this.Log(s + ", ");
                }
                return sDataArray;
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallanGetDataNames");
            }
            return null;
        }

        public void MallanInsertSamples(string Path)
        {
            try
            {
                bool bOk = this._iWorkspace.InsertSampleIDs(Path, 1);//@"D:\Temp\Test.tpl"
                this.Log("iWorkspace: Insert Sample ID´s = " + bOk + "\n");
                this.Log("iWorkspace: Insert Sample ID´s error protocol = " + this._iWorkspace.ErrorProtocol + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallanInsertSamples");
            }
        }

        public void MallanDataAsTable(string DataName)
        {
            try
            {
                string sDataAsTable = this._iWorkspace.DataAsTable(DataName, 0);
                this.Log(sDataAsTable + "\n");
            }
            catch (Exception objExeception)
            {

                this.Log(objExeception.ToString()+"iWorkspace: Failed move MallanDataAsTable");
            }
           
        }
        #endregion
    }


   
}
