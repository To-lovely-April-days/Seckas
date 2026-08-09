using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using Tecan.At.Common.DocumentManagement;

namespace TecanServerApp
{
    public class Program
    {
        public static log4net.ILog Log = log4net.LogManager.GetLogger("TecanServerApp");//MethodBase.GetCurrentMethod().DeclaringType
        private static int SocketServerPort = 5002;
        static void Main(string[] args)
        {
            Console.Title="TecanServerApp";
            Start();
            Log.Info(DateTime.Now+":服务启动");
            IntPtr ParenthWnd = new IntPtr(0);
            IntPtr et = new IntPtr(0);
            ParenthWnd = FindWindow(null, Console.Title);       //根据Title 找到对应窗口的句柄，进行操作
            ShowWindow(ParenthWnd, 2);//隐藏本dos窗体, 0: 后台执行；1:正常启动；2:最小化到任务栏；3:最大化

            while (true)
            {

                
                string str = Console.ReadLine();
                switch (str)
                {
                    case "quit":
                        return;
                }
            }

        }



        public static bool Start()
        {
           
            try
            {
               
                var server = new ServerSocketAsync(SocketServerPort); //监听0.0.0.0:19990
                CommaD comma = new CommaD(server);
                comma._Log=Log;
                server.Receive += (a, b) => {
                    Log.Info(string.Format("{0} 接受到了消息{1}：{2}", DateTime.Now, b.Receives, b.Messager));
                    Console.WriteLine(string.Format("{0} 接受到了消息{1}：{2}", DateTime.Now, b.Receives, b.Messager));

                    switch (b.Messager.Action)
                    {
                        case "CreateConnect":
                            comma.CreateConnect();
                            break;
                        case "PlateOut":
                            comma.PlateOut();
                            break;
                        case "PlateIn":
                            comma.PlateIn();
                            break;
                        case "TemperatureOn":
                            comma.TemperatureOn();
                            break;
                        case "TemperatureOff":
                            comma.TemperatureOff();
                            break;
                        case "GetTemperatureTarget":
                            comma.GetTemperatureTarget();
                            break;
                        case "StopMeasurement":
                            comma.StopMeasurement();
                            break;
                        case "Disconnect":
                            comma.Disconnect();
                            break;
                        case "StartMeasurement":
                            clsParms parms = JsonConvert.DeserializeObject<clsParms>(b.Messager.Arg.ToString());
                            comma.StartMeasurement(parms.FilePath,parms.isExcelOut,parms.ExcelWorkingMode,parms.NumberOfMeasurements,parms.MeasurementInterval,parms.MeasurementTimeoutThreshold);
                             
                            break;
                        case "SetTemperatureTarget":
                            comma.SetTemperatureTarget(double.Parse(b.Messager.Arg.ToString()));
                            break;
                    }
                   
                };
                server.Accepted += (a, b) => {
                    Console.WriteLine("{0} 新连接：{1}", DateTime.Now, b.Accepts);
                };
                server.Closed += (a, b) => {
                    Console.WriteLine("{0} 关闭了连接：{1}", DateTime.Now, b.AcceptSocketId);
                };
                server.Error += (a, b) => {
                    Console.WriteLine("{0} 发生错误({1})：{2}", DateTime.Now, b.Errors,
                        b.Exception.Message + b.Exception.StackTrace);
                };
                server.Start();
                Console.WriteLine("服务启动");
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }


        [DllImport("User32.dll", EntryPoint = "ShowWindow")]   //
        private static extern bool ShowWindow(IntPtr hWnd, int type);

        [DllImport("User32.dll", EntryPoint = "FindWindow")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    }
    public class clsParms
    {
        public string FilePath { get; set; }

        public bool isExcelOut { get; set; }

        public string ExcelWorkingMode { get; set; }

        public int NumberOfMeasurements { get; set; }

        public int MeasurementInterval { get; set; }

        public int MeasurementTimeoutThreshold { get; set; }
        
    }
}
