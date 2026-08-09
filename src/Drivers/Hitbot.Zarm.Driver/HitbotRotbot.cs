using System.Diagnostics;
using System.Threading;
using System;
using TcpserverExDll;
using ControlBeanExDll;
using BioFoundry.ApplicationManager.Instruments;
using System.Threading.Tasks;
using BioFoundry.ApplicationManager.Utilities;

namespace Hitbot.Zarm.Driver
{
    internal class HitbotRotbot
    {
        private ControlBeanEx conExRobot;
        private bool mStoped = true;
        private Task MonitorStopTask = null;
        CancellationTokenSource cts = null;
        public double ServoGripperClosedPosition { get; private set; }
        public int DefaultGripperShutdownState { get; private set; }
        public ControlBeanEx RobotHandler { get { return conExRobot; } }
         
        public bool RobotOnRail { get; private set; }
        public byte ShoulderAx { get; private set; }
        public byte ElbowAx { get; private set; }
        public byte WristAx { get; private set; }
        public byte RotationAx { get; private set; }  

        public byte RailAx { get; private set; }
         
        public bool Initialized
        {
            get
            {
                if(conExRobot==null)
                {
                    return false;
                }

                conExRobot.get_scara_param();
                int jointStatus = 0;
            
               if ( conExRobot.communicate_success && conExRobot.initial_finish && conExRobot.move_flag == false)
                {
                    return true;
                }
                return false;
            }
        }


        private double _LearnVelocity = 50.0;
        public double LearnVelocity
        {
            get { return _LearnVelocity; }
            set
            {
                if (value >200)
                {
                    _LearnVelocity = 200.0;
                }
                else
                {
                    if (value < 10)
                    {
                        _LearnVelocity = 10.0;
                    }
                    else
                    {
                        _LearnVelocity = value;
                    }
                }
            }
        }

        private double _JointVelocity = 0.2;
        public double JointVelocity
        {
            get { return _JointVelocity; }
            set
            {
                if (value > 6)
                {
                    _JointVelocity = 6.0;
                }
                else
                {
                    if (value < 0)
                    {
                        _JointVelocity = 0.01;
                    }
                    else
                    {
                        _JointVelocity = value;
                    }
                }
            }
        }

        public HitbotRotbot()
        {
            InitializeSettings();
        }
         
        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="robotId">机器人ID</param>
        /// <param name="stopInputNo"></param>
        /// <param name="needStopScanInput"></param>
        /// <returns></returns>
        /// <exception cref="InstrumentException"></exception>
        public int Connect(int  robotId=2,int stopInputNo=0, bool needStopScanInput = true)
        {
            int res = -1;
            mStoped = true;
            if (conExRobot !=null)
            {
           }

            TcpserverEx.net_port_initial();
            conExRobot = TcpserverEx.get_robot(robotId);
            if (conExRobot.is_connected())
            {
                 res = conExRobot.initial(5, 240); 
                if (res == 1)
                {
                    res = conExRobot.unlock_position();
                    conExRobot.set_cooperation_fun_state(true) ;  //设置协作模式，协作模式碰撞会停止
                    conExRobot.new_set_acc(30, 30, 30, 30); //设置加速度
                     
                    res=  conExRobot.set_stop_io(stopInputNo, 0);  
              
                }
                else
                {
                    throw new InstrumentException($"机器人(Id={robotId})初始化失败, 返回值：{res}");
                } 
            } 
            return res;
        }
         
        internal void InitializeSettings()
        {
            ShoulderAx =1;
            ElbowAx = 2;
            WristAx = 3;
            RotationAx = 4; 
           RobotOnRail = false; 
        }

        public int Home(int axisNo)
        {
            if(conExRobot !=null)   //Initialized
            {
                conExRobot.joint_home(axisNo);
                return 0;
            }
            else
            {
                return -1;
            }
        }
        

        public int HomeAll()
        {
            for (int i = 1; i < 5; i++)
            {
              int res=  Home(1);
                if (res !=0)
                    return res;
            }
            return 0;
        }

        public void ShutDown(bool DisableMotors = true)
        {
            if(conExRobot !=null)
            {
                conExRobot.new_stop_move();
                mStoped = true;
                conExRobot = null;
            }
           if (DisableMotors)
            {
               
            }
           
        }

        /// <summary>
        /// 停止
        /// </summary>
        public void Stop( )
        {
            if (conExRobot != null)
            {
                conExRobot.new_stop_move();  
                mStoped = true;
            }
        }

