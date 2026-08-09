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

namespace Bioer.FQD_96APCR.Driver
{
    public class FQD_96APCRDriver
    {


        public FQD_96APCRDriver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        }



        public void Log(string message)
        {
            if (this.TraceLog != null)
            {
                this.TraceLog(message);
            }
        }


        private Action<string> TraceLog;




        //开门
        public void OpenDoorCommand(string catalog)
        {
            //若无监控文件，则创建
            CreateLogFile(catalog);

            ////监控日志路径
            string logCatalog = catalog + "\\Logs";

            //获取监控日志
            IFileProvider fileProvider = new PhysicalFileProvider(logCatalog);

            string logname = DateTime.Now.ToString("yyyyMMdd") + ".log";

            var seekLength = fileProvider.GetFileInfo(logname).Length;


            #region cmd执行开盖操作
            //初始化cmd
            Process cmd = InitializeCMD();
            //向cmd窗口发送输入信息
            cmd.StandardInput.WriteLine("cd " + catalog);
            cmd.StandardInput.WriteLine(" LineGene9600.exe /lid 0");
            cmd.StandardInput.WriteLine("&exit");
            cmd.StandardInput.AutoFlush = true;
            #endregion

            #region 开盖判断
            System.Threading.Thread.Sleep(5000);
            string? content = null;
            content = LoadFile(fileProvider, logname, seekLength);

            if (content == null || !content.Contains("LidOpen"))
            {
                cmd.Close();//将之前的cmd关闭
                #region cmd执行开盖操作
                System.Threading.Thread.Sleep(500);
                //初始化cmd
                Process cmd1 = InitializeCMD();
                //向cmd窗口发送输入信息
                cmd1.StandardInput.WriteLine("cd " + catalog);
                cmd1.StandardInput.WriteLine(" LineGene9600.exe /lid 0");
                cmd1.StandardInput.WriteLine("&exit");
                cmd1.StandardInput.AutoFlush = true;
                #endregion
                System.Threading.Thread.Sleep(5000);
                content = LoadFile(fileProvider, logname,seekLength);
                if(content == null || !content.Contains("LidOpen"))
                {
                    throw new Exception("Error: " + "执行开盖失败" + ",日志问题" + content);
                }
            }
            if (content.Contains("LidOpen failure,already LidOpen"))
            {
                return;
            }
            if (content.Contains("LidOpen failure") && !content.Contains("LidOpen failure,already LidOpen"))
            {
                throw new Exception("Error: " + content);
            }
            if (content.Contains("LidOpen success") || content.Contains("LidOpen failure,already LidOpen"))
            {
                System.Threading.Thread.Sleep(8000);
                return;
            }

            throw new Exception("Error: " + content);
            #endregion
        }

        //关门
        public void CloseDoorCommand(string catalog)
        {
            //若无监控文件，则创建
            CreateLogFile(catalog);

            ////监控日志路径
            string logCatalog = catalog + "\\Logs";

            //获取监控日志
            IFileProvider fileProvider = new PhysicalFileProvider(logCatalog);

            string logname = DateTime.Now.ToString("yyyyMMdd") + ".log";

            var seekLength = fileProvider.GetFileInfo(logname).Length;

            #region cmd执行开盖操作
            //初始化cmd
            Process cmd = InitializeCMD();
            //向cmd窗口发送输入信息
            cmd.StandardInput.WriteLine("cd " + catalog);
            cmd.StandardInput.WriteLine(" LineGene9600.exe /lid 1");
            cmd.StandardInput.WriteLine("&exit");
            cmd.StandardInput.AutoFlush = true;
            #endregion

            #region 关盖判断
            System.Threading.Thread.Sleep(6000);
            string? content = null;
            content = LoadFile(fileProvider, logname, seekLength);
            if (content == null || !content.Contains("LidClose"))
            {
                cmd.Close();//将之前的cmd关闭
                #region cmd执行开盖操作
                //初始化cmd
                System.Threading.Thread.Sleep(500);
                Process cmd1 = InitializeCMD();
                //向cmd窗口发送输入信息
                cmd1.StandardInput.WriteLine("cd " + catalog);
                cmd1.StandardInput.WriteLine(" LineGene9600.exe /lid 1");
                cmd1.StandardInput.WriteLine("&exit");
                cmd1.StandardInput.AutoFlush = true;
                System.Threading.Thread.Sleep(6000);
                content = LoadFile(fileProvider, logname, seekLength);
                #endregion
                if (content == null || !content.Contains("LidClose"))
                {
                    throw new Exception("Error: " + "执行关盖失败" + content);
                }
            }
            if (content.Contains("LidClose failure,already LidClose"))
            {
                return;
            }
            if (content.Contains("LidClose failure") && !content.Contains("LidClose failure,already LidClose"))
            {
                throw new Exception("Error: " + content);
            }
            if (content.Contains("LidClose success") || content.Contains("LidClose failure,already LidClose"))
            {
                System.Threading.Thread.Sleep(14000);
                return;
            }

            throw new Exception("Error: " + content);
            #endregion
        }

