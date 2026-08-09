
using Sagian.IS.Modules.ServoShuttle;
using Sagian.Stable.Communications;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SerialPort = System.IO.Ports.SerialPort;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {


            //IntPtr file = SerialPort.NativeMethods.CreateFile("COM2", 3221225472U, 0U, IntPtr.Zero, 3U, 1073741824U, IntPtr.Zero);

            ////IntPtr file = SerialPort.NativeMethods.CreateFile(string.Format("\\\\.\\{0}", (object)this._PortName), 3221225472U, 0U, IntPtr.Zero, 3U, 1073741824U, IntPtr.Zero);
            //if (file.ToInt32() == -1)
            //{
            //    var k=SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error());

            //    //Application.Current.Dispatcher.Invoke((Delegate)opened, (object)string.Format("Failed to open {0}: {1}", (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));

            //    //Application.Current.Dispatcher.BeginInvoke((Delegate)opened, (object)string.Format("Failed to open {0}: {1}", (object)this._PortName, (object)SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
            //    //this.Synchronize.BeginInvoke((Delegate) opened, (object) string.Format("Failed to open {0}: {1}", (object) this._PortName, (object) SerialPort.ErrorHelper.GetErrorMessage(Marshal.GetLastWin32Error())));
            //}







            //ServoShuttleDeviceController servoShuttleDeviceController = new ServoShuttleDeviceController();
            //servoShuttleDeviceController.Open("COM2");
            //Thread.Sleep(3000);
            //servoShuttleDeviceController.Home();

            Encoding Encoder = (Encoding)new ASCIIEncoding();
            var data = Encoder.GetBytes("HOME");

            var msg = new TransportProtocolBase.Message(data.Length)
            {
                Data = data
            };
            List<byte> bytes = new List<byte>();
            //byte[] buffer = new byte[200];
            msg.SeqNo = 1;
            int b = msg.Length + 1;
            bytes.Add((byte)225);
            bytes.AddB((byte)b);
            bytes.AddB((byte)msg.SeqNo);//不能是0
            ushort maxValue = ushort.MaxValue;
            ushort crc = CRC.crc16(maxValue, msg.SeqNo);
            for (int index = 0; index < msg.Length; ++index)
            {
                byte num = msg.Data[index];
                //一位一位加
                bytes.AddB(num);
                crc = CRC.crc16(crc, num);
            }
            bytes.AddB((byte)((uint)crc & (uint)byte.MaxValue));
            bytes.AddB((byte)((uint)crc >> 8));


            //var newlinebytes = Encoder.GetBytes("\r\n");
            //foreach (var item in newlinebytes)
            //{
            //    bytes.Add(item);
            //} 

            SerialPort serialPort = new SerialPort("COM2", 38400, Parity.None, 8, StopBits.One);
            serialPort.ReadTimeout = 3000;
            serialPort.NewLine = "\r\n";
            serialPort.DtrEnable = true;
            serialPort.RtsEnable = true;
            serialPort.Open();
            //serialPort.DataReceived += this.Port_DataReceived;

            //List<string> x= new List<string>();
            //foreach (var item in bytes)
            //{
            //    x.Add(item.ToString("X"));
            //}

            try
            {
                //var A= Encoding.ASCII.GetString(bytes.ToArray(), 0, bytes.Count);
                serialPort.Write(bytes.ToArray(), 0, bytes.Count);
                //serialPort.WriteLine(A);
            }
            catch (Exception)
            {
                serialPort.Close();

            }
            Thread.Sleep(10000);

            // serialPort.Close(); 
        }


        //    protected void SendPacket(TransportProtocolBase.Message msg)
        //{
        //    int b = msg.Length + 1;
        //    this.SerialSend((byte)225);
        //    if (b > (int)sbyte.MaxValue)
        //    {
        //        this.SendByte((byte)(b >> 8 & (int)sbyte.MaxValue | 128));
        //        this.SendByte((byte)(b & (int)byte.MaxValue));
        //    }
        //    else
        //        this.SendByte((byte)b);
        //    ushort maxValue = ushort.MaxValue;
        //    this.SendByte(msg.SeqNo);
        //    ushort crc = CRC.crc16(maxValue, msg.SeqNo);
        //    for (int index = 0; index < msg.Length; ++index)
        //    {
        //        byte num = msg.Data[index];
        //        this.SendByte(num);
        //        crc = CRC.crc16(crc, num);
        //    }
        //    this.SendByte((byte)((uint)crc & (uint)byte.MaxValue));
        //    this.SendByte((byte)((uint)crc >> 8));
        //}



    }

    //static void Main(string[] args)
    //{
    //    string bin = "101011111110101101010";
    //    Console.WriteLine("二 转 十六进制:" + string.Format("{0:x}", Convert.ToInt32(bin, 2)));
    //    string s1 = string.Format("{0:x}", Convert.ToInt32(bin, 2));
    //    string s2 = HexString2BinString(s1);
    //    Console.WriteLine("十六进制 转 二 :" + s2);
    //    Console.ReadLine();
    //}

    //static string HexString2BinString(string hexString)
    //{
    //    string result = string.Empty;
    //    foreach (char c in hexString)
    //    {
    //        int v = Convert.ToInt32(c.ToString(), 16);
    //        int v2 = int.Parse(Convert.ToString(v, 2));
    //        // 去掉格式串中的空格，即可去掉每个4位二进制数之间的空格，
    //        result += string.Format("{0:d4} ", v2);
    //    }
    //    return result;
    //}


    public static class aaa
    {

        public static void AddB(this List<byte> list, byte b)
        { 
            switch (b)
            {
                case 224:
                    list.Add((byte)224);
                    list.Add((byte)224);
                    break;
                case 225:
                    list.Add((byte)224);
                    list.Add((byte)1);
                    break;
                default:
                    list.Add(b);
                    break;
            }
             
        }
    }
}
