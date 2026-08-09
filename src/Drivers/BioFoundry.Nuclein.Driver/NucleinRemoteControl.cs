using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Interop;
using BioFoundry.ApplicationManager.CommonModels;
using BioHandlerControl;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Office2013.Excel;

namespace BioFoundry.Nuclein.Driver
{
    public class NucleinRemoteControl
    {
        private Action<string> TraceLog; 
        private readonly object lockParse = new object();
        private readonly object lockCmd = new object(); 
        private Dictionary<string, AutoResetEvent> CallBackEventDic { get; set; }
        private AutoResetEvent ActionDone { get; set; } = new AutoResetEvent(false);
        private readonly SocketCient socket;

        public string Msg { get; private set; }
        public string ReceiveMessage { get; private set; }

        public NucleinRemoteControl()
        {
            socket = new SocketCient();
            AddAutoReset();
        }

        public NucleinRemoteControl(Action<string> traceLog)
        {
            TraceLog = traceLog;
            socket = new SocketCient(traceLog);
            AddAutoReset();
        }
        private void AddAutoReset()
        {
            CallBackEventDic = new Dictionary<string, AutoResetEvent>();
            CallBackEventDic.Add("Cmd", new AutoResetEvent(false)); 
            CallBackEventDic.Add("RunProtocol", new AutoResetEvent(false));
        }

 
        private string mMsg = string.Empty;
        private void  CallBack(string msg, AutoResetEvent callBackEvent)
        {
            lock (lockParse)
            {
                ReceiveMessage=string.Empty;
 
                ActionDone.Reset();
                ReceiveMessage = msg;
                callBackEvent.Set();
                ActionDone.WaitOne(2000);
            }
        }
 
        public bool RunCommand(string cmd, string respone)
        {
            lock (lockCmd)
            {
                ReceiveMessage = string.Empty;

                bool res = false;
                var callEvent = CallBackEventDic["Cmd"];
                callEvent.Reset();

                socket.Send(cmd, CallBack, callEvent);

                 if ( !string.IsNullOrEmpty(respone) && callEvent.WaitOne()) 
                { 
                    ActionDone.Set();
                    if ( !ReceiveMessage .Contains(respone))  //ReceiveMessage != respone
                    {
                        Msg = $"核酸提取仪命令执行失败，命令={cmd}, 返回值={ReceiveMessage}";
                        res = false; 
                    }
                    else
                    {
                        Msg = $"核酸提取仪命令执行成功，命令={cmd}, 返回值={ReceiveMessage}";
                        res = true; 
                    } 
                    TraceLog?.Invoke(Msg);
                }
                return res;
            } 
        }

         
        public bool GetConnectStatus()
        {
            return socket.Connected;
        }
    
        public void Shutdown()
        {
            socket.Close();
        }
   
        public async Task<bool> ConnectAsync(string ip, int port)
        {
            return await socket.ConnectService(ip,port);
        }

      
    }
}
