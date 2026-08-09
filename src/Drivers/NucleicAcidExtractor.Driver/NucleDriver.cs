using BioFoundry.ApplicationManager.Messages;
using NPOI.HPSF;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Primitives;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace NucleicAcidExtractor.Driver
{
    public class NucleDriver
    {
        public AutoResetEvent autoevent = new AutoResetEvent(false);

        public Socket _socket;

        public string Message { get; set; } = "123";

        /// <summary>
        /// 连接socket
        /// </summary>
        public bool Conect(string ip,string port)
        {

            //连接服务器,绑定IP 与 端口
            IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Parse(ip), int.Parse(port));

            //创建Socket对象
            if (_socket == null)
            {
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                _socket = socket;
            }

            if (!_socket.Connected)
            {
                try
                {
                    _socket.Connect(iPEndPoint);
                    MessageBox.Show("连接成功");
                }
                catch (Exception)
                {
                    MessageBox.Show("连接失败，请重新连接!", "提示");
                    return false;
                }
            }

            //接收消息
            ThreadPool.QueueUserWorkItem(new WaitCallback(ReceiveServerMsg), _socket);
            return true;
        }

        /// <summary>
        /// 不断接收客户端信息子线程方法
        /// </summary>
        /// <param name="obj"></param>
        public void ReceiveServerMsg(object obj)
        {
            var proxSocket = obj as Socket;
            //创建缓存内存，存储接收的信息   ,不能放到while中，这块内存可以循环利用
            byte[] data = new byte[1020 * 1024];

            while (true)
            {
                int len;
                try
                {
                    //接收消息,返回字节长度
                    len = proxSocket.Receive(data, 0, data.Length, SocketFlags.None);
                }
                catch (Exception ex)
                {
                    //关闭Socket
                    //异常退出
                    try
                    {
                        ServerExit(string.Format("服务端：{0}非正常退出", proxSocket.RemoteEndPoint.ToString()), proxSocket);
                    }
                    catch (Exception)
                    {

                    }
                    return;//让方法结束，终结当前客户端数据的异步线程，方法退出，即线程结束
                }

                if (len <= 0)//判断接收的字节数
                {
                    //关闭Socket
                    //小于0表示正常退出
                    try
                    {
                        ServerExit(string.Format("服务端：{0}正常退出", proxSocket.RemoteEndPoint.ToString()), proxSocket);
                    }
                    catch (Exception)
                    {

                    }
                    return;//让方法结束，终结当前客户端数据的异步线程，方法退出，即线程结束
                }

                //将消息显示到TxtLog
                string msgStr = Encoding.Default.GetString(data, 0, len);

                //拼接字符串
                //AppendTxtLogText(string.Format("接收到服务端：{0}的消息：{1}", proxSocket.RemoteEndPoint.ToString(), msgStr));
                AppendTxtLogText(msgStr);

            }
        }


        /// <summary>
        /// 客户端退出调用
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="proxSocket"></param>
        public void ServerExit(string msg, Socket proxSocket)
        {
            AppendTxtLogText(msg);
            try
            {
                if (proxSocket.Connected)//如果是连接状态
                {
                    proxSocket.Shutdown(SocketShutdown.Both);//关闭连接
                    proxSocket.Close(100);//100秒超时间
                }
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 断开socket连接
        /// </summary>
        public void Disconnect()
        {
            if (_socket.Connected)
            {
                _socket.Disconnect(true);
            }
        }

        /// <summary>
        /// 发送命令
        /// </summary>
        /// <param name="message"></param>
        public void Send(string message)
        {
            byte[] data = Encoding.Default.GetBytes(message);

            //发送消息,指定套接字的发送行为
            _socket.Send(data, 0, data.Length, SocketFlags.None);
        }

        /// <summary>
        /// 获取socket连接状态
        /// </summary>
        /// <returns></returns>
        public bool GetState()
        {
            return _socket.Connected;
        }

        private  void AppendTxtLogText(string str)
        {
            //if (!(Message.Dispatcher.CheckAccess()))// 判断跨线程访问
            //{
            //    //异步方法
            //    this.Dispatcher.BeginInvoke(new Action<string>(x =>
            //    {
            //        this.txtLog.Text = string.Format("{0}\r\n{1}", str, txtLog.Text);
            //    }), str);
            //}
            //else
            //{
            //    this.txtLog.Text = string.Format("{0}\r\n{1}", str, txtLog.Text);
            //}

            //await Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            //{
            //    Message = str;
            //}));
            //autoevent.Set();
            Message = str;
            autoevent.Set();
        }

        public void WaitRecive()
        {
           autoevent.WaitOne();
        }

        //public void Sleep(int second)
        //{
        //    System.Threading.Thread.Sleep(second);
        //}
    }
}