    /// <summary>
    /// 暂停
    /// </summary>
    /// <param name="isPaused"></param>
        public void Pause(bool isPaused)
        { 
        }

        public bool GripperQueryGrippingPostion(ref float gripCurrentPostion)
        { 
            int[] resIns = new int[2];
            resIns[0] = conExRobot.get_digital_in(12);
            resIns[1] = conExRobot.get_digital_in(13);

            if (resIns[0] == 0 && resIns[1] == 1)
            {
                return true;
            }
          
            return false;
        }

        public int RobotDrag(bool isDrag)
        {
            if (Initialized)
            {
                bool res = conExRobot.set_drag_teach(isDrag);
                return res == true ? 0 : -1; 
            }
            return -1;
        }
         

        public int ServoGripperOpen(double velocity, double fore, double openPosition, bool WaitUntilDone)
        {
            bool ret = false;
 
            if (openPosition > 500 && openPosition < 650)
            {
                ret = conExRobot.set_digital_out(12, true);  //
            }
            else
            {
                ret = conExRobot.set_digital_out(13, true);
            }



            if (ret == false) return -1;

            if (WaitUntilDone)
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();

                int[] resIns = new int[2];
                while (sw.Elapsed.TotalMilliseconds < 5000)
                {
                    Thread.Sleep(50);
                    resIns[0] = conExRobot.get_digital_in(12); 
                    resIns[1] = conExRobot.get_digital_in(13); 

                    if (resIns[0] == 1 && resIns[1] == 0)
                    {
                        break;
                    }
                }

                if (resIns[0] == 0 && resIns[1] == 1)
                {
                    throw new Exception("夹爪打开失败");
                    // return (int)ReturnType.ERR_OpenGrip;
                }
            }

            return 0;
        }

        public int ServoGripperClose(float velocity, double fore, float closePosition, bool WaitUntilDone)
        {
            bool ret = conExRobot.set_digital_out(12, false);
            ret = conExRobot.set_digital_out(13, false);

            if (ret == false) return -1;

            if (WaitUntilDone)
            {
                Thread.Sleep(100);
                Stopwatch sw = new Stopwatch();
                sw.Start();

                int[] resIns = new int[2];
                while (sw.Elapsed.TotalMilliseconds < 5000)
                {
                    Thread.Sleep(50);
                    resIns[0] = conExRobot.get_digital_in(12);
                    resIns[1] = conExRobot.get_digital_in(13);

                    if (resIns[0] == 0 && resIns[1] == 1)
                    {
                        return 0;
                    }

                    //todo: 暂时把空夹也认为没问题，即夹爪关闭了，但是没夹到东西认为OK
                    if (resIns[0] == 1 && resIns[1] == 0)
                    {
                        return 0;
                    }
                }

                if (resIns[0] == 1 || resIns[1] == 0)
                {
                    return -1;
                }
            }

            return 0;
        }




        public int MoveAbsoluteAllAxes(double[] CmdPos, double Vel, double Accel, bool WaitUntilDone, ref int CalculatedMoveTimeMsec, bool SendEventWhenMoveDone, bool isLearn = true)
        {
           if (conExRobot == null) return -1;

            mStoped = false;
            LearnVelocity = Vel;
            JointVelocity = Accel;
            int res = -1;
            conExRobot.get_scara_param();
            if (isLearn)
            { 
                res=conExRobot.movel_xyz((float)CmdPos[0], (float)CmdPos[1], (float)CmdPos[2], (float)CmdPos[3], (float)LearnVelocity);
            }
            else
            {
               res= conExRobot.new_movej_xyz_lr((float)CmdPos[0], (float)CmdPos[1], (float)CmdPos[2], (float)CmdPos[3], (float)LearnVelocity, 0, (int)CmdPos[4]);
            }
          
            if ( res == 1) 
            {
              int st= conExRobot.wait_stop() ? 0 :-1;

                var t = DateTime.Now.AddSeconds(5);
                while (st == 0)  //需考虑超时
                {
                    var isReached= conExRobot.is_robot_goto_target();
                    if(isReached)
                    {
                        mStoped = true;
                        return 0;
                    }
                    if (TimeOutHelper.IsTimeOut(t))
                    {
                        return -1;
                    }
                   Thread.Sleep(50);
                }
            } 

            return res==1 ? 0 : -1;

        }
   
