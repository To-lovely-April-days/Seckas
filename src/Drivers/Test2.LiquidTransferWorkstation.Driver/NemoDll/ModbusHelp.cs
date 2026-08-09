using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SCLA.ThirdParty.Shaker
{
    public sealed class ModbusHelp
    {
        #region 单例
        private static readonly ModbusHelp modbus = new ModbusHelp();

        /// <summary>
        /// 显式的静态构造函数用来告诉C#编译器在其内容实例化之前不要标记其类型
        /// </summary>
        static ModbusHelp() { }

        private ModbusHelp() { }

        public static ModbusHelp Modbus
        {
            get
            {
                return modbus;
            }
        }
        #endregion
        private static readonly object lockTemp = new object();
        private SerialPort ComDevice = new SerialPort();

        public byte[] Read0x03(int deviceID, int startingAddress, int leightByWord)
        {
            byte deviceIDTemp = Convert.ToByte(deviceID);
            byte[] addressTemp = BitConverter.GetBytes(startingAddress);
            byte[] leightByWordTemp = BitConverter.GetBytes(leightByWord);
            byte[] data = { deviceIDTemp, 0x03, addressTemp[1], addressTemp[0], leightByWordTemp[1], leightByWordTemp[0] };
            data = data.Concat(ToMsbLsb(data)).ToArray();

            byte[] resultAll = Send(data).ToArray();
            byte[] resultSkip = resultAll.Skip(5).ToArray();
            byte[] resultTake = resultSkip.Take(resultSkip.Length - 2).ToArray();
            return resultTake;
        }
        public bool Write0x10(int deviceID, int startingAddress, byte[] values)
        {
            byte deviceIDTemp = Convert.ToByte(deviceID);
            byte[] addressTemp = BitConverter.GetBytes(startingAddress);
            byte[] LengthByWord = BitConverter.GetBytes(values.Length / 2 + values.Length % 2);
            byte LengthByByte = Convert.ToByte(values.Length + values.Length % 2);
            byte[] data = { deviceIDTemp, 0x10, addressTemp[1], addressTemp[0], LengthByWord[1], LengthByWord[0], LengthByByte };
            data = data.Concat(values).ToArray();
            data = data.Concat(ToMsbLsb(data)).ToArray();

            byte[] sendResult = Send(data);

            bool isResult = true;
            for (int i = 0; i < 6; i++)
            {
                if (data[i] != sendResult[i])
                {
                    isResult = false;
                }
            }
            return isResult;
        }

        private AutoResetEvent SendReset = new AutoResetEvent(false);
        private byte[] Send(byte[] data)
        {
            lock (lockTemp)
            {
                if (!ComDevice.IsOpen)
                {
                    Open();
                }
                try
                {
                    Utils.WriteInfoLog("ModbusHelp Send");
                    SendReset.Reset();
                    //将消息传递给串口
                    ComDevice.Write(data, 0, data.Length);
                    if (!SendReset.WaitOne(500))
                    {
                        return null;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            return ReadData;
        }
        private byte[] ReadData { get; set; }
        private void ComDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (ComDevice.BytesToRead > 0)
            {
                Utils.WriteInfoLog("ModbusHelp ComDataReceived");
                //开辟接收缓冲区
                ReadData = new byte[ComDevice.BytesToRead];
                //从串口读取数据
                ComDevice.Read(ReadData, 0, ReadData.Length);
                SendReset.Set();
            }
        }


        public void Open()
        {
            lock (lockTemp)
            {
                if (ComDevice.IsOpen == false)
                {
                    //设置串口相关属性
                    ComDevice.PortName = "COM1";
                    ComDevice.BaudRate = 19200;
                    ComDevice.Parity = Parity.None;
                    ComDevice.DataBits = 8;
                    ComDevice.StopBits = StopBits.One;
                    ComDevice.WriteTimeout = 500;
                    ComDevice.ReadTimeout = 500;
                    //接收到信息时回调
                    ComDevice.DataReceived += new SerialDataReceivedEventHandler(ComDataReceived);
                    try
                    {
                        //开启串口
                        ComDevice.Open();
                        Utils.WriteInfoLog("ModbusHelp open");

                    }
                    catch (Exception ex)
                    {
                        return;
                    }
                }
            }
        }
        public void Close()
        {
            lock (lockTemp)
            {
                if (ComDevice.IsOpen == true)
                {
                    try
                    {
                        //关闭串口
                        ComDevice.Close();
                        Utils.WriteInfoLog("ModbusHelp close");
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
        }

        #region 布尔数组转换成字节数组

        private byte[] BoolArrayToByteArray(bool[] val)
        {
            if (val == null && val.Length == 0) return null;

            int iByteArrLen = 0;

            if (val.Length % 8 == 0)
            {
                iByteArrLen = val.Length / 8;
            }
            else
            {
                iByteArrLen = val.Length / 8 + 1;
            }

            byte[] result = new byte[iByteArrLen];

            //遍历每个字节
            for (int i = 0; i < iByteArrLen; i++)
            {
                int total = val.Length < 8 * (i + 1) ? val.Length - 8 * i : 8;

                //遍历当前字节的每个位赋值
                for (int j = 0; j < total; j++)
                {
                    result[i] = SetbitValue(result[i], j + 1, val[8 * i + j]);
                }
            }
            return result;
        }

        #endregion

        #region 字节某个位赋值

        private byte SetbitValue(byte data, int index, bool val)
        {
            if (index > 8 || index < 1)
                return 0;
            int v = index < 2 ? index : (2 << (index - 2));
            return val ? (byte)(data | v) : (byte)(data & ~v);
        }

        #endregion

        #region 16位类型转换成字节数组

        private byte[] GetByteArrayFrom16Bit(short SetValue)
        {
            byte[] ResTemp = BitConverter.GetBytes(SetValue);
            byte[] Res = new byte[2];

            switch (this.DataFormat)
            {
                case DataFormat.ABCD:
                case DataFormat.CDAB:
                    Res[0] = ResTemp[1];
                    Res[1] = ResTemp[0];
                    break;
                case DataFormat.BADC:
                case DataFormat.DCBA:
                    Res = ResTemp;
                    break;
                default:
                    break;
            }
            return Res;
        }

        private byte[] GetByteArrayFrom16Bit(ushort SetValue)
        {
            byte[] ResTemp = BitConverter.GetBytes(SetValue);
            byte[] Res = new byte[2];

            switch (this.DataFormat)
            {
                case DataFormat.ABCD:
                case DataFormat.CDAB:
                    Res[0] = ResTemp[1];
                    Res[1] = ResTemp[0];
                    break;
                case DataFormat.BADC:
                case DataFormat.DCBA:
                    Res = ResTemp;
                    break;
                default:
                    break;
            }
            return Res;
        }

        #endregion

        #region 32位类型转换成字节数组

        private byte[] GetByteArrayFrom32Bit(float SetValue)
        {
            byte[] ResTemp = BitConverter.GetBytes(SetValue);

            byte[] Res = new byte[4];

            switch (this.DataFormat)
            {
                case DataFormat.ABCD:
                    Res[0] = ResTemp[3];
                    Res[1] = ResTemp[2];
                    Res[2] = ResTemp[1];
                    Res[3] = ResTemp[0];
                    break;
                case DataFormat.CDAB:
                    Res[0] = ResTemp[1];
                    Res[1] = ResTemp[0];
                    Res[2] = ResTemp[3];
                    Res[3] = ResTemp[2];
                    break;
                case DataFormat.BADC:
                    Res[0] = ResTemp[2];
                    Res[1] = ResTemp[3];
                    Res[2] = ResTemp[0];
                    Res[3] = ResTemp[1];
                    break;
                case DataFormat.DCBA:
                    Res = ResTemp;
                    break;
            }
            return Res;
        }

        private byte[] GetByteArrayFrom32Bit(int SetValue)
        {
            byte[] ResTemp = BitConverter.GetBytes(SetValue);

            byte[] Res = new byte[4];

            switch (this.DataFormat)
            {
                case DataFormat.ABCD:
                    Res[0] = ResTemp[3];
                    Res[1] = ResTemp[2];
                    Res[2] = ResTemp[1];
                    Res[3] = ResTemp[0];
                    break;
                case DataFormat.CDAB:
                    Res[0] = ResTemp[1];
                    Res[1] = ResTemp[0];
                    Res[2] = ResTemp[3];
                    Res[3] = ResTemp[2];
                    break;
                case DataFormat.BADC:
                    Res[0] = ResTemp[2];
                    Res[1] = ResTemp[3];
                    Res[2] = ResTemp[0];
                    Res[3] = ResTemp[1];
                    break;
                case DataFormat.DCBA:
                    Res = ResTemp;
                    break;
            }
            return Res;
        }

        private byte[] GetByteArrayFrom32Bit(uint SetValue)
        {
            byte[] ResTemp = BitConverter.GetBytes(SetValue);

            byte[] Res = new byte[4];

            switch (this.DataFormat)
            {
                case DataFormat.ABCD:
                    Res[0] = ResTemp[3];
                    Res[1] = ResTemp[2];
                    Res[2] = ResTemp[1];
                    Res[3] = ResTemp[0];
                    break;
                case DataFormat.CDAB:
                    Res[0] = ResTemp[1];
                    Res[1] = ResTemp[0];
                    Res[2] = ResTemp[3];
                    Res[3] = ResTemp[2];
                    break;
                case DataFormat.BADC:
                    Res[0] = ResTemp[2];
                    Res[1] = ResTemp[3];
                    Res[2] = ResTemp[0];
                    Res[3] = ResTemp[1];
                    break;
                case DataFormat.DCBA:
                    Res = ResTemp;
                    break;
            }
            return Res;
        }


        #endregion

        /// <summary>
        /// CRC16_Modbus效验
        /// </summary>
        /// <param name="byteData">要进行计算的字节数组</param>
        /// <returns>计算后的数组</returns>
        public static byte[] ToModbus(byte[] byteData)
        {
            byte[] CRC = new byte[2];

            UInt16 wCrc = 0xFFFF;
            for (int i = 0; i < byteData.Length; i++)
            {
                wCrc ^= Convert.ToUInt16(byteData[i]);
                for (int j = 0; j < 8; j++)
                {
                    if ((wCrc & 0x0001) == 1)
                    {
                        wCrc >>= 1;
                        wCrc ^= 0xA001;//异或多项式
                    }
                    else
                    {
                        wCrc >>= 1;
                    }
                }
            }

            CRC[1] = (byte)((wCrc & 0xFF00) >> 8);//高位在后
            CRC[0] = (byte)(wCrc & 0x00FF);       //低位在前
            return CRC;
        }
        /// <summary>
        /// CRC16_LSB-MSB效验
        /// </summary>
        /// <param name="byteData">要进行计算的字节数组</param>
        /// <returns>计算后的数组</returns>
        public static byte[] ToMsbLsb(byte[] byteData)
        {
            byte[] CRC = new byte[2];
            byte[] crcSwtich = new byte[2];
            CRC = ToModbus(byteData);

            crcSwtich[0] = CRC[1]; //高位在后
            crcSwtich[1] = CRC[0]; //低位在前

            return crcSwtich;
        }
    }
}
