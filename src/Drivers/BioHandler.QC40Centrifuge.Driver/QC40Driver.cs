using DocumentFormat.OpenXml.Spreadsheet;
using ModbusLib;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows; 

namespace BioHandler.QC40Centrifuge.Driver
{
	public class QC40Driver
	{
		private ModbusAscii QC40;
		private byte Num1;
        private int waitWriteTime = 50;

		private Action<string> TraceLog;

		private double PercentCompleteZeroTo100Private;

		private bool StopHasBeenRequested;

		public double PercentCompleteZeroTo100
		{
			get
			{
				return PercentCompleteZeroTo100Private;
			}
			set
			{
				if (PercentCompleteZeroTo100Private != value)
				{
					PercentCompleteZeroTo100Private = value;
					OnCycleStatusUpdate(value);
				}
			}
		}
		 

		public event EventHandler<CycleStatusUpdateEventArgument> CycleStatusUpdate;

		public QC40Driver(Action<string> traceLog,byte num1)
		{ 
			TraceLog = traceLog;
			this.Num1 = num1;
		}


		public void Spin(ushort gs, ushort accelleration, ushort decelleration, TimeSpan duration)
		{
			PercentCompleteZeroTo100 = 0.0;
			CheckStatusBeforeCommand();
          
            var res=   QC40.WriteRegister(new List<ushort> {  gs }, Num1, 4576).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception($"设置离心机转度<{gs}>失败");

            res = QC40.WriteRegister(new List<ushort> {(ushort) duration.TotalMinutes }, Num1, 4676).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception($"设置离心机时间<{duration}>失败");

            res = QC40.WriteRegister(new List<ushort> { accelleration},Num1,4666).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception($"设置离心机加减速<{accelleration}>失败");

            if (IsDoorClosed()==false)
			{
                CloseShield();
                Stopwatch sp = new Stopwatch();
				bool mDoorClosed=false;
                sp.Start();
                while (sp.ElapsedMilliseconds < 10000)
                {
                    if (IsDoorClosed())
                    {
                        mDoorClosed = true;
                        break;
                    }
                   
                    Thread.Sleep(waitWriteTime);
                }
                sp.Stop();

                if (mDoorClosed == false)
                {
                    throw new Exception($"离心启动前，关门超时");
                }
            }


          var min=   QC40.Read<ushort>(Num1, 3, 0x1050, 1).GetAwaiter().GetResult();
			TimeSpan cycleTime = duration;

             Log("Estimated QC40 cycle time is " + cycleTime.ToString());
			DateTime startTime = DateTime.Now;

			res=QC40.WriteCoil(new List<bool> { true }, Num1, 2079 - 1).GetAwaiter().GetResult(); 
            Thread.Sleep(waitWriteTime);
            res=QC40.WriteCoil(new List<bool> { false }, Num1, 2079 - 1).GetAwaiter().GetResult();
            if(res.Code<0) throw new Exception($"写入离心机启动命令失败");

            Stopwatch sp2 = new Stopwatch();
            sp2.Start(); 
            Thread.Sleep(2000);
            while (true)
            {
                PercentCompleteZeroTo100 = Math.Min((DateTime.Now - startTime).TotalSeconds /( cycleTime.TotalSeconds+15) * 100.0, 100.0); 
                PercentCompleteZeroTo100 = Math.Max(0.0, PercentCompleteZeroTo100);
                Thread.Sleep(2000);
                if (StopHasBeenRequested)
                {
                    break;
                }

                bool isSpinTimeOut = sp2.Elapsed.TotalSeconds > (duration.TotalSeconds * 60 + 100);
        
                if (!IsSpinning()|| isSpinTimeOut)
                {
                    Thread.Sleep(2000);
                    break;
                }
            }
            sp2.Stop();

            if (IsSpinning())
            {
                throw new Exception($"注意，离心时间到，离心机没有停止，请不要开门");
            }
        }

