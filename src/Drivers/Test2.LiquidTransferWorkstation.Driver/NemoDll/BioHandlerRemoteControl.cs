using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BioHandlerControl.Modle; 

namespace BioHandlerControl
{
    public class BioHandlerRemoteControl : IBioHandlerRemoteControl
    {
        private Action<string> TraceLog;
 
        public BioHandlerRemoteControl()
        {
            socket = new SocketCient();
            AddAutoReset();
        }
       
        public BioHandlerRemoteControl(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
            socket =new SocketCient(traceLog);
            AddAutoReset();
        }
        private void AddAutoReset()
        {
            CallBackEventDic = new Dictionary<string, AutoResetEvent>();
            CallBackEventDic.Add("GetStatus", new AutoResetEvent(false));
            CallBackEventDic.Add("GetVariables", new AutoResetEvent(false));
            CallBackEventDic.Add("LoadProtocol", new AutoResetEvent(false));
            CallBackEventDic.Add("GetCTSName", new AutoResetEvent(false));
            CallBackEventDic.Add("Initialize", new AutoResetEvent(false));
            CallBackEventDic.Add("Pause", new AutoResetEvent(false));
            CallBackEventDic.Add("RunProtocol", new AutoResetEvent(false));
            CallBackEventDic.Add("SetVariables", new AutoResetEvent(false));
            CallBackEventDic.Add("Stop", new AutoResetEvent(false));
            CallBackEventDic.Add("Continue", new AutoResetEvent(false));

            CallBackEventDic.Add("ClearError", new AutoResetEvent(false));
            CallBackEventDic.Add("Home", new AutoResetEvent(false));

        }
        private readonly object lockParse = new object();
        private readonly object lockGteStatus = new object();
        private readonly object lockGetVariables = new object();
        private readonly object lockLoadProtocol = new object();
        private readonly object lockGetCTSName = new object();
        private readonly object lockInitialize = new object();
        private readonly object lockPause = new object();
        private readonly object lockContinue = new object();
        private readonly object lockRunProtocol = new object();
        private readonly object lockStop = new object();
        private readonly object lockSetVariables = new object();
        private readonly object lockClearError = new object();
        private readonly object lockHomer = new object();
        private readonly SocketCient socket;

        private string ReceiveMessage { get; set; }
        private bool mLogEnable = true;
        /// <summary>
        /// 回调完成信号量
        /// </summary>
        private Dictionary<string, AutoResetEvent> CallBackEventDic { get; set; }
        private AutoResetEvent ActionDone { get; set; } =new AutoResetEvent(false);

