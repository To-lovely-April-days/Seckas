using System;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading.Tasks;
using BioHandlerControl.Modle;
using System.Threading; 
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BioHandlerControl
{
    public class SocketCient
    {
        private Action<string> TraceLog;
      
      
        public SocketCient(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        }

        public SocketCient()
        {

        }
        Socket Client { get; set; }
        public bool Connected
        {
            get { return Client != null && Client.Connected; }
            //get { return Client?.Connected ?? false; }
        }

        private CancellationTokenSource RecevieToken { get; set; }
        /// <summary>
        /// 连接服务器
        /// </summary>
        public async Task<bool> ConnectService()
        {
            if (!Connected)
            {
                //创建一个客户端
                Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                //获取文本框中的IP地址
                IPAddress address = IPAddress.Parse("192.168.1.101");

                //将获取的IP地址和端口号绑定在网络节点上
                IPEndPoint point = new IPEndPoint(address, 5566);

                try
                {
                    //连接（绑定）服务器
                    await Client.ConnectAsync(point);

                    RecevieToken = new CancellationTokenSource();
                    RecevieToken.Token.Register(() =>
                    {
                        Client.Shutdown(SocketShutdown.Both);
                        Client.Close();
                        Client.Dispose();
                    });
                    //创建一个线程，接收服务器信息
                    Task.Run(RecevieMsg, RecevieToken.Token);
                    Task.Run(SpliteMsg, RecevieToken.Token);
                    return true;
                }
                catch (Exception ex)
                {
                    RecevieToken?.Cancel();
                    return false;
                }
            }
            else
            {
                return true;
            }
        }

        private void SpliteMsg()
        {
            //持续监听服务端发来的消息
            while (true)
            {
                if (RecevieStrings.Count > 0)
                {
                    try
                    {
                        string[] sArray = RecevieStrings[0].Split(new string[] { "\r\n" }, StringSplitOptions.None);
                        for (int i = 0; i < sArray.Length; i++)
                        {
                          //  TraceLog?.Invoke($"接收数据处理2:{sArray[i]}");
                            if (String.IsNullOrWhiteSpace(sArray[i]))
                            {
                                break;
                            }
                            SendCallBack?.Invoke(sArray[i]);
                            Thread.Sleep(1);
                        }
                        Thread.Sleep(1); 


                        RecevieStrings.RemoveAt(0);
                    }
                    catch (Exception ex)
                    {
                        TraceLog?.Invoke($"接收数据处理:{ex.Message}-{ex.StackTrace}");
                    }
                    RecevieStrings.RemoveAt(0);
                }
                Thread.Sleep(1);
            }
        }

        public void Close()
        {
            RecevieToken?.Cancel();
        }
        public Action<string> SendCallBack { get; set; }

        private List<string> RecevieStrings = new List<string>();
        /// <summary>
        /// 接收服务器消息
        /// </summary>
        public void RecevieMsg()
        {
            //持续监听服务端发来的消息
            while (RecevieToken?.IsCancellationRequested == false && Connected)
            {
                try
                {
                    //定义一个1M的内存缓冲区，用于临时性存储接收到的消息
                    byte[] arrRecvmsg = new byte[1024 * 1024];

                    //将客户端套接字接收到的数据存入内存缓冲区，并获取长度
                    int length = Client.Receive(arrRecvmsg);

                    if (length > 0)
                    {
                        //将套接字获取到的字符数组转换为人可以看懂的字符串
                        var str = Encoding.UTF8.GetString(arrRecvmsg, 0, length);
                        if (!String.IsNullOrWhiteSpace(str))
                        { 
                            RecevieStrings.Add(str);
                        }
                       // TraceLog?.Invoke($"接收到的数据:{str}");
                        ////处理信息
                        //SendCallBack?.Invoke(strRevMsg);
                        //SendCallBack = null;
                    }
                }
                catch (Exception ex)
                {
                    RecevieToken?.Cancel();
                }
                Thread.Sleep(1);
            }
        }
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Send(string sendMsg, Action<string> sendCallBack)
        {
            TraceLog?.Invoke($"发送的数据:{sendMsg}");
            if (!Connected)
            {
                return;
            }
            if (sendMsg != string.Empty)
            {
                sendMsg = sendMsg + "\r\n";
                //将输入的内容字符串转换为机器可以识别的字节数组   
                byte[] arrClientSendMsg = Encoding.UTF8.GetBytes(sendMsg);
                try
                {
                    if (null != sendCallBack)
                    {
                        SendCallBack = sendCallBack;
                    }
                    //调用客户端套接字发送字节数组   
                    Client.Send(arrClientSendMsg);
                }
                catch (Exception)
                {
                    RecevieToken?.Cancel();
                }
            }
        }
    }
}