		public void OpenShield(int bucketIndex)
		{
			if (bucketIndex != 1 && bucketIndex != 2)
				throw new Exception("杯位序号设置不对，只允许 1 或 2");

			PercentCompleteZeroTo100 = -1.0;
			CheckStatusBeforeCommand();

            bool isArrived=false;

            if (bucketIndex==1)
			{
				 if(!P1Arrived()) 
				{
                    QC40.WriteCoil(new List<bool> { true }, Num1, 2053 - 1).GetAwaiter().GetResult();
					Thread.Sleep(waitWriteTime); 
                    QC40.WriteCoil(new List<bool> { false }, Num1, 2053 - 1).GetAwaiter().GetResult();
                }
			}
			else
			{
                if (!P2Arrived()) 
                {
                    QC40.WriteCoil(new List<bool> { true }, Num1, 2109- 1).GetAwaiter().GetResult();
                    Thread.Sleep(waitWriteTime); 
                    QC40.WriteCoil(new List<bool> { false }, Num1, 2109 - 1).GetAwaiter().GetResult();
                }
            }

            Stopwatch sp = new Stopwatch(); 
            sp.Start(); 
            while (sp.ElapsedMilliseconds < 5000)
            {
                if (bucketIndex == 1 && P1Arrived())
                {
                    isArrived=true; 
                    break;
                }
                if (bucketIndex == 2 && P2Arrived())
                {
                    isArrived = true;
                    break;
                } 
                Thread.Sleep(waitWriteTime);
            }
            sp.Stop();

			if(isArrived==false)
			{
				throw new Exception($"旋转 {bucketIndex} 杯超时"); 
            }

            if(IsDoorOpened()==false)
            {
                isArrived = false;
                QC40.WriteCoil(new List<bool> { true }, Num1, 2119 - 1).GetAwaiter().GetResult();
                Thread.Sleep(waitWriteTime);
                QC40.WriteCoil(new List<bool> { false }, Num1, 2119 - 1).GetAwaiter().GetResult();
                sp.Start();
                while (sp.ElapsedMilliseconds < 10000)
                {
                    if (IsDoorOpened())
                    {
                        isArrived = true;
                        break;
                    }
                    Thread.Sleep(waitWriteTime);
                }
                sp.Stop();
                if (isArrived == false)
                {
                    throw new Exception($"旋转 {bucketIndex} 杯到位，但是开门超时");
                }
            }
         
		}

        public void CloseShield()
        {
            PercentCompleteZeroTo100 = -1.0;
            CheckStatusBeforeCommand();

            QC40.WriteCoil(new List<bool> { true }, Num1, 2129 - 1).GetAwaiter().GetResult();
            Thread.Sleep(waitWriteTime);

            QC40.WriteCoil(new List<bool> { false }, Num1, 2129 - 1).GetAwaiter().GetResult();
        }

        public void OpenDoor1()
        {
            PercentCompleteZeroTo100 = -1.0;
            CheckStatusBeforeCommand();
			 

            QC40.WriteCoil(new List<bool> { true }, Num1, 2119 - 1).GetAwaiter().GetResult();
			Thread.Sleep(waitWriteTime);
            QC40.WriteCoil(new List<bool> { false }, Num1, 2119 - 1).GetAwaiter().GetResult();
        }

        public void CloseDoor1()
		{
			PercentCompleteZeroTo100 = -1.0;
		    CheckStatusBeforeCommand();

            QC40.WriteCoil(new List<bool> { true }, Num1, 2129-1).GetAwaiter().GetResult();
            Thread.Sleep(waitWriteTime);

            QC40.WriteCoil(new List<bool> { false }, Num1, 2129 - 1).GetAwaiter().GetResult();
        }

		public void VerifyIdle()
		{
			Thread.Sleep(1000);
			if (!IsStoped())
			{
				throw new InvalidOperationException("QC40 is not idle after returning from blocking command.");
			}
		}

		private void CheckStatusBeforeCommand()
		{
			if (!QC40.IsOpened)
			{
				throw new InvalidOperationException("Not connected to QC40.");
			}
            if (!IsStoped())
            {
				throw new InvalidOperationException("QC40 is not Idle.");
			}
		}

