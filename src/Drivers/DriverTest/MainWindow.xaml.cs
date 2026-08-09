using DriverTest.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

namespace DriverTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel mainViewModel;
        public MainWindow()
        {
            InitializeComponent();
            mainViewModel= new MainViewModel();
            this.DataContext = mainViewModel;

        //    System.Diagnostics.Process p = new System.Diagnostics.Process();
        //   //p.StartInfo.Arguments = "cd C:\\Bioer\\Gene9660\\9600\\bin";


        ////   p.StartInfo.FileName = "C:\\WINDOWS\\system32\\cmd.exe / k cd / d \"C:\\Bioer\"";
        ////string s= @" C:\Windows\System32\cmd.exe / k cd /d" + "\"" + @" c:\Bioer" + "\"";
        ////    p.StartInfo.FileName =s;
         
        //    //   C:\Windows\System32\cmd.exe / k cd / d "D:\ServKit"
        //    p.StartInfo.FileName = "cmd.exe";
        //    p.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
        //    p.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
        //    p.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
        //    p.StartInfo.RedirectStandardError = true;//重定向标准错误输出
        //    p.StartInfo.CreateNoWindow = false;//不显示程序窗口
        //    p.Start();//启动程序
        //              ////监控日志
        //              //string catalog =  "@\"C:\\Bioer\\Gene9660\\9600\\bin\\Logs\"";
        //              //string watchLog = KeepWatchLog(catalog);



        //    string str = Console.ReadLine();
        //    p.StandardInput.WriteLine( "cd C:\\Bioer\\Gene9660\\9600\\bin");

        //    //向cmd窗口发送输入信息
        //    p.StandardInput.WriteLine(str + "cd C:\\Bioer\\Gene9660\\9600\\bin" + "&&LineGene9600.exe /lid 0" );

        //    p.StandardInput.AutoFlush = true;
        //    //p.StandardInput.WriteLine("exit");
        //    //向标准输入写入要执行的命令。这里使用&是批处理命令的符号，表示前面一个命令不管是否执行成功都执行后面(exit)命令，如果不执行exit命令，后面调用ReadToEnd()方法会假死
        //    //同类的符号还有&&和||前者表示必须前一个命令执行成功才会执行后面的命令，后者表示必须前一个命令执行失败才会执行后面的命令



        //    //获取cmd窗口的输出信息
        //    string output = p.StandardOutput.ReadToEnd();

        //    //var check = CheckExecute(output);
        //    //if (check != null && watchLog != null)
        //    //{
        //    //    CheckLidOpen(watchLog);
        //    //}

        //    //StreamReader reader = p.StandardOutput;
        //    //string line=reader.ReadLine();
        //    //while (!reader.EndOfStream)
        //    //{
        //    //    str += line + "  ";
        //    //    line = reader.ReadLine();
        //    //}

            //p.WaitForExit();//等待程序执行完退出进程
            //p.Close();

        }

        private void RowDefinition_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState== WindowState.Normal ? WindowState.Maximized :WindowState.Normal;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
    }
}
