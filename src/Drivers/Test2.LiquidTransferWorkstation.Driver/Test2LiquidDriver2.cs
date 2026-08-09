using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using BioFoundry.LiquidHandler;
using BioHandlerControl;
using BioHandlerControl.Modle;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.CSharp.RuntimeBinder;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Test2.LiquidTransferWorkstation.Driver
{

    public class Test2LiquidDriver2 : ISequenceDriver
    {
        /// <summary>
        /// 初始化BioHandlerRemoteControl类的新实例
        /// </summary>
        BioHandlerRemoteControl _bioHandlerRemoteControl;
        public BioHandlerRemoteControl BioHandlerRemoteControl { get => _bioHandlerRemoteControl; }

        private Action<string> TraceLog;

        private bool Error;


        public void Log(string message)
        {
            if (this.TraceLog == null)
                return;
            this.TraceLog(message);
        }


        public Test2LiquidDriver(Action<string> traceLog) => this.TraceLog = traceLog;


        public async Task     Connect()
        {
            if (null != _bioHandlerRemoteControl && _bioHandlerRemoteControl.GetConnectStatus())
            {
                _bioHandlerRemoteControl.Shutdown();

            }
            _bioHandlerRemoteControl = null;

            this._bioHandlerRemoteControl = new BioHandlerRemoteControl();

            var connected = await _bioHandlerRemoteControl.ConnectAsync();
            //_bioHandlerRemoteControl.Initialize();
            if (connected == false)
            {
                this.Log("Nemo连接失败");
                throw new InstrumentException("Nemo连接失败");

            }
            this.Log("LiquidDriver " + connected);
            Init();
        }

        public void LoadProtocol(string protocolName, double timeoutInMin)
        {
            try
            {
                //_bioHandlerRemoteControl.Initialize();
                if (this.BioHandlerRemoteControl?.GetStatus()?.OpenCtsable ?? false)
                {
                    //param1 + param2
                    var result = this.BioHandlerRemoteControl.LoadProtocol(protocolName);
                    this.TraceLog($"LoadProtocol-{result}");
                    System.Threading.Thread.Sleep((int)timeoutInMin);

                }
                else
                {
                    this.TraceLog($"LoadProtocol-状态不是OpenCtsable");
                }

            }
            catch (Exception exception)
            {
                this.TraceLog($"LoadProtocol-Exception");
            }
        }

        public void RunProtocol(double timeoutInMin)
        {
            try
            {
                //param1 + param2 
                //Task.Factory.StartNew(delegate
                //    {

                var result2 = this.BioHandlerRemoteControl.RunProtocol();
                this.TraceLog($"RunProtocol-{result2}");

                WaitForEndOfProtocol(DateTime.Now.AddMinutes(timeoutInMin));

                //}).ContinueWith(delegate (Task t)
                //{
                //    if (t.IsFaulted)
                //    {
                //        t.Exception.Handle((Exception e) => true);
                //    }
                //});

            }
            catch (Exception exception)
            {
                this.TraceLog($"RunProtocol-Exception");
            }
        }
        private bool Init()
        {
            bool init_res = false;
            init_res = _bioHandlerRemoteControl.Initialize(); 

            if(init_res)
            {
                return _bioHandlerRemoteControl.Initialize();
            }
            else
            {
                Stopwatch sp = new Stopwatch();
                sp.Start();
                while (sp.ElapsedMilliseconds<60000)
                {
                    Thread.Sleep(100);
                    var status = _bioHandlerRemoteControl.GetStatus();
                    if (status.Error > 0)
                    {
                        this.TraceLog($"初始化Nemo失败:{status.Error}");
                        return false;
                    }
                    if (status.InitComplete)
                    {
                        return true;
                    }
                }
                this.TraceLog($"初始化Nemo失败: 超时，超时事件60s");
                return false;
            }

        }

        public void LoadAndRunProtocol(string protocolName, double timeoutInMin)
        {
            if (this.BioHandlerRemoteControl?.GetStatus()?.OpenCtsable ?? false)
            {
                //param1 + param2
                var result = this.BioHandlerRemoteControl.LoadProtocol(protocolName);
                this.TraceLog($"LoadAndRunProtocol-LoadProtocol-{result}");
                if (result)
                {
                    //Task.Factory.StartNew(delegate(object remoteControl)
                    //{
                    System.Threading.Thread.Sleep((int)timeoutInMin);
                    //(remoteControl as BioHandlerRemoteControl)

                    //if (Init())
                    //{
                    //运行的开始
                    var result2 = this.BioHandlerRemoteControl.RunProtocol();
                    //运行的结束
                    this.TraceLog($"LoadAndRunProtocol-RunProtocol-{result2}");
                    if (result2)
                    {
                        WaitForEndOfProtocol(DateTime.Now.AddMinutes(timeoutInMin));
                    }
                    //}

                    //}, this.BioHandlerRemoteControl).ContinueWith(delegate (Task t)
                    //{
                    //    if (t.IsFaulted)
                    //    {
                    //        t.Exception.Handle((Exception e) => true);
                    //    }
                    //});
                }
            }
            else
            {
                this.TraceLog($"LoadAndRunProtocol-状态不是OpenCtsable");
            }
        }

        public void SetVariables(Dictionary<string, string> variableValueDictionary)
        {
            //暂时 什么都不做
        }

        public Dictionary<string, string> GetVariables(List<string> variablesToGet)
        {
            //暂时 什么都不做
            return null;
        }

        public void ContinueOnProtocolError(double timeoutInMin)
        {
            this.TraceLog($"ContinueOnProtocolError:{this.BioHandlerRemoteControl.GetStatus().Error}");
        }

        public void Stop()
        {
            this.BioHandlerRemoteControl.Stop();
        }

        public void ShutDown()
        { 
            this.BioHandlerRemoteControl.Shutdown();
            this._bioHandlerRemoteControl = null;
        }

        public void Pause(bool isPaused)
        {
            if (isPaused)
            {
                this.BioHandlerRemoteControl.Pause();
            }
            else
            {
               if (this.BioHandlerRemoteControl.GetStatus().Pauseable)
                {
                    this.BioHandlerRemoteControl.Continue();
                } 
            } 
        }

        public void WaitForEndOfProtocol(DateTime timeout)
        {
            Thread.Sleep(5000);
            //运行中
            while (this.BioHandlerRemoteControl.GetStatus().Runing)
            {
                Thread.Sleep(1000);
                //Held:暂停完成 --Complete:运行完成

                var status = this.BioHandlerRemoteControl.GetStatus();
                if (status !=null&&(this.BioHandlerRemoteControl.GetStatus().Held || this.BioHandlerRemoteControl.GetStatus().Complete))
                    return;
                TimeOutHelper.IsTimeOut(timeout);
            }
            if (this.BioHandlerRemoteControl.GetStatus().Error > 0)
            {
                throw new InvalidOperationException("Error during method execution: " + this.Error);
            }
        }
    }
}