        //运行
        public void OperationCommand(string catalog, string xmlName, string fqdName, string? xlsName = null, int? maxDelay = -1)
        {
            if (xmlName == null)
                throw new InvalidOperationException("Warning: 未输入 xml");
            if (fqdName == null)
                throw new InvalidOperationException("Warning: 未输入 fqd结果名称");
            if (maxDelay < 0)
                throw new InvalidOperationException("Warning: 未输入 最大时延");

            int millisecondsTimeout = maxDelay * 60 * 1000 ?? 0;

            autoResetEvent.Reset();
            //若无监控文件，则创建
            CreateLogFile(catalog);

            //执行关门
            CloseDoorCommand(catalog);

            ////监控日志路径
            KeepWatchLog(catalog);

            //初始化cmd
            var cmd = InitializeCMD();

            //向cmd窗口发送输入信息
            cmd.StandardInput.WriteLine("cd " + catalog);

            if (xlsName != null)
            {
                cmd.StandardInput.WriteLine($"LineGene9600.exe /run {xmlName} {fqdName} {xlsName}");
            }
            else
            {
                cmd.StandardInput.WriteLine($"LineGene9600.exe /run {xmlName} {fqdName}");
            }

            cmd.StandardInput.WriteLine("&exit");
            cmd.StandardInput.AutoFlush = true;

            //等待完成的信号
            if (!autoResetEvent.WaitOne(millisecondsTimeout))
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
                throw new Exception("超时");
            }

        }

        public static AutoResetEvent autoResetEvent = new AutoResetEvent(false);

        //初始化CMD
        public Process InitializeCMD()
        {
            System.Diagnostics.Process cmd = new Process();

            cmd.StartInfo.WorkingDirectory = @"C:\Windows\System32";
            cmd.StartInfo.FileName = @"C:\Windows\System32\cmd.exe";
            cmd.StartInfo.Verb = "runas";
            cmd.StartInfo.UseShellExecute = false;    //是否使用操作系统shell启动
            cmd.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
            cmd.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
            cmd.StartInfo.RedirectStandardError = true;//重定向标准错误输出
            cmd.StartInfo.CreateNoWindow = true;//不显示程序窗口

            cmd.Start();//启动程序
            return cmd;

        }
        public static long fileLength = 0;
        public static FileSystemWatcher watcher = null;

        //public static long nextFileLength = 0;
        public static FileSystemWatcher nextWatcher = null;

        public static string logname = string.Empty;
        //监控运行结果日志
        public void KeepWatchLog(string catalog)
        {
            string logCatalog = catalog + "\\Logs";

            IFileProvider fileProvider = new PhysicalFileProvider(logCatalog);

            logname = DateTime.Now.ToString("yyyyMMdd") + ".log";

            string nextlogname = DateTime.Now.AddDays(1).ToString("yyyyMMdd") + ".log";

            var seekLength = fileProvider.GetFileInfo(logname).Length;

            fileLength = seekLength;
            watcher = new FileSystemWatcher(logCatalog);
            watcher.Filter = $"{logname}";
            watcher.IncludeSubdirectories = true;
            watcher.EnableRaisingEvents = true;
            watcher.NotifyFilter = NotifyFilters.Attributes
                                 | NotifyFilters.CreationTime
                                 | NotifyFilters.DirectoryName
                                 | NotifyFilters.FileName
                                 | NotifyFilters.LastAccess
                                 | NotifyFilters.LastWrite
                                 | NotifyFilters.Security
                                 | NotifyFilters.Size;

            watcher.Changed += OnChanged;


            nextWatcher = new FileSystemWatcher(logCatalog);
            nextWatcher.Filter = $"{nextlogname}";
            nextWatcher.IncludeSubdirectories = true;
            nextWatcher.EnableRaisingEvents = true;
            nextWatcher.NotifyFilter = NotifyFilters.Attributes
                                 | NotifyFilters.CreationTime
                                 | NotifyFilters.DirectoryName
                                 | NotifyFilters.FileName
                                 | NotifyFilters.LastAccess
                                 | NotifyFilters.LastWrite
                                 | NotifyFilters.Security
                                 | NotifyFilters.Size;

            nextWatcher.Changed += OnChanged;

        }
        public static void OnChanged(object sender, FileSystemEventArgs e)
        {
            if (logname == string.Empty)
            {
                return;
            }
            string content = String.Empty;
            if (Monitor.TryEnter(monitor, 1000))
            {
                try
                {

                    using Stream stream = new FileStream(e.FullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    {
                        if (logname == e.Name)
                        {
                            stream.Seek(fileLength, SeekOrigin.Begin);
                        }
                        else
                        {
                            stream.Seek(0, SeekOrigin.Begin);
                        }
                        using StreamReader sr = new(stream);
                        content = sr.ReadToEnd();
                    }
                }
                catch (Exception)
                {
                }
                finally
                { Monitor.Exit(monitor); }
            }
            else
            {
                return;
            }

            if (content.Contains("RunComplete failure"))
            {
                watcher.Dispose();
                watcher = null;

                nextWatcher.Dispose();
                nextWatcher = null;

                throw new Exception("Error: " + "执行实验失败" + content);
            }
            if (content.Contains("RunComplete successful"))
            {
                autoResetEvent.Set();

                watcher.Dispose();
                watcher = null;

                nextWatcher.Dispose();
                nextWatcher = null;

                return;
            }
        }

        public static object monitor = new object();

        public string LoadFile(IFileProvider fileProvider, string logname, long seekLength)
        {
            Stream stream = fileProvider.GetFileInfo(logname).CreateReadStream();
            {
                stream.Seek(seekLength, SeekOrigin.Begin);
            }
            StreamReader sr = new(stream);
            return sr.ReadToEnd();
        }


        public void CreateLogFile(string catalog)
        {
            string logCatalog = catalog + "\\Logs";
            string logname = DateTime.Now.ToString("yyyyMMdd") + ".log";
            string logfile = logCatalog + "\\" + logname;
            if (! File.Exists(logfile))
            {
                File.Create(logfile).Close();
                //System.Threading.Thread.Sleep(1000);
            }
        }




    }
}
