using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace AiAo
{
    class ApiDef
    {
        //DWORD WINAPI InitAikang()
        [DllImport("AiAo.dll", EntryPoint = "InitAiAo")]
        private static extern int fnInitAiAo();

        //Void WINAPI UnInitAikang()
        [DllImport("AiAo.dll", EntryPoint = "UnInitAiAo")]
        private static extern void fnUnInitAiAo();

        //DWORD  WINAPI  SendData(char* AInCmd, DWORD ASizeIn, char* AOutResult,DWORD *ASizeOut)
        [DllImport("AiAo.dll", EntryPoint = "SendData")]
        private static extern int fnSendData(string AInCmd, int ASizeIn, StringBuilder AOutResult, ref int ASizeOut);

        public delegate int pfSendData(string AInCmd, int ASizeIn, [MarshalAs(UnmanagedType.LPStr,SizeParamIndex=3)] StringBuilder AOutResult, ref int ASizeOut);

        [DllImport("AiAo.dll", EntryPoint = "RegisterCallBack")]
        private static extern int fnRegisterCallBack(IntPtr ACallBackFun);

        //DWORD  WINAPI  SendCanData(char* AInData, DWORD ASizeIn, char* AOutResult,DWORD * ASizeOut);
        [DllImport("AiAo.dll", EntryPoint = "SendCanData")]
        private static extern int fnSendCanData(string AInData, int ASizeIn, StringBuilder AOutResult, ref int ASizeOut);

        //DWORD  WINAPI RecvCanData(char* ABufferData, DWORD* ASizeBuffer, char* AOutResult,DWORD ASizeOut,DWORD ATimeout)
        [DllImport("AiAo.dll", EntryPoint = "RecvCanData")]
        private static extern int fnRecvCanData(string ABufferData, ref int ASizeBuffer, StringBuilder AOutResult, ref int ASizeOut);

        //DWORD  WINAPI SetCanInexDispatchMode(DWORD ACanIndex, DWORD AMode)
        [DllImport("AiAo.dll", EntryPoint = "SetCanInexDispatchMode")]
        private static extern int fnSetCanInexDispatchMode(int ACanIndex, int AMode);
     

        public static int InitAiAo()
        {
            _RegisterCallBack();
            return fnInitAiAo();
        }

        public static void UnInitAiAo()
        {
            fnUnInitAiAo();
            _UnRegisterCallBack();
        }

      
        public static int SendData(string AInCmd, int ASizeIn, ref string AOutResult, ref int ASizeOut)
        {
            StringBuilder OutResult=new StringBuilder(8000);
            ASizeOut = OutResult.Capacity;
            int iRet = fnSendData(AInCmd, ASizeIn, OutResult, ref ASizeOut);
            AOutResult = OutResult.ToString();
            return iRet;
        }

        //public static IntPtr lpCallBacks;
        public static pfSendData CallBackFuns;
        public static GCHandle gchCallbackDelegate;
        public static void _RegisterCallBack()
        {
            //if (lpCallBacks == IntPtr.Zero)
            //    lpCallBacks = Marshal.AllocHGlobal(Marshal.SizeOf(IntPtr));
            IntPtr lpCallBacks = Marshal.GetFunctionPointerForDelegate(CallBackFuns);
            gchCallbackDelegate = GCHandle.Alloc(CallBackFuns);
            //GC.KeepAlive(CallBackFuns);
            //GC.Collect();
            RegisterCallBack(lpCallBacks);
            
        }

        public static void _UnRegisterCallBack()
        {
            //if (lpCallBacks != IntPtr.Zero)
            //{
            //    //Marshal.FreeHGlobal(lpCallBacks);
            //    lpCallBacks = IntPtr.Zero;
            //}
            if (gchCallbackDelegate.IsAllocated)
            {
                gchCallbackDelegate.Free();
            }
            RegisterCallBack(IntPtr.Zero);

        }

        public static int RegisterCallBack(IntPtr ACallBackFun)
        {
            return fnRegisterCallBack(ACallBackFun);
        }

        public static int SendCanData(string AInData, int ASizeIn, ref string AOutResult, ref int ASizeOut)
        {
            StringBuilder OutResult = new StringBuilder(8000);
            int iRet = fnSendCanData(AInData, ASizeIn, OutResult, ref ASizeOut);
            AOutResult = OutResult.ToString();
            return iRet;
        }

        public static int RecvCanData(string ABufferData, ref int ASizeBuffer, ref string AOutResult, ref int ASizeOut)
        {
            StringBuilder OutResult = new StringBuilder(8000);
            int iRet = fnRecvCanData(ABufferData, ref ASizeBuffer, OutResult, ref ASizeOut);
            AOutResult = OutResult.ToString();
            return iRet;
        }

        public static int SetCanInexDispatchMode(int ACanIndex, int AMode)
        {
            return fnSetCanInexDispatchMode(ACanIndex,AMode);
        }

    }
}
