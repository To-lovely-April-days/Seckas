using BioFoundry.ApplicationManager.Instruments;
using HandyControl.Tools.Extension;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Centrifuge.Driver
{
    public class Driver
    {
        public ModBus ModBus;

        public bool StopHasBeenRequested;

        public Driver(string portName)
        {
            ModBus = new ModBus(portName);
        }

        /// <summary>
        /// 开门
        /// </summary>
        /// <param name="str"></param>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        public void OpenShield(string str)
        {
            if (str == "1")
            {
                //判断1号杯位状态
                if (GetNo1Status() == 0)
                {
                    RotatetoNo1();
                }

                //1号杯到位开门
                if (GetNo1Status() == 1)
                {
                    //不在开门状态执行开门命令
                    if (OpenShieldStatus() == 0)
                    {
                        ModBus.WriteSingleCoil(1, 0x0846, true);

                        Thread.Sleep(50);

                        //指令复位
                        ModBus.WriteSingleCoil(1, 0x0846, false);

                        Thread.Sleep(50);
                    }
                }
            }

            else
            {
                //判断2号杯位状态
                if (GetNo2Status() == 0)
                {
                    RotatetoNo2();
                }

                //2号杯到位开门
                if (GetNo2Status() == 1)
                {
                    //不在开门状态执行开门命令
                    if (OpenShieldStatus() == 0)
                    {
                        ModBus.WriteSingleCoil(1, 0x0846, true);

                        Thread.Sleep(50);

                        //指令复位
                        ModBus.WriteSingleCoil(1, 0x0846, false);

                        Thread.Sleep(50);
                    }
                }
            }


            //取得开门状态，确保开门到位
            while (OpenShieldStatus() == 0)
            {
                throw new InstrumentException("离心机开门未到位，请检查开门的状态！！！");
            }
        }

        /// <summary>
        /// 关门
        /// </summary>
        public void CloseShield()
        {
            ModBus.WriteSingleCoil(1, 0x0850, true);

            Thread.Sleep(50);
            //指令复位
            ModBus.WriteSingleCoil(1, 0x0850,false);

            Thread.Sleep(50);
            while (CloseShieldStatus() == 0)
            {
                throw new InstrumentException("离心机关门未到位，请检查关门的状态！！！");
            }
        }

        /// <summary>
        /// 旋转到一号杯
        /// </summary>
        public void RotatetoNo1()
        {
            ModBus.WriteSingleCoil(1, 0x0804, true);

            Thread.Sleep(50);

            //指令复位
            ModBus.WriteSingleCoil(1, 0x0804, false);

            Thread.Sleep(50);
            while (GetNo1Status() == 0)
            {
                throw new InstrumentException("一号杯未旋转到位，请检查二号杯的状态！！！");
            }
        }

        /// <summary>
        /// 旋转到二号杯
        /// </summary>
        public void RotatetoNo2()
        {
            ModBus.WriteSingleCoil(1, 0x083C, true);

            Thread.Sleep(50);

            ModBus.WriteSingleCoil(1, 0x083C, false);

            Thread.Sleep(50);
            while (GetNo2Status()==0)
            {
                throw new InstrumentException("二号杯未旋转到位，请检查二号杯的状态！！！");
            }
        }

        /// <summary>
        /// 启动
        /// </summary>
        public void Spin()
        {
            ModBus.WriteSingleCoil(1, 0x081E, true);

            Thread.Sleep(50);

            //指令复位
            ModBus.WriteSingleCoil(1, 0x081E, false);

            Thread.Sleep(50);
            while (RunStatus() == 0)
            {
                throw new InstrumentException("离心机未运行完毕,请谨慎操作！！！");
            }
        }

        /// <summary>
        /// 停止
        /// </summary>
        public void Stop()
        {
            this.StopHasBeenRequested = true;
            bool[] ss = ModBus.ReadCoils(1, 0x0846, 1);
            if (ss[0] == true)
            {
                ModBus.WriteSingleCoil(1, 0x0828, true);

                Thread.Sleep(50);
                //指令复位
                ModBus.WriteSingleCoil(1, 0x0828, false);

                Thread.Sleep(50);
                while (StopStatus() == 0)
                {
                    throw new InstrumentException("离心机未停止完成,请谨慎操作！！！");
                }
            }
            else
            {
                throw new InstrumentException("离心机未处于运行状态,请谨慎操作！！！");
            }
        }

        /// <summary>
        /// 取得1号杯到位状态
        /// </summary>
        /// <returns></returns>
        public int GetNo1Status()
        {
            int status = 0;
            bool[] ss = ModBus.ReadCoils(1, (ushort)(0x0800 + 128), 1);
            if (ss[0] == true)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }
            return status;
        }

        /// <summary>
        /// 取得2号杯到位状态
        /// </summary>
        /// <returns></returns>
        public int GetNo2Status()
        {
            int status = 0;
            bool[] ss = ModBus.ReadCoils(1, (ushort)(0x0800 + 130), 1);
            if (ss[0] == true)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }
            return status;
        }

        /// <summary>
        /// 取得开门状态
        /// </summary>
        /// <returns></returns>
        public int OpenShieldStatus()
        {
            int status = 0;
            bool[] ss = ModBus.ReadCoils(1, (ushort)(0x0800 +124), 1);
            if (ss[0] == true)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }
            return status;
        }

        /// <summary>
        /// 取得关门状态
        /// </summary>
        /// <returns></returns>
        public int CloseShieldStatus()
        {
            int status = 0;
            bool[] ss = ModBus.ReadCoils(1, (ushort)(0x0800 + 126), 1);
            if (ss[0] == true)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }
            return status;
        }

        /// <summary>
        /// 取得停止状态
        /// </summary>
        /// <returns></returns>
        public int StopStatus()
        {
            int status = 0;
            bool[] ss = ModBus.ReadCoils(1, (ushort)(0x0800 + 122), 1);
            if (ss[0] == true)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }
            return status;
        }

        /// <summary>
        /// 取得运行状态
        /// </summary>
        /// <returns></returns>
        public int RunStatus()
        {
            int status = 0;
            bool[] ss = ModBus.ReadCoils(1, (ushort)(0x0800 + 120), 1);
            if (ss[0] == true)
            {
                status = 1;
            }
            else
            {
                status = 0;
            }
            return status;
        }

        public void Pause(bool isPaused)
        {

        }

        /// <summary>
        /// 写入转速
        /// </summary>
        public void Speed(string str)
        {
            ModBus.WriteSingleRegister(str,1,0x11e0);
        }

        /// <summary>
        /// 写入运行时间
        /// </summary>
        public void Time(string str)
        {
            ModBus.WriteSingleRegister(str, 1, 0x1244);
        }
    }
}
