using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BioFoundry.Remote
{
    public class Server : IDisposable
    {
        private TcpListener Listener;

        private Func<string, string> MessageProcessor;

        private bool Close;

        public string EndOfMessage;

        public Action<string> Log { get; set; }

        public Server(IPAddress address, int port, Func<string, string> messageProcessor)
            : this(address, port, messageProcessor, null)
        {
        }

        public Server(IPAddress address, int port, Func<string, string> messageProcessor, Action<string> log)
        {
            Log = log;
            MessageProcessor = messageProcessor;
            Listener = new TcpListener(address, port);
            new Thread(ListenForClients).Start();
        }

        private void ListenForClients()
        {
            try
            {
                Close = false;
                Listener.Start();
                while (!Close)
                {
                    if (Listener.Pending())
                    {
                        TcpClient parameter = Listener.AcceptTcpClient();
                        new Thread(HandleClientCommunication).Start(parameter);
                    }

                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                if (Log != null)
                {
                    Log(ex.Message);
                    return;
                }

                throw ex;
            }
        }

        private void HandleClientCommunication(object client)
        {
            TcpClient tcpClient = (TcpClient)client;
            NetworkStream stream = tcpClient.GetStream();
            byte[] array = new byte[tcpClient.Client.ReceiveBufferSize];
            ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
            while (!Close)
            {
                int num = 0;
                string empty = string.Empty;
                try
                {
                    num = stream.Read(array, 0, tcpClient.Client.ReceiveBufferSize);
                    empty = aSCIIEncoding.GetString(array, 0, num);
                    while (!string.IsNullOrEmpty(EndOfMessage) && !empty.EndsWith(EndOfMessage) && !Close)
                    {
                       if(Log !=null) Log("Wating for end of message...");
                        num = stream.Read(array, 0, tcpClient.Client.ReceiveBufferSize);
                        empty += aSCIIEncoding.GetString(array, 0, num);
                    }
                }
                catch
                {
                    break;
                }

                if (num == 0)
                {
                    break;
                }

                if (!string.IsNullOrEmpty(EndOfMessage) && empty.EndsWith(EndOfMessage))
                {
                    empty = empty.Substring(0, empty.Length - EndOfMessage.Length);
                }

                string text = MessageProcessor(empty);
                if (!string.IsNullOrEmpty(EndOfMessage))
                {
                    text += EndOfMessage;
                }

                byte[] bytes = aSCIIEncoding.GetBytes(text);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush();
            }

            tcpClient.Close();
        }

        public void Dispose()
        {
            Close = true;
            if (Listener != null)
            {
                try
                {
                    Listener.Stop();
                }
                catch (SocketException exception)
                { 
                }
            }
        }
    }
}