        /// 关节模式单轴运行
       public int MoveSingleAxis(short Axis, double Position, double Vel, double Accel, bool WaitUntilDone, ref int CalculatedMoveTimeMsec, bool isRelativeMove = true)
        {
            int res = -1; // WarningIdleTimeCheck(); 
            if (!Initialized || Axis > 4)
            {
                return -1;
            }

            LearnVelocity = Vel;
            JointVelocity = Accel;

            conExRobot.get_scara_param();
            if (isRelativeMove)
            {
                switch (Axis)
                {
                    case 1:
                        res = conExRobot.new_movej_xyz_lr(conExRobot.x + (float)Position, conExRobot.y, conExRobot.z, conExRobot.rotation, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                    case 2:
                        res = conExRobot.new_movej_xyz_lr(conExRobot.x, conExRobot.y + (float)Position, conExRobot.z, conExRobot.rotation, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                    case 3:
                        res = conExRobot.new_movej_xyz_lr(conExRobot.x, conExRobot.y, conExRobot.z + (float)Position, conExRobot.rotation, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                    case 4:
                        res = conExRobot.new_movej_xyz_lr(conExRobot.x, conExRobot.y, conExRobot.z, conExRobot.rotation + (float)Position, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                }
            }
            else
            {
                switch (Axis)
                {
                    case 0:
                        res = conExRobot.new_movej_xyz_lr((float)Position, conExRobot.y, conExRobot.z, conExRobot.rotation, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                    case 1:
                        res = conExRobot.new_movej_xyz_lr(conExRobot.x, (float)Position, conExRobot.z, conExRobot.rotation, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                    case 2:
                        res = conExRobot.new_movej_xyz_lr(conExRobot.x, conExRobot.y, (float)Position, conExRobot.rotation, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                    case 3:
                        res = conExRobot.new_movej_xyz_lr(conExRobot.x, conExRobot.y, conExRobot.z, (float)Position, (float)LearnVelocity, 0, conExRobot.get_lr());
                        break;
                }
            }

            if (WaitUntilDone && res == 1)
            {
                res = conExRobot.wait_stop() ? 0 : -1;
                var t = DateTime.Now.AddSeconds(5);
                while (res == 0)  //需考虑超时
                {
                    var isReached = conExRobot.is_robot_goto_target();
                    if (isReached)
                    {
                        mStoped = true;
                        return 0;
                    }
                    if (TimeOutHelper.IsTimeOut(t))
                    {
                        return -1;
                    }
                    Thread.Sleep(50);
                }
            }

            return res;
        }

        public int MotorGetCurrentPosition(string Axis, ref double Position)
        { 
            int res =-1;

            if (string.IsNullOrEmpty(Axis) || conExRobot ==null) return res;

            string curAxis=Axis.Trim().ToUpper();
           conExRobot.get_scara_param(); 

            if (Axis=="X")
            {
                Position = conExRobot.x;  //x
            }
            else if (Axis == "Y")
            {
                Position = conExRobot.y;
            }
            else if (Axis == "Z")
            {
                Position = conExRobot.z;
            }
            else if (Axis == "ROTATION")
            {
                Position = conExRobot.rotation;
            }
            else if (Axis == "HAND")
            {
                Position = conExRobot.get_lr();
            }  
            return 0;
        }

        public int MotorGetCurrentPosition(short Axis, ref double Position)
        {
            int res = -1;

            if (conExRobot == null) return res;
           conExRobot.get_scara_param();

            if (Axis == ShoulderAx)
            {
                Position = conExRobot.x; 
            }
            else if (Axis == ElbowAx)
            {
                Position = conExRobot.y;
            }
            else if (Axis == WristAx)
            {
                Position = conExRobot.z;
            }
            else if (Axis == RotationAx)
            {
                Position = conExRobot.rotation;
            }
            else if (Axis ==5) 
            {
                Position = conExRobot.get_lr();
            }
          
            return 0;
        }

        public int MotorGetAllJointPosition(ref double[] Position)
        { 
            int res = 0;
            Position=new double[6];
           conExRobot.get_scara_param();

            Position[0] = conExRobot.x; 
            Position[1] = conExRobot.y;
            Position[2] = conExRobot.z;
            Position[3] = conExRobot.rotation;
            Position[4] = conExRobot.get_lr();
            //Position[5] = conExRobot.real_angle2;

            return res;
        }



    }
}
