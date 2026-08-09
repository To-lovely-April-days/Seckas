using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DriverTest.Base.CanLib
{
    internal sealed class NativeMethods
    {
        // Methods
        private NativeMethods()
        {
        }

        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
        internal static extern int VCI_CloseDevice(int DeviceType, int DeviceInd);
        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
        internal static extern int VCI_GetReceiveNum(int DeviceType, int DeviceInd, int CANInd);
        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
        internal static extern int VCI_InitCAN(int DeviceType, int DeviceInd, int CANInd, ref VCI_INIT_CONFIG InitConfig);
        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
        internal static extern int VCI_OpenDevice(int DeviceType, int DeviceInd, int Reserved);
        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
        internal static extern int VCI_ReadErrInfo(int DeviceType, int DeviceInd, int CANInd, ref VCI_ERR_INFO ErrInfo);
        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
        internal static extern int VCI_Receive(int DeviceType, int DeviceInd, int CANInd, [In, Out] VCI_CAN_OBJ[] Receive, int length, int WaitTime);
        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
         
        internal static extern int VCI_StartCAN(int DeviceType, int DeviceInd, int CANInd);
        [DllImport("ControlCAN.dll", CharSet = CharSet.Auto)]
        internal static extern int VCI_Transmit(int DeviceType, int DeviceInd, int CANInd, ref VCI_CAN_OBJ Send, int length);

        // Nested Types
        [StructLayout(LayoutKind.Sequential)]
        internal struct VCI_BOARD_INFO
        {
            public int hw_Version;
            public int fw_Version;
            public int dr_Version;
            public int in_Version;
            public int irq_num;
            public byte can_num;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] str_Serial_Num;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
            public byte[] str_hw_Type;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public int[] Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct VCI_CAN_OBJ
        {
            public int ID;
            public int TimeStamp;
            public byte TimeFlag;
            public byte SendType;
            public byte RemoteFlag;
            public byte ExternFlag;
            public byte DataLen;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] data;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct VCI_CAN_STATUS
        {
            public byte ErrInterrupt;
            public byte regMode;
            public byte regStatus;
            public byte regALCapture;
            public byte regECCapture;
            public byte regEWLimit;
            public byte regRECounter;
            public byte regTECounter;
            public int Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct VCI_ERR_INFO
        {
            public int ErrCode;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] Passive_ErrData;
            public byte ArLost_ErrData;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct VCI_INIT_CONFIG
        {
            public int AccCode;
            public int AccMask;
            public int Reserved;
            public byte Filter;
            public byte Timing0;
            public byte Timing1;
            public byte Mode;
        }

    }
}
