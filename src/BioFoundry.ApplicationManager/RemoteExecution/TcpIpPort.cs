using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BioFoundry.Controls.Languages;

namespace BioFoundry.ApplicationManager.RemoteExecution
{
    public class TcpIpPort
    {
        public string EndOfMessage { get; set; }

        public string HostName { get; set; }

        public int Port { get; set; }

        public string MessageTerminator { get; set; }

        public bool HasBeenInitialized { get; private set; }


        public TimeSpan ReadTimeout
        {
            get
            {
                return TimeSpan.FromMilliseconds((double)this.TcpClient.ReceiveTimeout);
            }
            set
            {
                this.TcpClient.ReceiveTimeout = (int)value.TotalMilliseconds;
            }
        }

        public string Log
        {
            get
            {
                return this.LogPrivate;
            }
            set
            {
                if (this.LogPrivate != value)
                {
                    this.LogPrivate = value;
                    this.OnLogChanged();
                }
            }
        }

        public event EventHandler LogChanged;

        public void Initialize(string localEndPoint)
        {
            this.HasBeenInitialized = true;
            this.Connect(localEndPoint);
        }

        public void Initialize()
        {
            this.HasBeenInitialized = true;
            this.Connect();
        }

        public void ClearLog()
        {
            this.Log = string.Empty;
        }

        private void Connect()
        {
            this.Connect(string.Empty);
        }

        private void Connect(string localEndpoint)
        {
            if (!this.HasBeenInitialized)
            {
                throw new InvalidOperationException("Port must be initialize before calling Connect.");
            }
            if (string.IsNullOrEmpty(this.HostName))
            {
                throw new ArgumentException("HostName can not be null or empty.");
            }
            if (!string.IsNullOrEmpty(localEndpoint))
            {
                IPEndPoint localEP = new IPEndPoint(IPAddress.Parse(localEndpoint), 0);
                this.TcpClient = new TcpClient(localEP);
            }
            else
            {
                this.TcpClient = new TcpClient();
            }
            this.TcpClient.Connect(this.HostName, this.Port);
            this.TcpClient.ReceiveTimeout = 45000;
            this.TcpClient.SendTimeout = 10000;
        }

        public void Close()
        {
            if (this.TcpClient != null && this.TcpClient.Connected)
            {
                try
                {
                    this.TcpClient.Client.Shutdown(SocketShutdown.Both);
                }
                catch (Exception ex)
                {
                    this.Log = this.Log + LanguageManager.Instance.GetLangValue("Error during shutdown")+" - " + ex.Message;
                }
            }
        }

        public string Write(string message)
        {
            if (!string.IsNullOrEmpty(this.EndOfMessage))
            {
                message += this.EndOfMessage;
            }
            if (!this.HasBeenInitialized || this.TcpClient == null)
            {
                throw new InvalidOperationException("TCP Client has not been initialized.");
            }
            if (!this.TcpClient.Connected)
            {
                this.Connect();
            }
            this.Log = this.Log + "Send:" + message + Environment.NewLine;
            byte[] bytes = Encoding.ASCII.GetBytes(message);
            this.TcpClient.Client.Send(bytes);
            byte[] array = new byte[this.TcpClient.Client.ReceiveBufferSize];
            string text = string.Empty;
            string result;
            try
            {
                int count = this.TcpClient.Client.Receive(array);
                text = Encoding.ASCII.GetString(array, 0, count);
                while (!string.IsNullOrEmpty(this.EndOfMessage) && !text.EndsWith(this.EndOfMessage))
                {
                    this.Log = this.Log + "waiting for end of message" + Environment.NewLine;
                    array = new byte[this.TcpClient.Client.ReceiveBufferSize];
                    count = this.TcpClient.Client.Receive(array);
                    text += Encoding.ASCII.GetString(array, 0, count);
                }
                this.Log = this.Log + "Response:" + text + Environment.NewLine;
                if (!string.IsNullOrEmpty(this.EndOfMessage) && text.EndsWith(this.EndOfMessage))
                {
                    text = text.Substring(0, text.Length - this.EndOfMessage.Length);
                }
                result = text;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("No TCP/IP response from") + message + LanguageManager.Instance.GetLangValue("message. Error message:") + ex.Message, ex);
            }
            return result;
        }

        public byte[] WriteGetBytes(string message)
        {
            if (!this.HasBeenInitialized || this.TcpClient == null)
            {
                throw new InvalidOperationException("TCP Client has not been initialized.");
            }
            if (!this.TcpClient.Connected)
            {
                this.Connect();
            }
            this.Log = this.Log + "Send:" + message + Environment.NewLine;
            byte[] bytes = Encoding.ASCII.GetBytes(message);
            this.TcpClient.Client.Send(bytes);
            byte[] array = new byte[this.TcpClient.Client.ReceiveBufferSize];
            string str = string.Empty;
            byte[] result;
            try
            {
                int num = this.TcpClient.Client.Receive(array);
                str = Encoding.ASCII.GetString(array, 0, num);
                this.Log = this.Log + "Response:" + str + Environment.NewLine;
                byte[] array2 = new byte[num];
                Array.Copy(array, array2, num);
                result = array2;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(LanguageManager.Instance.GetLangValue("No TCP/IP response from") + message + LanguageManager.Instance.GetLangValue("message. Error message:") + ex.Message, ex);
            }
            return result;
        }

        public char GetNextCharacter(TimeSpan timeout)
        {
            this.TcpClient.Client.ReceiveTimeout = (int)timeout.TotalMilliseconds;
            byte[] array = new byte[1];
            this.TcpClient.Client.Receive(array, 1, SocketFlags.None);
            return (char)array[0];
        }

        public bool DataAvailable()
        {
            return this.TcpClient.Client.Available > 0;
        }

        public void WriteNoResponse(string message)
        {
            if (!this.HasBeenInitialized || this.TcpClient == null)
            {
                throw new InvalidOperationException("TCP Client has not been initialized.");
            }
            if (!this.TcpClient.Connected)
            {
                this.Connect();
            }
            this.Log = this.Log + "Send:" + message + Environment.NewLine;
            byte[] bytes = Encoding.ASCII.GetBytes(message);
            this.TcpClient.Client.Send(bytes);
        }

        public void Dispose()
        {
            this.Close();
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(this.HostName) && this.Port > 0;
        }

        protected virtual void OnLogChanged()
        {
            if (this.LogChanged != null)
            {
                this.LogChanged(this, EventArgs.Empty);
            }
        }

        private TcpClient TcpClient;

        private string LogPrivate;
    }
}
