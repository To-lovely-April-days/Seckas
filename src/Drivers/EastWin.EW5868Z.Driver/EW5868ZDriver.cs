using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace East.WinEW5868Z.Driver
{
    
    public class EW5868ZDriver
    {
        private SerialPort Sp1 = new SerialPort();
        private static readonly object obj = new object();
        private RemoveClass<byte[]> ReDatasbytes = new RemoveClass<byte[]>();
        private Action<string> TraceLog;//日志记录
        public void Log(string message)
        {
            if (this.TraceLog!=  null)
            {
                this.TraceLog(message);
            }
        }

        public delegate void Intervaldg();
        public  EW5868ZDriver(Action<string> traceLog)
        {
            this.TraceLog=traceLog;
        }
        public void SystemReset() 
        { 
            
        }
        public void Pause(bool isPaused)
        {

        }

        public Tuple<string, string, string, string> Connect(string Port)
        {
            if (Sp1==null)
            {
                Sp1=new SerialPort();
            }
            if (Sp1.IsOpen)
                Sp1.Close();
            Sp1.BaudRate = 115200;
            Sp1.PortName = Port;
            Sp1.DataBits = 8;
            Sp1.Parity = Parity.None;
            Sp1.StopBits = StopBits.One;
            Sp1.ReadTimeout = 3000;
            Sp1.DataReceived+=new SerialDataReceivedEventHandler(H_Decode_com_DataReceived);
            Sp1.Open();


            //从站地址
            byte slaveAddress = 1;
            //功能码
            byte functionCode = 2;

            //范围
            int Min = 0x0000;
            byte[] Mins = BitConverter.GetBytes((ushort)Min).Reverse().ToArray();
            int Max = 0x1400;
            byte[] Maxs = BitConverter.GetBytes((ushort)Max).Reverse().ToArray();
            //保持寄存器开始地址，16位寄存器需要把int转为ushort。因通信格式是高位在前，所以要Reverse()
            int start = 0x0000;
            byte[] Starts = BitConverter.GetBytes((ushort)start).Reverse().ToArray();
            //访问保存寄存器数量
            int number = 0x0900;
            byte[] Numbers = BitConverter.GetBytes((ushort)number).Reverse().ToArray();
            //Modbus功能码03通讯指令共8个字节
            byte[] command = new byte[8];
            command[0] = slaveAddress;
            command[1] = functionCode;
            Array.Copy(Mins, 0, command, 2, Mins.Length);
            Array.Copy(Maxs, 0, command, 3, Maxs.Length);
            Array.Copy(Starts, 0, command, 4, Starts.Length);
            Array.Copy(Numbers, 0, command, 5, Numbers.Length);
            //计算CRC值
            byte[] bdata = new byte[6];
            Array.Copy(command, 0, bdata, 0, bdata.Length);
            //CRC校验码，crc16[0]为高位，crc16[1]为低位，所以不用再Reverse()
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();

            //或者直接用截取一段byte[]的CRC16重载
            //byte[] crc16 = CRC16.CRCCalc(command, 0, 6);

            //将CRC校验码写入指令command
            Array.Copy(crc16, 0, command, 6, crc16.Length);

            Sp1.Write(command, 0, command.Length);

            //获取仪器的基本信息01 03 00 14
            DateTime dt_now = DateTime.Now;//获取当前时间
            while (dt_now.AddMinutes(1) > DateTime.Now)
            {
                lock (obj)
                {
                    foreach (byte[] b in ReDatasbytes)
                    {

                        if (b!=null&&b[0]==0x01&&b[1]==functionCode&&b[2]==0x00&&b[3]==0x14)
                        {
                            string snAscii = System.Text.ASCIIEncoding.ASCII.GetString(b, 4, 14);
                            var monitorVersions = b.Skip(16).Take(2).ToArray();
                            string monitorVersion = "V"+monitorVersions[0]+"."+monitorVersions[1];
                            this.Log("软件版本"+monitorVersion);
                            var softwareVersions = b.Skip(18).Take(2).ToArray();
                            string softwareVersion = "V"+softwareVersions[0]+"."+softwareVersions[1];
                            this.Log("硬件版本"+monitorVersion);
                            string operationalState = "未获取到"; //1运行2暂停3停止4故障
                            switch (b[21])
                            {
                                case 1:
                                    operationalState="运行";
                                    break;
                                case 2:
                                    operationalState="暂停";
                                    break;
                                case 3:
                                    operationalState="停止";
                                    break;
                                case 4:
                                    operationalState="故障";
                                    break;

                            }
                            this.Log("运行状态"+operationalState);
                            ReDatasbytes.Remove(b);
                            return Tuple.Create(snAscii, monitorVersion, softwareVersion, operationalState);
                        }
                    }
                }



            }
            return Tuple.Create(string.Empty, string.Empty, string.Empty, string.Empty);
            throw new Exception("连接超时");

        }

        public void Disconnect()
        {
            try
            {
                if (this.Sp1 != null)
                {
                    if (this.Sp1.IsOpen)
                    {
                        this.Sp1.DataReceived -= new SerialDataReceivedEventHandler(H_Decode_com_DataReceived);
                        this.Sp1.Close();
                    }

                    Sp1.Dispose();
                }
                Sp1 = null;
            }
            catch (Exception ex)
            {
                TraceLog("Error shutting down EW5868Z: " + ex.Message);
            }
        }


        public bool Run(string FilePath)
        {
            bool isComplete = false;
           
            try
            {
                if (SendRunCmd(FilePath))
                {

                    Thread.Sleep(3000);
                    while (!isComplete)
                    {
                        
                        var Result = GetRunData();
                        if (Result.Item9)
                        {
                            this.Log("Finished");
                            //StopRun();
                            isComplete=true;
                            break;
                        }



                    }

                    return isComplete;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                this.Log(ex.ToString());
                return false;
            }
          
        }

        public void StopRun()
        {

            byte[] bytesCommad = new byte[] { 0x01, 0x01, 0x00, 0x0A, 0x00, 0x01, 0x00, 0x02,0x00,0x00 };
            byte[] bdata = new byte[8];
            Array.Copy(bytesCommad, 0, bdata, 0, bdata.Length);
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
            Array.Copy(crc16, 0, bytesCommad, 8, crc16.Length);
            Sp1.Write(bytesCommad, 0, bytesCommad.Length);
            StringBuilder resultCmd = new StringBuilder();
            foreach (var one in bytesCommad)
            {
                resultCmd.Append(string.Format("{0:X2}", one));
                resultCmd.Append(" ");
            }
            string cmd = resultCmd.ToString().Trim();

            this.Log("停止命令"+cmd);
            DateTime dt_now = DateTime.Now;//获取当前时间

            while (dt_now.AddMinutes(1) > DateTime.Now)
            {
                lock (obj)
                {
                    foreach (byte[] item in ReDatasbytes)
                    {
                        if (item!=null&&item[0]==0x01
                            &&item[1]==0x01
                            &&item[2]==0x00
                            &&item[3]==0x0A)
                        {
                            var isOkArry = item.Skip(4).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(isOkArry);
                            int isOk = BitConverter.ToInt16(isOkArry, 0);
                            switch (isOk)
                            {
                                case 1:
                                    //成功
                                    this.Log("停止指令发送成功");
                                    break;
                                case 3:
                                    //功能错误
                                    this.Log("停止指令功能错误");
                                    break;
                                case 4:
                                    //寄存器地址越界
                                    this.Log("停止指令寄存器地址越界");
                                    break;
                            }
                            ReDatasbytes.Remove(item);
                            return;
                        }
                    }
                }

            }



        }

        public void Opencover()
        {
            byte[] bytesCommad = new byte[] { 0x01, 0x01, 0x00, 0x01, 0x00, 0x01, 0x00, 0x02, 0x00, 0x00 };
            byte[] bdata = new byte[8];
            Array.Copy(bytesCommad, 0, bdata, 0, bdata.Length);
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
            Array.Copy(crc16, 0, bytesCommad, 8, crc16.Length);
            Sp1.Write(bytesCommad, 0, bytesCommad.Length);
            StringBuilder resultCmd = new StringBuilder();
            foreach (var one in bytesCommad)
            {
                resultCmd.Append(string.Format("{0:X2}", one));
                resultCmd.Append(" ");
            }
            string cmd = resultCmd.ToString().Trim();

            this.Log("打开热盖命令"+cmd);
            DateTime dt_now = DateTime.Now;//获取当前时间

            while (dt_now.AddMinutes(1) > DateTime.Now)
            {
                lock (obj)
                {
                    foreach (byte[] item in ReDatasbytes)
                    {
                        if (item!=null&&item[0]==0x01
                            &&item[1]==0x01
                            &&item[2]==0x00
                            &&item[3]==0x01)
                        {
                            var isOkArry = item.Skip(4).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(isOkArry);
                            int isOk = BitConverter.ToInt16(isOkArry, 0);
                            switch (isOk)
                            {
                                case 1:
                                    //成功
                                    this.Log("开盖指令发送成功");
                                    break;
                                case 3:
                                    //功能错误
                                    this.Log("开盖指令功能错误");
                                    break;
                                case 4:
                                    //寄存器地址越界
                                    this.Log("开盖指令功寄存器地址越界");
                                    break;
                            }
                            ReDatasbytes.Remove(item);
                            return;
                        }
                    }
                }

            }



        }

        public void Closecover()
        {
            byte[] bytesCommad = new byte[] { 0x01, 0x01, 0x00, 0x01, 0x00, 0x01, 0x00, 0x01, 0x00, 0x00 };
            byte[] bdata = new byte[8];
            Array.Copy(bytesCommad, 0, bdata, 0, bdata.Length);
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
            Array.Copy(crc16, 0, bytesCommad, 8, crc16.Length);
            Sp1.Write(bytesCommad, 0, bytesCommad.Length);
            StringBuilder resultCmd = new StringBuilder();
            foreach (var one in bytesCommad)
            {
                resultCmd.Append(string.Format("{0:X2}", one));
                resultCmd.Append(" ");
            }
            string cmd = resultCmd.ToString().Trim();

            this.Log("关闭热盖命令"+cmd);
            DateTime dt_now = DateTime.Now;//获取当前时间

            while (dt_now.AddMinutes(1) > DateTime.Now)
            {
                lock (obj)
                {
                    foreach (byte[] item in ReDatasbytes)
                    {
                        if (item!=null&&item[0]==0x01
                            &&item[1]==0x01
                            &&item[2]==0x00
                            &&item[3]==0x01)
                        {
                            var isOkArry = item.Skip(4).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(isOkArry);
                            int isOk = BitConverter.ToInt16(isOkArry, 0);
                            switch (isOk)
                            {
                                case 1:
                                    //成功
                                   this.Log("关闭指令发送成功");
                                    break;
                                case 3:
                                    this.Log("关闭指令发功能错误");
                                    //功能错误
                                    break;
                                case 4:
                                    //寄存器地址越界
                                    this.Log("关闭指令寄存器地址越界");
                                    break;
                            }
                            ReDatasbytes.Remove(item);
                            return;
                        }
                    }
                }

            }
        }


        public Tuple<bool, int, string> InstrumentCheck()
        {
            byte[] bytesCommad = new byte[] { 0x01, 0x01, 0x00, 0x05, 0x01, 0x01, 0x01, 0x01,0x00,0x00 };
            byte[] bdata = new byte[8];
            Array.Copy(bytesCommad, 0, bdata, 0, bdata.Length);
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
            Array.Copy(crc16, 0, bytesCommad, 8, crc16.Length);
            Sp1.Write(bytesCommad, 0, bytesCommad.Length);
            StringBuilder resultCmd = new StringBuilder();
            foreach (var one in bytesCommad)
            {
                resultCmd.Append(string.Format("{0:X2}", one));
                resultCmd.Append(" ");
            }
            string cmd = resultCmd.ToString().Trim();

            this.Log("仪器自检命令"+cmd);
            DateTime dt_now = DateTime.Now;//获取当前时间

            while (dt_now.AddMinutes(10) > DateTime.Now)
            {
                lock (obj)
                {
                    foreach (byte[] item in ReDatasbytes)
                    {
                        if (item!=null&&item[0]==0x01
                            &&item[1]==0x01
                            &&item[2]==0x00
                            &&item[3]==0x05)
                        {
                            var isOkArry = item.Skip(4).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(isOkArry);
                            int vlue = BitConverter.ToInt16(isOkArry, 0);
                            bool isMalfunctions = false;//有故障
                            string strMalfunctionsInfo = "无";
                            if (vlue.Equals(0))
                            {
                                //无故障
                                isMalfunctions=true;

                            }
                            else
                            {
                                //取故障代码 计算一下数组的长度
                                var itemLength = item.Length;
                                var takeLength = itemLength-6-2;
                                var ErrorArry = item.Skip(6).Take(takeLength).ToArray();
                                if (BitConverter.IsLittleEndian)
                                    Array.Reverse(ErrorArry);
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x03, 0x02, 0x01 }))
                                {
                                    strMalfunctionsInfo="模块温度传感器错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x06, 0x05 })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x00, 0x06, 0x05 }))
                                {
                                    strMalfunctionsInfo="散热器温度传感器错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x08, 0x07 })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x00, 0x08, 0x07 }))
                                {
                                    strMalfunctionsInfo="热盖温度传感器错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0X00, 0x09 })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x00, 0x00, 0x09 }))
                                {
                                    strMalfunctionsInfo="通讯故障";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x0A })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x00, 0x00, 0x0A }))
                                {
                                    strMalfunctionsInfo="环境温度传感器错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x0D, 0x0C, 0x0B }))
                                {
                                    strMalfunctionsInfo="TE器件错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x0F })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x00, 0x00, 0x0F }))
                                {
                                    strMalfunctionsInfo="环境温度传感器过高错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x10 })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x00, 0x00, 0x00, 0x10 }))
                                {
                                    strMalfunctionsInfo="环境温度传感器过低错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x11, 0x12 })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x11, 0x12, 0x00, 0x00 }))
                                {
                                    strMalfunctionsInfo="热盖错误";
                                }
                                if (Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x14, 0x00 })||Enumerable.SequenceEqual(ErrorArry, new byte[] { 0x14, 0x00, 0x00, 0x00 }))
                                {
                                    strMalfunctionsInfo="模块被打开";
                                }
                                if (strMalfunctionsInfo.Equals("无"))
                                {
                                    byte[] bytes = new byte[4];
                                    Array.Copy(ErrorArry, 0, bytes, 0, ErrorArry.Length);
                                    strMalfunctionsInfo="ErrorCode:"+((int)bytes[0]).ToString()+"ErrorCode:"+((int)bytes[1]).ToString()+"ErrorCode:"+((int)bytes[2]).ToString()+"ErrorCode:"+((int)bytes[3]).ToString();
                                }
                                this.Log("故障信息"+strMalfunctionsInfo);
                                //判断故障信息
                            }
                            ReDatasbytes.Remove(item);
                            return Tuple.Create(isMalfunctions, vlue, strMalfunctionsInfo);
                        }

                    }
                }

            }

            return Tuple.Create(false, 0, "");
        }

        public Tuple<int, int, decimal> ParameterQury()
        {
            byte[] bytesCommad = new byte[] { 0x01, 0x02, 0x00, 0x3C, 0x00, 0x05, 0x00, 0x00 };
            byte[] bdata = new byte[6];
            Array.Copy(bytesCommad, 0, bdata, 0, bdata.Length);
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
            Array.Copy(crc16, 0, bytesCommad, 6, crc16.Length);
            Sp1.Write(bytesCommad, 0, bytesCommad.Length);
            StringBuilder resultCmd = new StringBuilder();
            foreach (var one in bytesCommad)
            {
                resultCmd.Append(string.Format("{0:X2}", one));
                resultCmd.Append(" ");
            }
            string cmd = resultCmd.ToString().Trim();

            this.Log("获取仪器详情命令"+cmd);
            DateTime dt_now = DateTime.Now;//获取当前时间

            while (dt_now.AddMinutes(1) > DateTime.Now)
            {
                lock (obj)
                {
                    foreach (byte[] item in ReDatasbytes)
                    {
                        if (item!=null&&item[0]==0x01
                            &&item[1]==0x02
                            &&item[2]==0x00
                            &&item[3]==0x3C)
                        {
                            var coolingpanelArry = item.Skip(4).Take(4).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(coolingpanelArry);
                            int coolingpanel = BitConverter.ToInt32(coolingpanelArry, 0);


                            var coolingpanelTiemArry = item.Skip(8).Take(4).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(coolingpanelTiemArry);
                            int coolingpanelTime = BitConverter.ToInt32(coolingpanelTiemArry, 0);

                            var exponentsArry = item.Skip(12).Take(2).ToArray();
                            string exponents = (int)exponentsArry[0]+"."+(int)exponentsArry[1];

                            ReDatasbytes.Remove(item);
                            return Tuple.Create(coolingpanel, coolingpanelTime, decimal.Parse(exponents));
                        }
                    }
                }

            }
            return Tuple.Create(0, 0, 0.0m);

        }

        private bool SendRunCmd(string FilePath)
        {

            Config? config = JsonSerializer.Deserialize<Config>(File.ReadAllText(FilePath));
            if (config!=null)
            {
                List<Config.ExpFile.ExpProgram.ProgramData.ProgramItem> programItems = new List<Config.ExpFile.ExpProgram.ProgramData.ProgramItem>();
                List<Config.ExpFile.ExpProgram.ProgramData.ProgramCycle> ProgramCycles = new List<Config.ExpFile.ExpProgram.ProgramData.ProgramCycle>();
                Config.ExpFile.ExpProgram.ProgramSetting setting = new Config.ExpFile.ExpProgram.ProgramSetting();
                foreach (var item in config.ExpFiles)
                {
                    programItems= item.expProgram.programData.programItems;
                    ProgramCycles=item.expProgram.programData.ProgramCycles;
                    setting=item.expProgram.setting;
                }
                //config.ExpFiles[0].ExpName.Length
                int ExpLength = config.ExpFiles[0].ExpName.Length;
                if ((ExpLength % 2) != 0)
                {
                    ExpLength=ExpLength+1;
                }
                int CommadLength = 10+(programItems.Count*8)+2+2+ExpLength+2;
                byte[] byteCommad = new byte[CommadLength];
                //从站地址
                byte slaveAddress = 1;
                //功能码
                byte functionCode = 1;
                byteCommad[0]=slaveAddress;
                byteCommad[1]=functionCode;

                //范围
                int Min = 0x0000;
                byte[] Mins = BitConverter.GetBytes((ushort)Min).Reverse().ToArray();
                int Max = 0x5000;
                byte[] Maxs = BitConverter.GetBytes((ushort)Max).Reverse().ToArray();
                Array.Copy(Mins, 0, byteCommad, 2, Mins.Length);
                Array.Copy(Maxs, 0, byteCommad, 3, Maxs.Length);
                //发送数据所占寄存器的数量
                int start = 0x0000;
                byte[] Starts = BitConverter.GetBytes((ushort)start).Reverse().ToArray();
                //访问保存寄存器数量
                int number = CommadLength/2-4;

                Array.Copy(Starts, 0, byteCommad, 4, Mins.Length);
                byteCommad[5]=(byte)number;
                //热盖温度（℃）以及试剂容量设置（ul，其中发送0代表block）
                decimal HeatedLidTemp = setting.HeatedLidTemp;
                //byte[] HeatedLidTemps = BitConverter.GetBytes((ushort)HeatedLidTemp).Reverse().ToArray();
                decimal Volume = setting.Volume;
                if (setting.Block)
                {
                    Volume=0;
                }
                byteCommad[6]=(byte)((int)HeatedLidTemp);
                //byte[] Volumes = BitConverter.GetBytes((ushort)Volume).Reverse().ToArray();
                //Array.Copy(HeatedLidTemps, 0, byteCommad, 6, HeatedLidTemps.Length);
                //Array.Copy(Volumes, 0, byteCommad, 7, Volumes.Length);
                byteCommad[7]=(byte)((int)Volume);
                //程序所占用的步骤数2个字节  //时间负数10 温度负数传01 
                int stepCount = programItems.Count;
                byte[] intBuff = BitConverter.GetBytes((ushort)stepCount).Reverse().ToArray();
                Array.Copy(intBuff, 0, byteCommad, 8, intBuff.Length);

                List<byte> frameBytes = new List<byte>();

                foreach (var item in programItems)
                {
                    //前两位为实际温度的10倍 小数点后一位 
                    int Temp = (int)item.Temp*10;
                    byte[] Temps = BitConverter.GetBytes((ushort)Temp).Reverse().ToArray();
                    frameBytes.AddRange(Temps);
                    //步骤时间两个字节 s
                    //判断是不是无穷大
                    if (item.IsMaxTime)
                    {
                        byte[] times = new byte[] { 0xff, 0xff };
                        frameBytes.AddRange(times);
                    }
                    else
                    {
                        int Time = item.Time;
                        byte[] Times = BitConverter.GetBytes((ushort)Time).Reverse().ToArray();
                        frameBytes.AddRange(Times);
                    }
                    //变温速率的10倍 1个字节
                    int RampRate = (int)item.RampRate*10;
                    byte[] RampRates = new byte[] { (byte)RampRate };
                    frameBytes.AddRange(RampRates);

                    byte[] bytesChages = new byte[3];
                    //温度和时间递变量的正负判断
                    if (item.TempChange!=Decimal.Zero&&item.TimeChange!=Decimal.Zero)
                    {
                        if (item.TempChange>0&&item.TimeChange>0)
                        {
                            bytesChages[0]=0x00;
                        }
                        if (item.TempChange<0&&item.TimeChange<0)
                        {
                            bytesChages[0]=0x11;
                        }
                        if (item.TempChange>0&&item.TimeChange<0)
                        {
                            bytesChages[0]=0x01;//01
                        }
                        if (item.TempChange<0&&item.TimeChange>0)
                        {
                            bytesChages[0]=0x10;//10
                        }
                        bytesChages[1]=(byte)((int)Math.Abs(item.TempChange*10));
                        bytesChages[2]=(byte)((int)Math.Abs(item.TimeChange));
                    }

                    if (item.TempChange==decimal.Zero||item.TimeChange==decimal.Zero)
                    {
                        if (item.TempChange!=Decimal.Zero&&item.TimeChange!=Decimal.Zero)
                        {
                            if (item.TempChange>0&&item.TimeChange>0)
                            {
                                bytesChages[0]=0x00;
                            }
                            if (item.TempChange<0&&item.TimeChange<0)
                            {
                                bytesChages[0]=0x11;
                            }
                            if (item.TempChange>0&&item.TimeChange<0)
                            {
                                bytesChages[0]=0x01;//01
                            }
                            if (item.TempChange<0&&item.TimeChange>0)
                            {
                                bytesChages[0]=0x10;//10
                            }
                            bytesChages[1]=(byte)((int)Math.Abs(item.TempChange*10));
                            bytesChages[2]=(byte)((int)Math.Abs(item.TimeChange));
                        }

                        if (item.TempChange==decimal.Zero)
                        {
                            if (item.TimeChange<0)
                            {
                                bytesChages[0]=0x11;

                            }
                            else
                            {
                                bytesChages[0]=0x10;
                            }

                            bytesChages[1]=(byte)((int)Math.Abs(item.TempChange*10));
                            bytesChages[2]=(byte)((int)Math.Abs(item.TimeChange));
                        }

                        if (item.TimeChange==decimal.Zero)
                        {
                            if (item.TempChange<0)
                            {
                                bytesChages[0]=0x11;
                            }
                            else
                            {
                                bytesChages[0]=0x01;
                            }
                            bytesChages[1]=(byte)((int)Math.Abs(item.TempChange*10));
                            bytesChages[2]=(byte)((int)Math.Abs(item.TimeChange));
                        }

                        if (item.TempChange==Decimal.Zero&&item.TimeChange==Decimal.Zero)
                        {
                            if (item.programType.Equals(1))
                            {
                                bytesChages[0]=0x00;
                            }
                            else
                            {
                                bytesChages[0]=0x11;
                            }
                            //都为零
                            bytesChages[1]=0x00;
                            bytesChages[2]=0x00;
                        }
                    }
                    frameBytes.AddRange(bytesChages);
                }
                byte[] transByte = frameBytes.ToArray();
                Array.Copy(transByte, 0, byteCommad, 10, transByte.Length);
                //循环设置寄存器
                byte[] bytesCycles = new byte[2];
                if (ProgramCycles!=null&&ProgramCycles.Count>0)
                {
                    bytesCycles[0]=(byte)ProgramCycles[0].CycleStart;
                    bytesCycles[1]=(byte)ProgramCycles[0].CycleCount;
                }
                else
                {
                    bytesCycles[0]=0x00;
                    bytesCycles[1]=0x00;
                }
                Array.Copy(bytesCycles, 0, byteCommad, 10+(programItems.Count*8), bytesCycles.Length);
                //程序名长度
                int ExpNameLength = config.ExpFiles[0].ExpName.Length;
                byte[] ExpNameLengths = BitConverter.GetBytes((ushort)ExpNameLength).Reverse().ToArray();
                Array.Copy(ExpNameLengths, 0, byteCommad, 10+2+(programItems.Count*8), ExpNameLengths.Length);
                //程序名
                byte[] Namebytes = new byte[ExpLength];
                byte[] arrayName = System.Text.Encoding.ASCII.GetBytes(config.ExpFiles[0].ExpName);//config.ExpFiles[0].ExpName
                Array.Copy(arrayName, 0, Namebytes, 0, arrayName.Length);
                Array.Copy(Namebytes, 0, byteCommad, 10+2+2+(programItems.Count*8), Namebytes.Length);
                //生产CRC校验码
                //计算CRC值
                byte[] bdata = new byte[CommadLength-2];
                Array.Copy(byteCommad, 0, bdata, 0, bdata.Length);
                byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
                Array.Copy(crc16, 0, byteCommad, CommadLength-2, crc16.Length);
                Sp1.Write(byteCommad, 0, byteCommad.Length);
                StringBuilder resultCmd = new StringBuilder();
                foreach (var one in byteCommad)
                {
                    resultCmd.Append(string.Format("{0:X2}", one));
                    resultCmd.Append(" ");
                }
                string cmd = resultCmd.ToString().Trim();

               this.Log("运行实验脚本命令"+cmd);
                //判断数据是否发送成功
                DateTime dt_now1 = DateTime.Now;
                while (dt_now1.AddMinutes(1)>DateTime.Now)
                {
                    lock (obj)
                    {
                        foreach (byte[] item in ReDatasbytes)
                        {
                            if (item!=null&&item[0]==slaveAddress&&item[1]==functionCode&&item[2]==0x00&&item[3]==0x50)
                            {
                                if (item[5]==0x01)
                                {
                                    this.Log("运行指令发送成功");
                                    this.Log("开始实验");
                                    this.Log("开始获取仪器运行数据");

                                    return true;
                                }
                                ReDatasbytes.Remove(item);
                            }
                        }
                    }


                }
                return false;
            }
            else
            {
                return false;
            }


        }

        private (int, string, string, decimal, decimal, int, int, int, bool) GetRunData()
        {
            bool IsCompletion = false;
            int stepNum = 0;//当前步骤数
            string InstrumentStatus = string.Empty;//当前仪器的状态1运行2暂停3停止4故障
            string thermalCover = string.Empty;//热盖状态1 开 2 关
            decimal Actualmoduletemperature = 0.0M;//模块实际温度的100倍
            decimal TCAT = 0.0M;//热盖实际温度的100倍
            int onestep = 0;//单步时间
            int time = 0;//总时间
            int cyclesNum = 0;

            byte[] bytesCommad = new byte[] { 0x01, 0x02, 0x00, 0x28, 0x00, 0x0c, 0x00, 0x00 };

            byte[] bdata = new byte[6];
            Array.Copy(bytesCommad, 0, bdata, 0, bdata.Length);
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
            Array.Copy(crc16, 0, bytesCommad, 6, crc16.Length);
            Sp1.Write(bytesCommad, 0, bytesCommad.Length);
            StringBuilder resultCmd = new StringBuilder();
            foreach (var one in bytesCommad)
            {
                resultCmd.Append(string.Format("{0:X2}", one));
                resultCmd.Append(" ");
            }
            string cmd = resultCmd.ToString().Trim();

            this.Log("获取仪器运行信息"+cmd);
            //Thread.Sleep(3000);
            DateTime dt_now = DateTime.Now;//获取当前时间
            while (dt_now.AddSeconds(8) > DateTime.Now)
            {
                lock (obj)
                {
                    foreach (byte[] item in ReDatasbytes)
                    {
                        if (item!=null&&item[0]==0x01
                       &&item[1]==0x02
                       &&item[2]==0x00
                       &&item[3]==0x28)
                        {

                            var stepNumarry = item.Skip(4).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(stepNumarry);
                            stepNum=BitConverter.ToUInt16(stepNumarry, 0);
                            this.Log("当前仪器运行所处的步骤数"+stepNum);
                            var InstrumentStatusarry = item.Skip(6).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(InstrumentStatusarry);
                            int status = BitConverter.ToUInt16(InstrumentStatusarry, 0);
                            switch (status)
                            {
                                case 1:
                                    InstrumentStatus="运行";
                                    break;
                                case 2:
                                    InstrumentStatus="暂停";
                                    break;
                                case 3:
                                    InstrumentStatus="停止"; IsCompletion=true;
                                    break;
                                case 4:
                                    InstrumentStatus="故障";
                                    break;
                            }
                            this.Log("仪器状态"+InstrumentStatus);
                            var thermalCoverArry = item.Skip(8).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(thermalCoverArry);
                            int Coverstatus = BitConverter.ToUInt16(thermalCoverArry, 0);
                            switch (Coverstatus)
                            {
                                case 1:
                                    thermalCover="开";
                                    break;
                                case 2:
                                    thermalCover="关";
                                    break;

                            }
                            this.Log("热盖状态"+thermalCover);
                            var ActualmoduletemperatureArry = item.Skip(10).Take(4).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(ActualmoduletemperatureArry);
                            int value1 = BitConverter.ToInt32(ActualmoduletemperatureArry, 0);
                            Actualmoduletemperature=(decimal)(Math.Round((decimal)((double)value1/100), 3));
                            this.Log("模块实际温度"+Actualmoduletemperature+"(℃)");
                            var TCATArry = item.Skip(14).Take(4).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(TCATArry);
                            int value = BitConverter.ToInt32(TCATArry, 0);
                            TCAT=(decimal)(Math.Round((decimal)((double)value/100), 3));
                            this.Log("热盖实际温度"+TCAT+"(℃)");

                            var onesteptimeArry = item.Skip(18).Take(4).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(onesteptimeArry);
                            onestep=BitConverter.ToInt32(onesteptimeArry, 0);
                            this.Log("单步时间"+onestep+"(Sec)");

                            var timeArry = item.Skip(22).Take(4).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(timeArry);
                            time=BitConverter.ToInt32(timeArry, 0);
                            this.Log("总时间"+time);
                            var cyclesNumArry = item.Skip(26).Take(2).ToArray();
                            if (BitConverter.IsLittleEndian)
                                Array.Reverse(cyclesNumArry);
                            cyclesNum=BitConverter.ToInt16(cyclesNumArry, 0);
                            this.Log("当前所处的循环数"+cyclesNum);
                            ReDatasbytes.Remove(item);
                            return (stepNum, InstrumentStatus, thermalCover, Actualmoduletemperature, TCAT, onestep, time, cyclesNum, IsCompletion);


                        }
                    }
                }




            }
            return (0, string.Empty, string.Empty, 0, 0, 0, 0, 0, false);
        }
        private void H_Decode_com_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Thread.Sleep(600);
            //开辟接收缓冲区
            SerialPort serialPort = (SerialPort)sender;
            byte[] ReDatas = new byte[serialPort.BytesToRead];
            //从串口读取数据
            if (ReDatas!=null&&ReDatas.Length>0)
            {
                serialPort.Read(ReDatas, 0, ReDatas.Length);
                StringBuilder resultCmd = new StringBuilder();
                foreach (var one in ReDatas)
                {
                    resultCmd.Append(string.Format("{0:X2}", one));
                    resultCmd.Append(" ");
                }
                string cmd = resultCmd.ToString().Trim();
                this.Log("接收到的数据"+cmd);
                if (!CheckReData(ReDatas))
                {
                    this.Log("数据验证失败");
                }
                else
                {
                    lock (obj)
                    {
                        ReDatasbytes.Add(ReDatas);
                    }

                }
            }
         


        }
        private bool CheckReData(byte[] ReDatas)
        {
            byte[] bytes1 = new byte[ReDatas.Length];
            Array.ConstrainedCopy(ReDatas, 0, bytes1, 0, ReDatas.Length-2);

            byte[] bdata = new byte[bytes1.Length-2];
            Array.Copy(bytes1, 0, bdata, 0, bdata.Length);
            //CRC校验码，crc16[0]为高位，crc16[1]为低位，所以不用再Reverse()
            byte[] crc16 = CRC16.CRCCalc(bdata).Reverse().ToArray();
            bytes1[bytes1.Length-2]=crc16[0];
            bytes1[bytes1.Length-1]=crc16[1];
            if (Enumerable.SequenceEqual(bytes1, ReDatas))
            {
                //_ReDatas =ReDatas;

                return true;
            }
            else
            {
                return false;
            }
        }
    }

    

}
public class RemoveClass<T>
{
    RemoveClassCollection<T> collection = new RemoveClassCollection<T>();
    public IEnumerator GetEnumerator()
    {
        return collection;
    }
    public void Remove(T t)
    {
        collection.Remove(t);
    }

    public void Add(T t)
    {
        collection.Add(t);
    }
}
public class RemoveClassCollection<T> : IEnumerator
{
    List<T> list = new List<T>();
    public object current = null;
    Random rd = new Random();
    public object Current
    {
        get { return current; }
    }
    int icout = 0;
    public bool MoveNext()
    {
        if (icout >= list.Count)
        {
            return false;
        }
        else
        {
            current = list[icout];
            icout++;
            return true;
        }
    }

    public void Reset()
    {
        icout = 0;
    }

    public void Add(T t)
    {
        list.Add(t);
    }

    public void Remove(T t)
    {
        if (list.Contains(t))
        {
            if (list.IndexOf(t) <= icout)
            {
                icout--;
            }
            list.Remove(t);
        }
    }
}
