using BioFoundry.ApplicationManager.Instruments;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.LiquidHandler;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BioFoundry.Nuclein.Driver
{

    public class NucleinDriver : ISequenceDriver
    { 
        NucleinRemoteControl _nucleinRemoteControl; 

        private Action<string> TraceLog;

        private DateTime mStartPauseTime =DateTime.Now;  
        private bool mIsPaused = false;
        private bool mIsStoped = false;
        private const int mWaitTimoutMs= 10000;
        private string mProtocolName;

        public void Log(string message)
        {
            if (this.TraceLog == null)
                return;
            this.TraceLog(message);
        }
         
        public NucleinDriver(Action<string> traceLog) => this.TraceLog = traceLog;


        public void Connect(string ip,int port)
        {
            if (null != _nucleinRemoteControl && _nucleinRemoteControl.GetConnectStatus())
            {
                _nucleinRemoteControl.Shutdown();
            }
            _nucleinRemoteControl = null;
            mIsStoped = false;
            mIsPaused = false;
            this._nucleinRemoteControl = new NucleinRemoteControl(this.TraceLog);

            bool connected = false;
            var task = Task.Run(async () =>
            {
                connected = await _nucleinRemoteControl.ConnectAsync(ip, port);
                if (connected)
                {
                    this.Log("核酸提取仪连接成功");
                    bool loginRes = _nucleinRemoteControl.RunCommand("LG-admin,admin", ""); //登录
                    if (loginRes == false)
                    {
                        this.Log("核酸提取仪登录失败");
                    }
                }
                else
                {
                    this.Log("核酸提取仪连接失败");
                }

            });

            int waitIndex = Task.WaitAny(new[] { task }, mWaitTimoutMs);

            if (connected == false)
            {
                throw new InstrumentException("核酸提取仪连接失败");
            }  
        }

        public void RotationNest(int nestIndex)
        { 
            if(_nucleinRemoteControl==null)
            {
                throw new InstrumentException("核酸提取仪未连接");
            }

            bool res = false;
            string msg = string.Empty;
            var task = Task.Run(() =>
            {
                string cmd = $"RT-{nestIndex}";
                res = _nucleinRemoteControl.RunCommand(cmd, "RTE");
                if (res == false)
                {
                    msg = $"核酸提取仪旋转至槽位:{nestIndex} 失败";
                    this.Log(msg);
                }
            }); 
            int waitIndex = Task.WaitAny(new[] { task }, 20000);

            if (res == false)
            {
                throw new InstrumentException(msg);
            } 
        }
         
        public void LoadProtocol(string protocolName, double timeoutInMin)
        {
            if (_nucleinRemoteControl == null)
            {
                throw new InstrumentException("核酸提取仪未连接");
            }

            mProtocolName =protocolName;
            bool res = false;
            string msg = string.Empty;
            var task = Task.Run(() =>
            {
                string cmd = $"OP-{protocolName.Trim()}";
                res = _nucleinRemoteControl.RunCommand(cmd, "OPE");
                if (res == false)
                {
                    msg = $"核酸提取仪打开实验失败";
                    this.Log(msg);
                }
            });
            int waitMs =(int) (timeoutInMin * 60) * 1000;
            int waitIndex = Task.WaitAny(new[] { task }, waitMs);

            if (res == false)
            {
                throw new InstrumentException(msg);
            } 
        }

        public void RunProtocol(double timeoutInMin)
        {
            if (_nucleinRemoteControl == null)
            {
                throw new InstrumentException("核酸提取仪未连接");
            }

            string msg = string.Empty;
            var task = Task.Run(() =>
            {
                string cmd = $"RO-x";
                this.Log($"开始运行实验，实验名称：{mProtocolName}");
                _nucleinRemoteControl.RunCommand(cmd, ""); 
            }); 
            int waitIndex = Task.WaitAny(new[] { task }, mWaitTimoutMs);

            WaitForEndOfProtocol(DateTime.Now.AddMinutes(timeoutInMin));
              
        }


        public void LoadAndRunProtocol(string protocolName, double timeoutInMin)
        {
            LoadProtocol(protocolName, timeoutInMin);
            RunProtocol(timeoutInMin);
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
           
        }

        public void Stop()
        {
            bool res = false;
           
          //   res = _nucleinRemoteControl.RunCommand("EX-x", "EXE");
            //if (res )
            {
                mIsPaused = false;
                mIsStoped = true;
                this.Log("核酸提取仪停止成功");
            }
            //else
            //{
            //    mIsStoped = false;
            //    this.Log("核酸提取仪停止失败");
            //} 
        }
         
        public void ShutDown()
        {
            this._nucleinRemoteControl?.Shutdown();
            this._nucleinRemoteControl = null;
            mIsStoped = false;
        }

        public void Pause(bool isPaused)
        {
            if(mIsStoped)
            {
                return;
            }
            if (isPaused)
            { 
                mIsPaused =  _nucleinRemoteControl?.RunCommand("ST-x", "STE") ?? false; 
                if (mIsPaused == false)
                {
                    this.TraceLog($"pause-Exception");
                    throw new InstrumentException("LiquidDriver pause Fail");
                }
                mStartPauseTime = DateTime.Now;
            }
            else
            {
               if (mIsPaused)  
                {
                    this._nucleinRemoteControl?.RunCommand("PA-x", "PAE"); 
                    mIsPaused=false;
                }
            }
        }

        public void WaitForEndOfProtocol(DateTime timeout)
        {
            Thread.Sleep(1000);
            if(_nucleinRemoteControl==null)
            {
                throw new InstrumentException("核酸提取仪控制对象为空：_nucleinRemoteControl==null");
            }
           
            //运行中
            while (true)  
            {
                Thread.Sleep(100);
  
                if (mIsStoped)
                {
                    return;
                }

                if (_nucleinRemoteControl.ReceiveMessage=="FSE")
                {
                    return;
                }

                if (_nucleinRemoteControl.ReceiveMessage == "ROEFSE")
                {
                    throw new InstrumentException($"核酸提取仪实验:{mProtocolName} 运行失败, 仪器返回值为：ROEFSE"); 
                }

                if (mIsPaused)
                {
                    var pauseTimeSpan=DateTime.Now - mStartPauseTime;
                    mStartPauseTime = DateTime.Now;
                    timeout = timeout.Add(pauseTimeSpan);
                }

                if( TimeOutHelper.IsTimeOut(timeout))
                {
                    this.TraceLog("移液工作站执行流程超时");
                    throw new TimeoutException("移液工作站执行流程超时");
                    //  Stop() ; 
                 
                 }

            }
        }
         

    }
}
