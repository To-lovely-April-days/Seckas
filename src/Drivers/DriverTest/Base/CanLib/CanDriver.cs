using DriverTest.Model;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace DriverTest.Base.CanLib
{
    public  class CanDriver: VMBase
    {
        // Fields 
        private StringBuilder sb=new StringBuilder(); 
        private const int m_devtype = 4;   //USBCAN2
        private NativeMethods.VCI_CAN_OBJ[] mGetBuffer = new NativeMethods.VCI_CAN_OBJ[10];
   
        private bool isConnect = false;

        private int _DeviceInd = 0; 
        public int DeviceInd
        {
            get { return _DeviceInd; }
            set { SetProperty(ref _DeviceInd, value); }
        }

        private int _CanInd = 0;
        public int CanInd
        {
            get { return _CanInd; }
            set { SetProperty(ref _CanInd, value); }
        }

        private int _FrameID = 17;
        public int FrameID
        {
            get { return _FrameID; }
            set { SetProperty(ref _FrameID, value); }
        }

        private string _SendData;
        public string SendData
        {
            get { return _SendData; }
            set { SetProperty(ref _SendData, value); }
        }
        private string  _Msg; 
        public string  Msg
        {
            get { return _Msg; }
            set { SetProperty(ref _Msg, value); }
        }
         

        #region 波特率
        private string _BTR0 = "&H00";
        private string _BTR1 = "&H14";
        public string BTR0
        {
            get { return _BTR0; }
            set { SetProperty(ref _BTR0, value); }
        }
        public string BTR1
        {
            get { return _BTR1; }
            set { SetProperty(ref _BTR1, value); }
        }

        #endregion

        private CommandBase _ConnectCanCommand;
        public CommandBase ConnectCanCommand
        {
            get
            {
                if (_ConnectCanCommand == null)
                {
                    _ConnectCanCommand = new CommandBase();
                    _ConnectCanCommand.DoExecute = new Action<object>(t =>
                    {
                        ConnectCan();
                    });
                }

                return _ConnectCanCommand;
            }
        }

        private CommandBase _DisConnectCanCommand;
        public CommandBase DisConnectCanCommand
        {
            get
            {
                if (_DisConnectCanCommand == null)
                {
                    _DisConnectCanCommand = new CommandBase();
                    _DisConnectCanCommand.DoExecute = new Action<object>(t =>
                    {
                        Close();
                    });
                }

                return _DisConnectCanCommand;
            }
        }

        private CommandBase _SendCanCommand;
        public CommandBase SendCanCommand
        {
            get
            {
                if (_SendCanCommand == null)
                {
                    _SendCanCommand = new CommandBase();
                    _SendCanCommand.DoExecute = new Action<object>(t =>
                    {
                        SendCan();
                    });
                }

                return _SendCanCommand;
            }
        }

        private CommandBase _ClearCommand;
        public CommandBase ClearCommand
        {
            get
            {
                if (_ClearCommand == null)
                {
                    _ClearCommand = new CommandBase();
                    _ClearCommand.DoExecute = new Action<object>(t =>
                    {
                       sb.Clear();
                        Msg = sb.ToString();
                    });
                }

                return _ClearCommand;
            }
        }


        public void Close()
        { 
            if(isConnect)
            { 
                NativeMethods.VCI_CloseDevice(4, 0);
                sb.AppendLine("关闭成功");
                Msg = sb.ToString();
                isConnect=false;
            }
        }
        //连接CAN
        public  void ConnectCan()
        {
            sb.Clear();
            NativeMethods.VCI_INIT_CONFIG vci_init_config = new NativeMethods.VCI_INIT_CONFIG();
            vci_init_config.AccCode = (int)Math.Round(Conversion.Val("&H00000000"));
            vci_init_config.AccMask = (int)Math.Round(Conversion.Val("&HFFFFFFFF"));
            vci_init_config.Filter = 1;
            vci_init_config.Mode = 0;
            vci_init_config.Timing0 = (byte)Math.Round(Conversion.Val("&H00"));
            vci_init_config.Timing1 = (byte)Math.Round(Conversion.Val("&H14"));

           Close();

            if (NativeMethods.VCI_OpenDevice(4, DeviceInd, 0) != 1)
            {
                sb.AppendLine("打开Can设备失败");   //错误信息输出
                //在驱动中就要throw new exception
            }
            else if (NativeMethods.VCI_InitCAN(4, DeviceInd, CanInd, ref vci_init_config) != 1)
            {
                sb.AppendLine("初始化Can设备失败");      //错误信息输出
            }
            else if (NativeMethods.VCI_StartCAN(4, DeviceInd, CanInd) != 1)
            {
                sb.AppendLine("启动Can设备失败");
            }
            else
            {
                isConnect = true;
                sb.AppendLine("连接成功");
            }
            Msg=sb.ToString();
        }
   
        //发送命令 
        public  void SendCan()
        {
            int id_num = FrameID;
            string str = SendData+"\r" ;
            sb.AppendLine($"发送：id={id_num}, value={SendData}");
            NativeMethods.VCI_CAN_OBJ vci_can_obj = new NativeMethods.VCI_CAN_OBJ();
            Int16 i = 0;
            vci_can_obj.ID = 0;
            vci_can_obj.ExternFlag = 0;
            vci_can_obj.RemoteFlag = 0;
            vci_can_obj.SendType = 0;
            vci_can_obj.data = new byte[8];
            if (str.Length < 9)
            {
                for (i = 0; i < str.Length; i++)
                {
                    vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(i, 1))));
                }
                vci_can_obj.DataLen = (byte)(str.Length);

                int res = NativeMethods.VCI_Transmit(4, DeviceInd, CanInd, ref vci_can_obj, 1);
                if (res != 1)
                {
                    //RecordCANErrInfo("VCI_Transmit");
                    //return 0;
                    sb.AppendLine($"发送：id={id_num}, value={SendData}--->失败");
                }

            }
            else
            {
                for (i = 0; i < 8; i++)
                {
                    vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(i, 1))));
                }
                vci_can_obj.DataLen = 8;

                if (NativeMethods.VCI_Transmit(4, DeviceInd, CanInd, ref vci_can_obj, 1) != 1)
                { 
                    sb.AppendLine($"发送：id={id_num}, value={SendData}--->失败");
                }

                for (i = 0; i < str.Length - 8; i++)
                {
                    vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(8 + i, 1))));
                }
                vci_can_obj.DataLen = (byte)(str.Length - 8);

                if (NativeMethods.VCI_Transmit(4, DeviceInd, CanInd, ref vci_can_obj, 1) != 1)
                { 
                    sb.AppendLine($"发送：id={id_num}, value={SendData}--->失败");
                }
            }
            Msg=sb.ToString();

         //   RecieveData();
             
        }

        CancellationTokenSource cts = new CancellationTokenSource();
        public CanDriver()
        {

            Task.Factory.StartNew(() =>
            {
                RecieveData();
            }, cts.Token);

        }
         
        private  string mRxStr = "";  
        public string RxStr
        {
            get { return mRxStr; }
            set { SetProperty(ref mRxStr, value); }
        }

        
        public  void RecieveData()
        { 
            NativeMethods.VCI_ERR_INFO ErrInfo = new NativeMethods.VCI_ERR_INFO();
            Int16 m_lenght = 0;
            RxStr = string.Empty;

          while (! cts.Token.IsCancellationRequested)
            {
                Thread.Sleep(10);
              if (isConnect == false) continue;

              int num= (Int16)NativeMethods.VCI_GetReceiveNum(4, 0, 0);

                if (num == 0) continue;

                m_lenght = (Int16)NativeMethods.VCI_Receive(4, DeviceInd, CanInd, mGetBuffer, 10, 10);

                if (m_lenght <= 0)
                {
                    NativeMethods.VCI_ReadErrInfo(4, DeviceInd, CanInd, ref ErrInfo);
                    //sb.AppendLine("接收到数据为0");
                    //Msg = sb.ToString();
                  continue;
                  // return ; 
                }

                for (int i = 0; i < m_lenght; i++)
                {
                    mRxStr = "";
                    if (mGetBuffer[i].RemoteFlag == 0)
                    {
                        string tmpstr = "";
                        if (mGetBuffer[i].DataLen == 1 && mGetBuffer[i].data[0] == 13)
                            continue;

                        if (mGetBuffer[i].DataLen > 12)
                            mGetBuffer[i].DataLen = 12;


                        for (int j = 0; j < mGetBuffer[i].DataLen; j++)
                        {
                            tmpstr = Convert.ToChar(mGetBuffer[i].data[j]).ToString();
                            RxStr += tmpstr;
                        }
                        sb.AppendLine($"接收：{RxStr}");
                       Msg=  sb.ToString();
                        if (mGetBuffer[i].ID <= 500)
                        {

                        }

                    }
                }
                 
            }
        }

        public void RecieveData2()
        {
            NativeMethods.VCI_ERR_INFO ErrInfo = new NativeMethods.VCI_ERR_INFO();
            Int16 m_lenght = 0;

            bool init_res = TimeOutHelper.ABTimeOut<object, bool>
                   ((object o) =>
                   {
                       RxStr = string.Empty;
                       while (true)
                       {
                           if (isConnect == false) continue;

                           m_lenght = (Int16)NativeMethods.VCI_Receive(4, DeviceInd, CanInd, mGetBuffer, 10, 10);

                           if (m_lenght <= 0)
                           {
                               NativeMethods.VCI_ReadErrInfo(4, DeviceInd, CanInd, ref ErrInfo);
                               continue;
                           }

                           for (int i = 0; i < m_lenght; i++)
                           {
                               mRxStr = "";
                               if (mGetBuffer[i].RemoteFlag == 0)
                               {
                                   string tmpstr = "";

                                   if (mGetBuffer[i].DataLen > 12)
                                       mGetBuffer[i].DataLen = 12;
                                   for (int j = 0; j < mGetBuffer[i].DataLen; j++)
                                   {
                                       tmpstr = Convert.ToChar(mGetBuffer[i].data[j]).ToString();
                                       RxStr += tmpstr;
                                   }
                                   sb.AppendLine($"接收：{RxStr}");
                                   sb.ToString();
                                   if (mGetBuffer[i].ID <= 500)
                                   {

                                   }

                               }
                           }

                           return true;
                       }
                   },
                   null, false, 3000
                   );

        }
        private  void WaitStatus(int mCanId, ref int status)
        {

            int time = 0;
            while (status == 0)
            {
                if (time == 300000)
                {
                    Console.WriteLine(mCanId + "," + "超时");

                }
                else if (time == 600000)
                {
                    MessageBox.Show("ID--" + mCanId + "等待60秒 已超时 未正常发送!!！");
                    break;
                }
                System.Threading.Thread.Sleep(10);
                time += 100;
            }

        }

        public  void SendCanforByte(Int16 id_num, byte[] buffer, int offset, int count)
        {
            NativeMethods.VCI_CAN_OBJ vci_can_obj = new NativeMethods.VCI_CAN_OBJ();
            Int16 i = 0, j = 0;
            int count_down = count;
            vci_can_obj.ID = id_num;
            vci_can_obj.ExternFlag = 0;
            vci_can_obj.RemoteFlag = 0;
            vci_can_obj.SendType = 0;
            vci_can_obj.data = new byte[8];

            while (count_down > 7)
            {
                for (i = 0; i < 8; i++)
                {
                    vci_can_obj.data[i] = buffer[offset + 8 * j + i];
                }
                vci_can_obj.DataLen = 8;

                if (NativeMethods.VCI_Transmit(4, 0, 0, ref vci_can_obj, 1) != 1)
                {
                    //RecordCANErrInfo("VCI_Transmit");
                    //return 0;
                }
                j++;
                count_down = count_down - 8;
            }
            //发送非整除8部分
            if (count_down != 0)
            {
                for (i = 0; i < count_down; i++)
                {
                    vci_can_obj.data[i] = buffer[offset + 8 * j + i];
                }
                vci_can_obj.DataLen = (byte)count_down;

                if (NativeMethods.VCI_Transmit(4, 0, 0, ref vci_can_obj, 1) != 1)
                {
                    //RecordCANErrInfo("VCI_Transmit");
                    //return 0;
                }
            }

        }
    }
}