        private string mMsg=string.Empty;
        private void CallBack(string msg)
        {
            lock (lockParse)
            {
                if(msg !=mMsg)
                {
                    TraceLog?.Invoke(msg);
                    mMsg=msg;
                } 
                ActionDone.Reset();
                string[] msgs=msg.Split(':');
                if (msgs.Count()==2 && CallBackEventDic.ContainsKey(msgs[0]))
                {
                    this.ReceiveMessage = msgs[1];
                    CallBackEventDic[msgs[0]].Set();
                    ActionDone.WaitOne(2000);
                }
            }
        }
        /// <summary>
        /// 获取设备状态
        /// </summary>
        /// <returns></returns>
        public Status GetStatus()
        {
            //防止多次调用GetStatus()，造成混乱
            lock (lockGteStatus)
            {
                //使用自己的CallBackEventDic["GetStatus"]，避免与别的方法的信号量混乱
                //避免超时后，CallBack()发送Set(),再次触发GetStatus()直接运行
                CallBackEventDic["GetStatus"].Reset();
                //发送消息 
                socket.Send("GetStatus", CallBack);

                TResult<string, Status> result = new TResult<string, Status>();
                Status status = new Status();
                //等待相应的回调完成，超时自动结束
                if (CallBackEventDic["GetStatus"].WaitOne(3000))
                {
                    var msgs=ReceiveMessage.Split(',');
                    //接收完成，允许回调函数结束
                    ActionDone.Set();

                    //回调完成，返回数据
                    result.IsSuccess = true;
                    result.Result = status;
                    result.Status = "OK";

                    status.Runing = bool.Parse(msgs[0].Split('=')[1]);
                    status.Holding = bool.Parse(msgs[1].Split('=')[1]);
                    status.Reseting = bool.Parse(msgs[2].Split('=')[1]);
                    status.Idle = bool.Parse(msgs[3].Split('=')[1]);
                    status.Pauseable = bool.Parse(msgs[4].Split('=')[1]);
                    status.Resettable = bool.Parse(msgs[5].Split('=')[1]);
                    status.OpenCtsable = bool.Parse(msgs[6].Split('=')[1]);
                    status.InitComplete = bool.Parse(msgs[7].Split('=')[1]);
                    status.Held = bool.Parse(msgs[8].Split('=')[1]);
                    status.Complete = bool.Parse(msgs[9].Split('=')[1]);
                    status.Remote = bool.Parse(msgs[10].Split('=')[1]);
                    status.Error = int.Parse(msgs[11].Split('=')[1]);
                    return status;
                }
                else
                {
                    //接收数据超时
                    result.IsSuccess = false;
                    result.Status = "TimeOut";
                    return null;
                }
            }
        }
        public bool Initialize()
        {
            lock (lockInitialize)
            {
                CallBackEventDic["Initialize"].Reset();

                socket.Send("Initialize", CallBack);

                if (CallBackEventDic["Initialize"].WaitOne())
                {
                    string msg = ReceiveMessage;
                    ActionDone.Set(); 
                    if (msg == "true")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;
            }
        }

        public bool Pause()
        {
            lock (lockPause)
            {
                CallBackEventDic["Pause"].Reset();
                socket.Send("Pause", CallBack);
                if (CallBackEventDic["Pause"].WaitOne())
                {
                    string msg = ReceiveMessage;
                    ActionDone.Set();

                    if (msg == "true")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;
            }
        }
        public bool RunProtocol()
        {
            lock (lockRunProtocol)
            {
                CallBackEventDic["RunProtocol"].Reset();

                socket.Send("RunProtocol", CallBack);

                if (CallBackEventDic["RunProtocol"].WaitOne())
                {
                    string msg = ReceiveMessage;
                    ActionDone.Set();

                    if (msg == "true")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;
            }
        }

        public bool Stop()
        {
            lock (lockStop)
            {
                CallBackEventDic["Stop"].Reset();
                socket.Send("Stop", CallBack);

                if (CallBackEventDic["Stop"].WaitOne())
                {
                    string msg = ReceiveMessage;
                    ActionDone.Set();
                    if (msg == "true")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;
            }
        }

        public bool Home()
        {
            lock (lockHomer)
            {
                CallBackEventDic["Home"].Reset();
                socket.Send("Home", CallBack);

                if (CallBackEventDic["Home"].WaitOne())
                {
                    string msg = ReceiveMessage;
                    ActionDone.Set();
                    if (msg == "true")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;
            }
        }

        public bool GetConnectStatus()
        {
            return socket.Connected;    
        }
        public string GetCTSName()
        {
            lock (lockGetCTSName)
            {
                CallBackEventDic["GetCTSName"].Reset();
                socket.Send("GetCTSName", CallBack);

                TResult<string, string> result = new TResult<string, string>();
                if (CallBackEventDic["GetCTSName"].WaitOne(3000))
                {
                    string msg = ReceiveMessage;
                    ActionDone.Set();

                    result.IsSuccess = true;
                    result.Result = msg;
                    result.Status = "OK";
                    return msg;
                }
                else
                {
                    result.IsSuccess = false;
                    result.Status = "TimeOut";
                    return null;
                }
            }
        }
        public void Shutdown()
        {
            socket.Close();
        }
        public bool SetVariables(List<Variable> variables)
        {
            if (variables == null)
            {
                return false;
            }
            lock (lockSetVariables)
            {
                CallBackEventDic["SetVariables"].Reset();

                string msg = "SetVariables:";
                foreach (var item in variables)
                {
                    msg += $"{item.Name}={item.Value},";
                }
                //移除最后一个逗号
                msg = msg.Remove(msg.Length - 1);

                socket.Send(msg, CallBack); 

                if (CallBackEventDic["SetVariables"].WaitOne(3000))
                {
                    string rMsg = ReceiveMessage;
                    ActionDone.Set();

                    if (rMsg == "true")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;
            }
        }
        public bool LoadProtocol(string path)
        {
            lock (lockLoadProtocol)
            {
                CallBackEventDic["LoadProtocol"].Reset();
                socket.Send($"LoadProtocol:{path}", CallBack);

                TResult<string, bool> result = new TResult<string, bool>();
                if (CallBackEventDic["LoadProtocol"].WaitOne())
                {
                    string rMsg = ReceiveMessage;
                    ActionDone.Set();

                    if (rMsg == "true")
                    {
                        result.IsSuccess = true;
                        result.Status = "OK";
                        return true;
                    }
                    else
                    {
                        result.IsSuccess = false;
                        result.Status = "notexist";
                        return false;
                    }
                }
                else
                {
                    result.IsSuccess = false;
                    result.Status = "TimeOut";
                    return false;
                }
            }
        }
        public List<Variable> GetVariables()
        {
            lock (lockGetVariables)
            {
                CallBackEventDic["GetVariables"].Reset();
                socket.Send("GetVariables", CallBack);

                List<Variable> variables = new List<Variable>();
                TResult<string, List<Variable>> result = new TResult<string, List<Variable>>();
                if (CallBackEventDic["GetVariables"].WaitOne(3000))
                {
                    string rMsg = ReceiveMessage;
                    ActionDone.Set();

                    result.IsSuccess = true;
                    result.Result = variables;
                    result.Status = "OK";

                    //没有变量
                    if (rMsg.Contains("notexist"))
                    {
                        return variables;
                    }
                    foreach (var item in rMsg.Split(','))
                    {
                        var v = item.Split('=');
                        variables.Add(new Variable(v[0], double.Parse(v[1])));
                    }
                    return variables;
                }
                else
                {
                    result.IsSuccess = false;
                    result.Status = "TimeOut";
                    return null;
                }
            }
        }
        public bool Continue()
        {
            lock (lockContinue)
            {
                CallBackEventDic["Continue"].Reset();

                socket.Send("Continue", CallBack);

                if (CallBackEventDic["Continue"].WaitOne(3000))
                {
                    string rMsg = ReceiveMessage;
                    ActionDone.Set();

                    if (rMsg == "true")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                return false;
            }
        }
        public async Task<bool> ConnectAsync()
        {
            return await socket.ConnectService();
        }

        /// <summary>
        /// 清理Error--每次调用ClearError后，必须重新GetStatus
        /// </summary>
        /// <returns></returns>
        public void GetClearError()
        {
            lock (lockClearError)
            {
                CallBackEventDic["ClearError"].Reset();
                //发送消息
                socket.Send("ClearError", CallBack);
            }
        }
    }
}
