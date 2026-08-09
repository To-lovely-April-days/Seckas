using BioFoundry.ApplicationManager.UI;
using BTILHCRunner; 
using HandyControl.Tools.Extension;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Threading;

namespace BioTek.Washer.Driver
{
    public enum enumRunStatus
    {
        eUninitialized,
        eReady,
        eNotReady,
        eBusy,
        eError,
        eDone,
        eIncomplete,
        ePaused,
        eStopRequested,
        eStopping,
        eNotRequired
    }
    public class WasherDriver
	{
        private ClassLHCRunner cLHC; 
        private const Int16 BTI_OK = 1;
		private bool mIsInitialized = false;
        private string mErrorMsg=string.Empty; 
        public bool StopHasBeenRequested;
        private bool mIsPaused = false; 
        private Action<string> TraceLog;

        public  bool IsFirstRun = false;

        public WasherDriver(Action<string> traceLog)
        {
            this.TraceLog = traceLog;
        } 
        public void Connect(string port)
		{
            short retCode = 0;
            if (IsFirstRun)
            {
                 cLHC = new ClassLHCRunner();
                retCode = cLHC.LHC_SetProductName("50 TS");
                if (retCode != BTI_OK)
                {
                    mErrorMsg = $"初始化洗板机失败：设置洗板机类型<50TS>失败,返回值={retCode}";
                    this.Log(mErrorMsg);
                    throw new Exception(mErrorMsg);
                }

                retCode = cLHC.LHC_SetCommunications(port);
                if (retCode != BTI_OK)
                {
                    mErrorMsg = $"初始化洗板机失败：设置连接洗板机串口号<{port}>失败,返回值={retCode}";
                    this.Log(mErrorMsg);
                    throw new Exception(mErrorMsg);
                }

                retCode = cLHC.LHC_TestCommunications();
                if (retCode != BTI_OK)
                {
                    mErrorMsg = $"初始化洗板机失败：未能连接洗板机,返回值={retCode}";
                    this.Log(mErrorMsg);
                    throw new Exception(mErrorMsg);
                }
                retCode = cLHC.LHC_PerformSelfCheck();
                if (retCode != BTI_OK)
                {
                    mErrorMsg = $"初始化洗板机失败：洗板机自检失败,返回值={retCode}";
                    this.Log(mErrorMsg);
                    throw new Exception(mErrorMsg);
                }
                IsFirstRun = false;
            }
           
            mIsInitialized = true;
            mIsPaused=false; 
            this.StopHasBeenRequested = false;
        }

		public string GetStatus()
		{ 
			if(mIsInitialized)
			{
                enumRunStatus nRunStatus =(enumRunStatus) cLHC.LHC_GetProtocolStatus();
				return nRunStatus.ToString();
            }
			return string.Empty;
		}

        public void Disconnect()
        {
            Stop();
        }

        public void Pause(bool isPaused)
		{
            if (mIsInitialized && isPaused)
            {
            } 
        }

		public void Stop()
		{ 
            if (mIsInitialized)
            {

                cLHC.LHC_AbortProtocol();
                for (int i = 0; i < 3; i++)
                {
                    var retCode = cLHC.LHC_GetProtocolStatus();
                    if (retCode == BTI_OK)
                    {
                        break;
                    }
                    Thread.Sleep(100);
                } 
                mIsPaused = false;
                this.StopHasBeenRequested = true; 
            }
        }

         
        public void RunPotocol(string lhcFileName)
		{
            if (mIsInitialized)
            { 
                this.StopHasBeenRequested = false;
                short retCode = 0;


                if (mIsPaused)
                {
                    retCode = cLHC.LHC_ResumeProtocol();
                    mIsPaused = false;
                }
                else
                {
                    retCode = cLHC.LHC_LoadProtocolFromFlash(lhcFileName);
                    if (retCode != BTI_OK)
                    {
                        mErrorMsg = $"加载洗板机内部洗板流程：{lhcFileName}失败 ,返回值={retCode}";
                        this.Log(mErrorMsg);
                        throw new Exception(mErrorMsg);
                    }
                    retCode = cLHC.LHC_RunProtocol();
                }

                var   eRunStatus = (enumRunStatus)retCode;
                while ((eRunStatus != enumRunStatus.eError) && (eRunStatus != enumRunStatus.eReady) && !StopHasBeenRequested )//&& !mIsPaused)
                {
                    eRunStatus = (enumRunStatus)cLHC.LHC_GetProtocolStatus(); 
                    Thread.Sleep(100);
                    Application.DoEvents();  
                }

            }

        }
  
        public void Log(string message)
		{
			if (this.TraceLog != null)
			{
				this.TraceLog(message);
			}
		}

	}

}
