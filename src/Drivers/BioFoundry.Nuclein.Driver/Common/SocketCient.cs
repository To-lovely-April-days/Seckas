using System;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading.Tasks; 
using System.Threading;  

namespace BioHandlerControl
{
    public class SocketCient
    {
        private Action<string> TraceLog;
        private AutoResetEvent mAutoResetEvent;
        private Socket Client ;
        private CancellationTokenSource RecevieToken;

        public bool Connected
        {
            get { return Client != null && Client.Connected; }
            //get { return Client?.Connected ?? false; }
        }
         

        public SocketCient(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        }

        public SocketCient()
        {

        }

        /// <summary>
        /// 连接服务器
        /// </summary>
        public async Task<bool> ConnectService(string ip,int port=888)
        {
            if (!Connected)
            {
                //创建一个客户端
                Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                //获取文本框中的IP地址
                IPAddress address = IPAddress.Parse(ip);

                //将获取的IP地址和端口号绑定在网络节点上
                IPEndPoint point = new IPEndPoint(address, port);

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
         

        public void Close()
        {
            RecevieToken?.Cancel();
        }
        public Action<string, AutoResetEvent> SendCallBack { get; set; }
         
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
                            SendCallBack?.Invoke(str, mAutoResetEvent);
                        } 
                      
                    }
                }
                catch (Exception ex)
                {
                    RecevieToken?.Cancel();
                    TraceLog?.Invoke($"接收数据处理:{ex.Message}-{ex.StackTrace}");
                }
                Thread.Sleep(1);
            }
        }
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Send(string sendMsg, Action<string, AutoResetEvent> sendCallBack, AutoResetEvent autoReset)
        {
            if (!Connected)
            {
                return;
            }
            if (sendMsg != string.Empty)
            {
                //将输入的内容字符串转换为机器可以识别的字节数组   
                byte[] arrClientSendMsg = Encoding.UTF8.GetBytes(sendMsg);
                try
                {
                    SendCallBack = sendCallBack;
                    mAutoResetEvent=autoReset;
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