		public void Connect(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
		{
            if (QC40 != null)
            {
                try
                {
                    QC40.Close();
                }
                catch (Exception ex)
                {
                    Log("Error trying to close QC40:  " + ex.Message);
                }
            }
            Log("Instantiating QC40.");
            QC40 = new ModbusAscii(portName, baudRate, parity, dataBits, stopBits);
           var res= QC40.Open().GetAwaiter().GetResult(); 
            if (res.Code < 0) throw new Exception($"打开离心机串口{portName}失败");

            Log("QC40 Initialized.");
        }

		public void Disconnect()
		{
			if (QC40 != null)
			{
                QC40.Close();
                QC40 = null;
			}
		}

		public void Pause(bool isPaused)
		{
		}

		public void Stop()
		{
			StopHasBeenRequested = true;

			if (!QC40.IsOpened) return;
			 
           if(IsSpinning())
            {
				QC40.WriteCoil(new List<bool> { true }, Num1, 2089-1).GetAwaiter().GetResult();
                Thread.Sleep(waitWriteTime);
                QC40.WriteCoil(new List<bool> { false }, Num1, 2089 - 1).GetAwaiter().GetResult();
            }
		}

		public void Log(string message)
		{
			if (TraceLog != null)
			{
				TraceLog(message);
			}
		}

		protected virtual void OnCycleStatusUpdate(double percentCompleteZeroTo100)
		{
			if (this.CycleStatusUpdate != null)
			{
				this.CycleStatusUpdate(this, new CycleStatusUpdateEventArgument(percentCompleteZeroTo100));
			}
		}

		private bool IsSpinning()
		{  
            var res = QC40.Read<bool>(Num1, 2, 2169-1, 1).GetAwaiter().GetResult();

            if (res.Code < 0) throw new Exception("读取离心机运行状态失败"); 
            if (res.Datas != null && res.Datas.Count > 0 && res.Datas[0])
            { 
				return true;
            }
			return false;
        }

        private bool IsStoped()
        {
			bool stop = true;
			if(IsSpinning())
			{
                stop=false;  
			}
            else
            {
            }

          
            return stop;
        }

        private bool IsDoorOpened()
        {
            var res = QC40.Read<bool>(Num1, 2, 2173-1, 1).GetAwaiter().GetResult(); 
            if (res.Code < 0) throw new Exception("读取离心机门开到位状态失败");
            if (res.Datas != null && res.Datas.Count > 0 && res.Datas[0])
            {
                return true;
            }
            return false;
        }

        private bool IsDoorClosed()
        {
            var res = QC40.Read<bool>(Num1, 2, 2175-1, 1).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception("读取离心机门关到位状态失败");
            if (res.Datas != null && res.Datas.Count > 0 && res.Datas[0])
            {
                return true;
            }
            return false;
        }

        public bool P1Arrived()
        {
            var res = QC40.Read<bool>(Num1, 2, 2177-1, 1).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception("读取离心机1号杯到位状态失败");
            if (res.Datas != null && res.Datas.Count > 0 && res.Datas[0])
            {
                return true;
            }
            return false;
        }

        public bool P2Arrived()
        {
            var res = QC40.Read<bool>(Num1, 2, 2179-1, 1).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception("读取离心机2号杯到位状态失败");
            if (res.Datas != null && res.Datas.Count > 0 && res.Datas[0])
            {
                return true;
            }
            return false;
        }

        public ushort GetSpeed()
        {

            var res = QC40.Read<ushort>(Num1, 3, 0x11E0, 1).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception("读取离心机速度失败");
            return res.Datas[0];
        }

        public ushort GetCentrifugalForce()
        {
            var res = QC40.Read<ushort>(Num1, 3, 4358, 1).GetAwaiter().GetResult();
            if (res.Code < 0) throw new Exception("读取离心机离心力失败");
            return res.Datas[0];
        }
    }
}
