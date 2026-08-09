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
    internal sealed class Can
    {
        // Fields
        private const int m_cannum = 0;
        private const int m_devind = 0;
        private const int m_devtype = 4;   //USBCAN2
        public static NativeMethods.VCI_CAN_OBJ[] mGetBuffer = new NativeMethods.VCI_CAN_OBJ[10];
        //private static object ThisLock = RuntimeHelpers.GetObjectValue(new object());

        public static int MOTOR1_status = 0;  // 3 -2
        public static int MOTOR2_status = 0; // 3- 1
        public static int MOTOR3_status = 0; // 4 -1
        public static int MOTOR4_status = 0; // 5 -2
        public static int MOTOR5_status = 0;  //4 -2
        public static int MOTOR6_status = 0;  // 4 -3
        public static int MOTOR7_status = 0;  // 4 -4
        public static int MOTOR8_status = 0;

        //FCA_X
        public static int FCA_X1_status = 0;
        //FCA_Y
        public static int FCA1_status = 0;  // 3 -2
        public static int FCA2_status = 0; // 3- 1
        public static int FCA3_status = 0; // 4 -1
        public static int FCA4_status = 0; // 5 -2
        public static int FCA5_status = 0;  //4 -2
        public static int FCA6_status = 0;  // 4 -3
        public static int FCA7_status = 0;  // 4 -4
        public static int FCA8_status = 0;
        //FCA_Z
        public static int FCA1_Z_status = 0;
        public static int FCA2_Z_status = 0;
        public static int FCA3_Z_status = 0;
        public static int FCA4_Z_status = 0;
        public static int FCA5_Z_status = 0;
        public static int FCA6_Z_status = 0;
        public static int FCA7_Z_status = 0;
        public static int FCA8_Z_status = 0;
        //FCA_F
        public static int FCA1_F_status = 0;
        public static int FCA2_F_status = 0;
        public static int FCA3_F_status = 0;
        public static int FCA4_F_status = 0;
        public static int FCA5_F_status = 0;
        public static int FCA6_F_status = 0;
        public static int FCA7_F_status = 0;
        public static int FCA8_F_status = 0;

        //FCA_Cantus96
        public static int FCA_Cantus_X_status = 0;
        public static int FCA_Cantus_Y_status = 0;
        public static int FCA_Cantus_Z_status = 0;
        public static int FCA_Cantus_F_status = 0;
        public static int FCA_Cantus_Z1_status = 0;
        public static int FCA_Cantus_T_status = 0;
        public static int FCA_Cantus_G_status = 0;



        public static string StrTem = "";
        public static string TemChanel = "";
        public static int ARM_A_status = 0;

        public static string Rxstring = "";


        public delegate void SetStatusDelegate6(string iteration);
        public static SetStatusDelegate6 setStatusDelegate6;

        public delegate void CanTxString(string iteration);
        public static CanTxString canTxString;
        public static bool isConnect = false;

        //FCAT
        public static string BTR0 = "";
        public static string BTR1 = "";
        public static string FCAT_BaudRate_Show = "";
        public static bool BaudRate_Start = false;
        public static bool Blade_Y_HOME = false;
        // Methods
        private Can()
        {
        }

        internal static void Close()
        {
            NativeMethods.VCI_CloseDevice(4, 0);
        }
        //连接CAN
        internal static void ConnectCan()
        {
            NativeMethods.VCI_INIT_CONFIG vci_init_config = new NativeMethods.VCI_INIT_CONFIG();
            vci_init_config.AccCode = (int)Math.Round(Conversion.Val("&H00000000"));
            vci_init_config.AccMask = (int)Math.Round(Conversion.Val("&HFFFFFFFF"));
            vci_init_config.Filter = 1;
            vci_init_config.Mode = 0;
            if (BaudRate_Start == true)
            {
                vci_init_config.Timing0 = (byte)Math.Round(Conversion.Val("&H" + BTR0));
                vci_init_config.Timing1 = (byte)Math.Round(Conversion.Val("&H" + BTR1));
            }
            else
            {
                vci_init_config.Timing0 = (byte)Math.Round(Conversion.Val("&H00"));
                vci_init_config.Timing1 = (byte)Math.Round(Conversion.Val("&H14"));
            }
            if (NativeMethods.VCI_OpenDevice(4, 0, 0) != 1)
            {
                //RecordCANErrInfo("VCI_OpenDevice");   //错误信息输出
            }
            else if (NativeMethods.VCI_InitCAN(4, 0, 0, ref vci_init_config) != 1)
            {
                //RecordCANErrInfo("VCI_InitCAN");     //错误信息输出
            }
            else if (NativeMethods.VCI_StartCAN(4, 0, 0) != 1)
            {
                //RecordCANErrInfo("VCI_StartCAN");    //错误信息输出
            }
            else
            {
                isConnect = true;
            }

        }
        static object mylock = new object();
        //发送命令
        public static string mTxStr = "";
        public static int mID = 0;
        internal static void SendCan(Int16 id_num, string str)
        {
            mTxStr = str;
            if (Can.canTxString != null)
            {
                Can.canTxString(mTxStr);
                mTxStr = "";

            }
            lock (mylock)
            {
                NativeMethods.VCI_CAN_OBJ vci_can_obj = new NativeMethods.VCI_CAN_OBJ();
                Int16 i = 0;
                vci_can_obj.ID = id_num;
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

                    if (NativeMethods.VCI_Transmit(4, 0, 0, ref vci_can_obj, 1) != 1)
                    {
                        //RecordCANErrInfo("VCI_Transmit");
                        //return 0;
                    }

                }
                else
                {
                    for (i = 0; i < 8; i++)
                    {
                        vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(i, 1))));
                    }
                    vci_can_obj.DataLen = 8;

                    if (NativeMethods.VCI_Transmit(4, 0, 0, ref vci_can_obj, 1) != 1)
                    {
                        //RecordCANErrInfo("VCI_Transmit");
                        //return 0;
                    }

                    for (i = 0; i < str.Length - 8; i++)
                    {
                        vci_can_obj.data[i] = (byte)(Convert.ToInt32(Convert.ToChar(str.Substring(8 + i, 1))));
                    }
                    vci_can_obj.DataLen = (byte)(str.Length - 8);

                    if (NativeMethods.VCI_Transmit(4, 0, 0, ref vci_can_obj, 1) != 1)
                    {
                        //RecordCANErrInfo("VCI_Transmit");
                        //return 0;
                    }
                }
            }
        }

        public static string mCheckStr = "";
        public static string mRxStr = "";
        #region // 接收数据
        public static void RecieveData()
        {
            NativeMethods.VCI_ERR_INFO ErrInfo = new NativeMethods.VCI_ERR_INFO();

            //int i = 0;
            //string str, tmpstr;
            //if (m_connect == false)
            //{
            //    return;
            //}
            Int16 m_lenght = 0;
            m_lenght = (Int16)NativeMethods.VCI_Receive(4, 0, 0, mGetBuffer, 10, 10);

            if (m_lenght <= 0)
            {
                NativeMethods.VCI_ReadErrInfo(4, 0, 0, ref ErrInfo);
            }
            else
            {
                for (int i = 0; i < m_lenght; i++)
                {
                    mRxStr = "";
                    if (mGetBuffer[i].RemoteFlag == 0)
                    {
                        string str = "  数据:";
                        string tmpstr = "";

                        if (mGetBuffer[i].DataLen > 12)
                            mGetBuffer[i].DataLen = 12;
                        for (int j = 0; j < mGetBuffer[i].DataLen; j++)
                        {
                            tmpstr = Convert.ToChar(mGetBuffer[i].data[j]).ToString();
                            mCheckStr = mCheckStr + tmpstr;
                            str = mCheckStr;
                        }
                        if (str.Contains("\r"))
                        {
                            Console.WriteLine(mCheckStr);

                            mRxStr = mCheckStr;
                            mCheckStr = "";
                            //Form1.f.txt_Show.AppendText(mCheckStr);
                            if (Can.setStatusDelegate6 != null)
                            {
                                Can.setStatusDelegate6(mGetBuffer[i].ID.ToString());
                                Can.setStatusDelegate6(mRxStr);

                                //mGetBuffer[i].ID

                                mRxStr = "";
                            }
                        }
                        else
                        {
                            continue;
                        }

                        if (mGetBuffer[i].ID == 0x70)
                        {
                            if (str.Contains("1R"))
                            {
                                MOTOR1_status = 1;
                            }
                            else if (str.Contains("2R"))
                            {
                                MOTOR2_status = 1;
                            }
                            else if (str.Contains("3R"))
                            {
                                MOTOR3_status = 1;
                            }
                            else if (str.Contains("4R"))
                            {
                                MOTOR4_status = 1;
                            }
                            else if (str.Contains("5R"))
                            {
                                MOTOR5_status = 1;
                            }
                            else if (str.Contains("6R"))
                            {
                                MOTOR6_status = 1;
                            }
                            else if (str.Contains("7R"))
                            {
                                MOTOR7_status = 1;
                            }
                            else if (str.Contains("8R"))
                            {
                                MOTOR8_status = 1;
                            }
                            else if (str.Contains("AR"))
                            {
                                ARM_A_status = 1;
                            }
                            else if (str.Contains("GT"))
                            {
                                StrTem = str.Substring(5, 4);
                                TemChanel = str.Substring(0, 1);
                            }
                        }
                        else if (mGetBuffer[i].ID == 0x72)
                        {
                            if (str.Contains("1R"))
                            {
                                MOTOR1_status = 1;
                            }
                            else if (str.Contains("2R"))
                            {
                                MOTOR2_status = 1;
                            }
                            else if (str.Contains("3R"))
                            {
                                MOTOR3_status = 1;
                            }
                            else if (str.Contains("4R"))
                            {
                                MOTOR4_status = 1;
                            }
                            else if (str.Contains("5R"))
                            {
                                MOTOR5_status = 1;
                            }
                            else if (str.Contains("6R"))
                            {
                                MOTOR6_status = 1;
                            }
                            else if (str.Contains("7R"))
                            {
                                MOTOR7_status = 1;
                            }
                            else if (str.Contains("8R"))
                            {
                                MOTOR8_status = 1;
                            }
                            else if (str.Contains("AR"))
                            {
                                ARM_A_status = 1;
                            }
                            else if (str.Contains("GT"))
                            {

                                StrTem = str.Substring(5, 4);
                                TemChanel = str.Substring(0, 1);
                            }
                        }

                        else if (mGetBuffer[i].ID <= 500)
                        {
                            if (str.Contains("=R") || str.Contains("R") || str.Contains(" ") || str.Contains("4R") || str.Contains("1R") || str.Contains("2R") || str.Contains("1MR=R") || str.Contains("3R") || str.Contains("01R") || str.Contains("SK") || str.Contains("=E") || str.Contains("E") || str.Contains("C"))
                            {
                                //FCA_Y
                                if (mGetBuffer[i].ID == 127) { FCA8_status = 1; }
                                else if (mGetBuffer[i].ID == 126) { FCA7_status = 1; }
                                else if (mGetBuffer[i].ID == 125) { FCA6_status = 1; }
                                else if (mGetBuffer[i].ID == 124) { FCA5_status = 1; }
                                else if (mGetBuffer[i].ID == 123) { FCA4_status = 1; }
                                else if (mGetBuffer[i].ID == 122) { FCA3_status = 1; }
                                else if (mGetBuffer[i].ID == 121) { FCA2_status = 1; }
                                else if (mGetBuffer[i].ID == 120) { FCA1_status = 1; }
                                //FCA_X
                                else if (mGetBuffer[i].ID == 135) { FCA_X1_status = 1; }
                                //FCA_Z
                                else if (mGetBuffer[i].ID == 104) { FCA1_Z_status = 1; }
                                else if (mGetBuffer[i].ID == 105) { FCA2_Z_status = 1; }
                                else if (mGetBuffer[i].ID == 106) { FCA3_Z_status = 1; }
                                else if (mGetBuffer[i].ID == 107) { FCA4_Z_status = 1; }
                                else if (mGetBuffer[i].ID == 108) { FCA5_Z_status = 1; }
                                else if (mGetBuffer[i].ID == 109) { FCA6_Z_status = 1; }
                                else if (mGetBuffer[i].ID == 110) { FCA7_Z_status = 1; }
                                else if (mGetBuffer[i].ID == 111) { FCA8_Z_status = 1; }
                                //FCA_F
                                else if (mGetBuffer[i].ID == 96) { FCA1_F_status = 1; }
                                else if (mGetBuffer[i].ID == 97) { FCA2_F_status = 1; }
                                else if (mGetBuffer[i].ID == 98) { FCA3_F_status = 1; }
                                else if (mGetBuffer[i].ID == 99) { FCA4_F_status = 1; }
                                else if (mGetBuffer[i].ID == 100) { FCA5_F_status = 1; }
                                else if (mGetBuffer[i].ID == 101) { FCA6_F_status = 1; }
                                else if (mGetBuffer[i].ID == 102) { FCA7_F_status = 1; }
                                else if (mGetBuffer[i].ID == 103) { FCA8_F_status = 1; }

                                //FCA_Cantus96
                                //else if (mGetBuffer[i].ID == 134) { FCA_Cantus_X_status = 1; }
                                //else if (mGetBuffer[i].ID == 30) { FCA_Cantus_Y_status = 1; }
                                //else if (mGetBuffer[i].ID == 31) { FCA_Cantus_Z_status = 1; }
                                //else if (mGetBuffer[i].ID == 31) { FCA4_F_status = 1; }
                                //else if (mGetBuffer[i].ID == 100) { FCA5_F_status = 1; }
                                //else if (mGetBuffer[i].ID == 101) { FCA6_F_status = 1; }
                                //else if (mGetBuffer[i].ID == 102) { FCA7_F_status = 1; }
                                //else if (mGetBuffer[i].ID == 103) { FCA8_F_status = 1; }
                                else if (mGetBuffer[i].ID == 134 || mGetBuffer[i].ID == 30 || mGetBuffer[i].ID == 31 || mGetBuffer[i].ID == 28)
                                {
                                    MOTOR1_status = 1;
                                }
                            }
                            else if (Blade_Y_HOME == true && str.Contains("C"))
                            {
                                MOTOR1_status = 1;
                            }
                            else if (str.Contains("=E") || str.Contains("E") || str.Contains("C"))
                            {
                                MOTOR1_status = 2;
                            }
                        }

                    }
                }
            }
        }
        #endregion 接收数据

        /// <summary>
        /// 接收数据
        /// </summary>
        public static void RunRecieveData()
        {
            BackgroundWorker back = new BackgroundWorker();
            back.DoWork += (bss, bee) =>
            {
                //Can.Decode_Receive += new Can.DecodeDelegate(Can_Decode_Receive);
                while (true)
                {
                    Can.RecieveData();
                    Thread.Sleep(10);
                }
            };
            back.RunWorkerAsync();
        }

        public static void WaitStatus(int mCanId, ref int status)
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

        internal static void SendCanforByte(Int16 id_num, byte[] buffer, int offset, int count)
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
