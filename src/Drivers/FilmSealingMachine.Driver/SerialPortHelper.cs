using DocumentFormat.OpenXml.ExtendedProperties;
using System;
using System.IO.Ports;
using System.Linq;
using System.Windows;
using Application = System.Windows.Application;

namespace FilmSealingMachine.Driver
{
    /// <summary>
    /// 串口通讯类
    /// </summary>
    public class SerialPortHelper
    {
        public System.IO.Ports.SerialPort _serialPort = new System.IO.Ports.SerialPort();

        public SerialPortHelper(string PortName, int BaudRate, int DataBits)
        {
            _serialPort.PortName = PortName;//串口号
            _serialPort.BaudRate = BaudRate;//波特率
            _serialPort.DataBits = DataBits;//数据位
            _serialPort.StopBits = StopBits.One;//停止位
            _serialPort.Parity = Parity.None;//校验位
        }

        /// <summary>
        /// 串口是否处于打开状态
        /// </summary>
        /// <returns></returns>
        public bool IsOpen
        {
            get { return _serialPort != null && _serialPort.IsOpen; }
        }

        /// <summary>
        /// 打开串口
        /// </summary>
        /// <returns></returns>
        public bool Open()
        {
            try
            {
                if (_serialPort == null) return this.IsOpen;
                if (_serialPort.IsOpen) this.Close();
                _serialPort.Open();
            }
            catch (Exception ex)
            {
                _serialPort.Close();
            }
            return this.IsOpen;
        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Close()
        {
            if (this.IsOpen) _serialPort.Close();
        }

        /// <summary>
        /// 向串口内写入数据
        /// </summary>
        /// <param name="send"></param>
        /// <param name="offset"></param>
        /// <param name="count"></param>
        public void Write(byte[] send, int offset, int count)
        {
            if (this.IsOpen)
            {
                _serialPort.Write(send, offset, count);
            }
        }

        /// <summary>
        /// 取得计算机中的串行端口
        /// </summary>
        /// <returns></returns>
        //public string[] GetPortNames()
        //{
        //    return this.GetPortNames();
        //}

        public int BytesToRead
        {
            get
            {
                return _serialPort.BytesToRead;
            }
        }

        public SerialDataReceivedEventHandler SerialDataReceived { get; set; }

        public void Dispose()
        {
            if (this._serialPort == null) return;
            if (this._serialPort.IsOpen) this.Close();
            this._serialPort.Dispose();
            this._serialPort = null;
        }

        public string DataReceivedHandler()
        {
            int len = BytesToRead;
            byte[] buffer = new byte[len];
            _serialPort.Read(buffer, 0, len);

            string strData = string.Join(" ", BitConverter.ToString(buffer, 0, len).Split('-').ToArray());

            //Application.Current.Dispatcher.Invoke(() =>
            //{
            //    SerialDataReceived +=new SerialDataReceivedEventHandler(strData);
            return strData;
            //});
        }
    }
}
