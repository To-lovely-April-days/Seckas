using BioFoundry.ApplicationManager.CommonModels;
using BioFoundry.ApplicationManager.Robots;
using BioFoundry.Base.Common;
using HandyControl.Controls;
using JAKA.Zu.Driver.Common;
using jk;
using jkType;
using Microsoft.VisualBasic;
using NPOI.SS.Formula.Functions;
using NPOI.Util;
using NPOI.XSSF.Streaming.Values;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static jkType.JKTYPE;
using static NPOI.HSSF.Util.HSSFColor;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace JAKA.Zu.Driver
{
    internal class JAKARobot
    {
        private int robotHandler = -1; 
        private int NumAxes = 7;
        private int AutomaticMoveErrorRecoveryAttempts = 3; 
        private int GripperSensorInput; 
        private int TeachButtonInput;  
        public int IndicatorLightRedOutput { get; private set; }
        public int IndicatorLightGreenOutput { get; private set; }
        public int IndicatorLightBlueOutput { get; private set; }
        public int BuzzerOutput { get; private set; }
        public double ServoGripperClosedPosition { get; private set; }
        public int DefaultGripperShutdownState { get; private set; }

        private double[] MaxTravelAx; 
        private double[] MinTravelAx; 
        private double[] MaxVelAx; 
        private double[] MaxAccelAx;

        public byte ServoGripperAx { get; private set; }
        public bool RobotOnRail { get; private set; }
        private bool ServoGripper;
        private bool AutomaticMoveErrorRecoveryFailure;
        private bool AutomaticMoveErrorRecoveryUseButton = true;
        private bool AutomaticMoveErrorRecovery = false;
        private bool[] OutputLocked=new bool[16];
        private bool[] JogStopped = new bool[8];
        private bool[] MoveDone = new bool[8];
        private bool VelLimEnabled;

        public byte ShoulderAx { get; private set; }
        public byte ElbowAx { get; private set; }
        public byte WristAx { get; private set; }
        public byte RailAx { get; private set; }  
        public bool BusyInitializing
        {
            get
            {
                bool isStop=false; 
                int res= jakaAPI. is_in_pos(ref robotHandler, ref isStop);
                if(res==0 && isStop) //调用成功 且 机器人已经停止
                {
                    return false;    
                }

                //if (res == 0 && in_pos==false) //调用成功 且 机器人空闲
                //{
                //    return false;   //机器人空闲
                //}
                 
                return true;
            }
        }
        public bool Initialized
        {
            get
            {
                RobotStatus status = new RobotStatus(); ;  
                int res = jakaAPI.get_robot_status(ref robotHandler, ref status);
                if (res==0 && status.emergency_stop==0 && status.powered_on==1 && status.enabled==1)  //todo:注意此处要实际检查 这3个状态
                {
                    return true;
                }
                return false;
            }
        }


        private double _VelLimMax = 10.0;
        public double VelLimMax
        {
            get { return _VelLimMax; }
            set 
            {
                if ( value >100)
                {
                    _VelLimMax = 100.0;
                }
                else
                {
                    if (value < 0.1)
                    {
                        _VelLimMax = 0.1;
                    }
                    else
                    {
                        _VelLimMax = value;
                    }
                } 
            }
        }


        public JAKARobot()
        {
            InitializeSettings();
        }

        public Response Connect(string ip,int port=0)
        {
            Response res = new Response();  
            int result = jakaAPI.create_handler(ip.ToCharArray(), ref robotHandler);  
            if (result == 0)
            {
                res.IsSuccessed = false;
                jakaAPI.power_on(ref robotHandler);
                RobotState state=new RobotState();
                result = jakaAPI.get_robot_state(ref  robotHandler, ref state);
                
                if(state.poweredOn==1)
                {
                    jakaAPI.enable_robot(ref robotHandler);
                    res.IsSuccessed = true;
                }
                else
                { 
                    Stopwatch sw = new Stopwatch();
                    sw.Start();
                    while(sw.Elapsed.TotalMilliseconds<7000)
                    {
                        Thread.Sleep(50);
                        result = jakaAPI.get_robot_state(ref robotHandler, ref state);
                        if (state.poweredOn == 1)
                        {
                            sw.Stop();
                            jakaAPI.enable_robot(ref robotHandler);
                            res.IsSuccessed = true;
                            break;
                        } 
                    }
                }
                 
                result= jakaAPI.collision_recover(ref robotHandler);

                result = jakaAPI.set_rapidrate(ref robotHandler, 1.0); //设置机器人运行倍率

            }
            else
            {
                res.IsSuccessed=false;
                res.Message = $"  JAKA Robot<{ip}> is not connected to the host computer:{CommonHelper.GetReturnType(result)}";
            }
            return res;
        }
        public Response Initial()
        {
            Response res = new Response();
            int result =-1;
            if (robotHandler==-1)
            {
                res.IsSuccessed = false;
                res.Message = "No JAKA Robot  is connected to the host computer";
                return res;
            }
            else
            {
                result = jakaAPI.power_on(ref robotHandler); //机器人上电
                if (result != 0)
                {
                    res.IsSuccessed = false;
                    res.Message = " JAKA Robot  power on failly";
                    return res ;
                }
                
                result = jakaAPI.enable_robot(ref robotHandler);//机器人上使能
                if (result != 0)
                {
                    res.IsSuccessed = false;
                    res.Message = " JAKA Robot  enable failly";
                    return res;
                }

               result = jakaAPI.set_rapidrate(ref robotHandler,1.0); //设置机器人运行倍率
                if (result != 0)
                {
                    res.IsSuccessed = false;
                    res.Message = " JAKA Robot  set Rapidrate failly";
                    return res;
                }
            }

            return res;
        }

        public bool IsInitialized()
        {
            bool result = !BusyInitializing && Initialized;
           
            return result;
        }
       
        internal void InitializeSettings()
        {
            ShoulderAx =0; 
            ElbowAx = 1;
            WristAx = 2; 
            RailAx = 6;
            RobotOnRail = false;
            ServoGripper = true;
             
            //初始化OutputLocked
            //for (int i = 0; i < OutputLocked.GetLength(0); i++)
            //{
            //    for (int j = 0; j < OutputLocked.GetLength(1); j++)
            //    {
            //        OutputLocked[i, j] = false;
            //    }
            //}

        }

        public void ShutDown(bool DisableMotors = true)
        {
           
            try
            {
              //  if (erialPortBCR.IsOpen)   SerialPortBCR.Close();

                int res = 0; 
               
                SetOutput(BuzzerOutput, false);
                SetOutput(IndicatorLightRedOutput, false);
                SetOutput(IndicatorLightGreenOutput, false);
                SetOutput(IndicatorLightBlueOutput, false);
                //ShutdownCompleteEvent?.Invoke();
               
                if(DisableMotors)
                { 
                    jakaAPI.disable_robot(ref robotHandler);  //下使能
                    //jakaAPI. power_off(ref robotHandler);
                }
                jakaAPI. shut_down(ref robotHandler);
            }
            catch (Exception ex)
            {

            } 
             
        }
          
        
        public int GripperQueryGrippingPostion(ref float gripCurrentPostion)
        {
            int res = 0; 
            for (int i = 0; i < 3; i++)  //重试3次
            {
                 res = jakaAPI.get_analog_input(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 1, ref gripCurrentPostion); //夹爪当前位置 0 全开，255 全关 
                if (res == 0) break;
            }

            return res;
        }
 
        public int RobotDrag(bool isDrag)
        {
            if(Initialized)
            {
               return jakaAPI.drag_mode_enable(ref robotHandler, isDrag);
               //return  jakaAPI. is_in_drag_mode(ref robotHandler, ref  isDrag);
            }
            return -1;
        }

        public int ServoGripperOpen(float velocity, float force, float openPosition, bool WaitUntilDone)
        {
            int res = 0; 
            res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 0, 2304);  //控制寄存器 0x0900  有参控制模式，如果是无参控制模式 0X0300
            res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 1, (float)openPosition);  //位置寄存器
            res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 2, (float)(force * 256 + velocity));  //控制寄存器
            if (res != 0) return res;
             
            if (WaitUntilDone)
            {
                float curPos = 0f;

                for (int i = 0; i < 2; i++)
                {
                    Stopwatch sw = new Stopwatch();
                    sw.Start();
                    while (sw.Elapsed.TotalMilliseconds < 3000)
                    {
                        res = GripperQueryGrippingPostion(ref curPos);

                        if (res != 0) return res;

                        Thread.Sleep(50);
                        if (curPos < 10) break;  //0----10都认为打开了

                    }
                    if (curPos< 10)
                    {
                        break;
                    }
                    else //重新发关闭指令，因为有时候发一次不成功
                    {
                        res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 0, 2304);  //控制寄存器 0x0900  有参控制模式，如果是无参控制模式 0X0300
                        res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 1, (float)openPosition);  //位置寄存器
                        res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 2, (float)(force * 256 + velocity));  //控制寄存器
                    }
                    Thread.Sleep(50);
                }

                if (curPos >10) return (int)ReturnType.ERR_OpenGrip; 
            }

            return res;
        }

        public int ServoGripperClose(float velocity, float force, float closePosition, bool WaitUntilDone)
        {
            int res = 0;
            res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 0, 2304);  //控制寄存器 0x0900
            res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 1, (float)closePosition);  //位置寄存器
            res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 2, (float)(force * 256 + velocity));  //控制寄存器
            if (res != 0) return -1;

            if (WaitUntilDone)
            {
                float curPos = 0f;

                for (int i = 0; i < 2; i++)
                {
                    Stopwatch sw = new Stopwatch();
                    sw.Start();
                    while (sw.Elapsed.TotalMilliseconds < 6000)
                    {
                        Thread.Sleep(100);
                        res = GripperQueryGrippingPostion(ref curPos);

                        if (res != 0) return res;

                        if (curPos > 170) // >180 认为夹爪关闭了
                        {
                            break;
                        }
                        
                    }

                    if (curPos > 170)
                    {
                        break;
                    }
                    else //重新发关闭指令，因为有时候发一次不成功
                    {
                        res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 0, 2304);  //控制寄存器 0x0900
                        res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 1, (float)closePosition);  //位置寄存器
                        res = jakaAPI.set_analog_output(ref robotHandler, JKTYPE.IOType.IO_EXTEND, 2, (float)(force * 256 + velocity));  //控制寄存器
                    }
                }
                 
                Thread.Sleep(1000);
                if (curPos < 170)
                {
                    return (int)ReturnType.ERR_CloseGrip;
                }
            }

            return res;
        }
    
        public int MoveAbsoluteAllAxes(double[] CmdPos, double CmdVel, double CmdAccel, bool WaitUntilDone, ref int CalculatedMoveTimeMsec, bool SendEventWhenMoveDone,bool isLearn=true)
        {
            //todo:这里需要考虑 坐标数据转换 
            int res=0;
            if (isLearn)
            {
                JointValue joint_pos = new JointValue();
                joint_pos.jVal = CmdPos;

                CartesianPose cartesian_pose=new CartesianPose(); 
                res =  jakaAPI.kine_forward(ref robotHandler, ref  joint_pos, ref cartesian_pose);
                 
                if (res == 0)
                {
                    jakaAPI.linear_move(ref robotHandler, ref cartesian_pose, MoveMode.ABS, WaitUntilDone, CmdVel);
                }
            }
            else
            {
                JointValue joint_pos;//= new JointValue();
                joint_pos.jVal = CmdPos; 
               res= jakaAPI.joint_move(ref robotHandler, ref joint_pos, MoveMode.ABS, WaitUntilDone, CmdVel);
            }

            return res;

        }


        public int MoveSingleAxis(short Axis, double Position, double Vel, double Accel, bool WaitUntilDone, ref int CalculatedMoveTimeMsec , bool isRelativeMove )
        {
            //if (Vel > 5.0)
            //{
            //    Vel = 5.0;
            //}

            //if (Accel > 5.0)
            //{
            //    Accel = 5.0;
            //}

            int res = 0;
            int lastRes = 0;
            int retryCount = 0; 
            AutomaticMoveErrorRecoveryFailure = false;
            while (true)
            { 
                res = MoveSingleAxisPrivate(Axis, Position, Vel, Accel, WaitUntilDone, ref CalculatedMoveTimeMsec, isRelativeMove);
                if(res == 0) return 0;
                
                if (res != 0 && lastRes == 0)
                {
                    lastRes = res;
                }
                // （res!=0）如果移动指令出错 ，且 设置 出错不自动恢复  AutomaticMoveErrorRecovery == false，跳出循环
                if ((res != 0) & AutomaticMoveErrorRecovery == false)  
                {
                    break;
                }

                Thread.Sleep(1000); 
                if(AutomaticMoveErrorRecoveryUseButton)
                {
                    if (Initialized == false & retryCount > AutomaticMoveErrorRecoveryAttempts)
                    {
                        break;
                    }
                    string msg = "Automatic Move Error Recovery";

                    if (AutomaticMoveErrorReinitialize() != 0)
                    {
                        return lastRes;
                    } 
                } 
                retryCount++;
            }

            if (res != 0)
            {
                AutomaticMoveErrorRecoveryFailure = true;
                return lastRes;
            }

            return 0;
        }

        private int MoveSingleAxisPrivate(short Axis, double Position, double Vel, double Accel, bool WaitUntilDone, ref int CalculatedMoveTimeMsec , bool isRelativeMove=true )
        { 
            string msg = string.Empty;
            int  res = 0; // WarningIdleTimeCheck(); 
            JogStopped[Axis] = false; //Vel = Vel * MasterVelocityScale * 0.01; 
            if (!Initialized)
            { 
                return -100;
            }

            //if (!(Axis <= NumAxes && Axis >= 1) & (Axis != ServoGripperAx & ServoGripper))
            //{
            //    return -1;
            //}

            //if (Position > MaxTravelAx[Axis])
            //{
            //    if (!(Position - MaxTravelAx[Axis] < 0.1))
            //    {
            //       msg = $"Axis {Axis} , max. limit = {MaxTravelAx[Axis]}, min. limit = {MinTravelAx[Axis]}"; 
            //        return -1;
            //    }

            //    Position = MaxTravelAx[Axis];
            //}

            //if (Position < MinTravelAx[Axis])
            //{
            //    if (!(MinTravelAx[Axis] - Position < 0.1))
            //    {
            //        msg = $"Axis {Axis} , max. limit = {MaxTravelAx[Axis]}, min. limit = {MinTravelAx[Axis]}";
            //        return -1;
            //    }
            //    Position = MinTravelAx[Axis];
            //}


            //res = MotorGetCurrentPosition(Axis, ref curPosition);
            //if (res != 0) return res;

            //if (SendEventWhenMoveDone)
            //{
            //    // SendMoveAbsoluteSingleAxisDoneEvent = true;
            //}
             
            res = jakaAPI.jog(ref robotHandler, Axis, isRelativeMove ? MoveMode.INCR: MoveMode.ABS, CoordType.COORD_BASE, Vel, Position);
             
            bool istoped=false;
            while (res == 0 && istoped == false && WaitUntilDone)  //需考虑超时
            {
                res=  jakaAPI.is_in_pos(ref robotHandler, ref istoped);
                Thread.Sleep(50);
            } 
            return res;
        }


        private int AutomaticMoveErrorReinitialize()
        { 
            if (AutomaticMoveErrorRecoveryUseButton)
            {
                SetOutput( IndicatorLightRedOutput,   false);
                SetOutput( IndicatorLightGreenOutput, false);
                SetOutput( IndicatorLightBlueOutput, false);

                long tick = Environment.TickCount;
                bool lastEstopState = false; 
                bool flag = false;
                bool isTeachButtonPressed = false;
                RobotState robotState = new RobotState();
                while (! isTeachButtonPressed)  //示教按钮按下，退出循环，继续往后执行
                {
                    int res = jakaAPI.get_robot_state(ref robotHandler, ref robotState);
                    if (res != 0) return res; 

                    bool eStoped = robotState.estoped==1;
                    if(eStoped) //如果调用 AutomaticMoveErrorReinitialize方法时就已经按下了急停，做上升沿脉冲
                    {
                        lastEstopState = true;
                    }

                    if (eStoped && lastEstopState)  //如果调用时急停没按下，后面按下了急停，则方法直接返回-1，后面不执行
                    {
                        SetOutput(IndicatorLightRedOutput, true); 
                        return -1;
                    } 

                    res = ReadInput(TeachButtonInput, ref isTeachButtonPressed);
                    if (res != 0) return res;
                    

                    if (checked(Environment.TickCount - tick) > 1000)
                    {
                        if (flag)
                        { 
                            SetOutput( IndicatorLightRedOutput, true);
                            flag = false;
                        }
                        else
                        { 
                            SetOutput( IndicatorLightRedOutput, false);
                            flag = true;
                        }

                        tick = Environment.TickCount;
                    }

                    Thread.Sleep(50);
                }

                SetOutput(IndicatorLightRedOutput, false);
                SetOutput(BuzzerOutput, true); 
                Thread.Sleep(50);
                SetOutput( BuzzerOutput, false); 
            }

            //todo: 初始化处理，即复位处理   AutomaticRecoveryInProgress = true;

            return 0;
        }

        public int MotorGetCurrentPosition(short Axis, ref double Position)
        {  
            string msg;
            int res = 0;

            RobotStatus states = new RobotStatus();
            res = jakaAPI.get_robot_status(ref robotHandler, ref states);
            if (res != 0)
            {
                msg = $" Error querying motor position. {res}={CommonHelper.GetReturnType(res)} ";
                return res;
            }

            Position = states.cartesiantran_position[Axis]; 
            return res;
        }

        public int MotorGetAllJointPosition( ref double[] Position)
        {
            string msg;
            int res = 0; 
            RobotStatus states = new RobotStatus();
            res = jakaAPI.get_robot_status(ref robotHandler, ref states);
            if (res != 0)
            {
                msg = $" Error querying motor position. {res}={CommonHelper.GetReturnType(res)} ";
                return res;
            }

            Position = states.joint_position;
            return res;
        }

        public int SetOutput( int outputNumber, bool state, IOType ioType=IOType.IO_CABINET)
        {  
            int res=0;
            if (!OutputLocked[outputNumber])
            {
                 res = jakaAPI.set_digital_output(ref robotHandler, ioType, outputNumber, state);
                if (res != 0)
                {
                    string msg=$"Chanel ({outputNumber}) Error setting digital output. {res}={CommonHelper.GetReturnType(res)}";
                }
            } 
            return res;
        }

        private int LockOutput(bool Locked, int OutputNumber, bool State)
        {
            int res = 0;
            OutputLocked[OutputNumber] = false;
            if (Locked)
            {
                 res = SetOutput( OutputNumber, State);
              
                OutputLocked[OutputNumber] = true;
            } 
            return res;
        }

        public int ReadInput( int InputNumber, ref bool state, IOType ioType = IOType.IO_CABINET)
        { 

            int res = 0;
            res = jakaAPI.get_digital_input(ref robotHandler, ioType, InputNumber, ref state);
            if (res != 0)
            {
                string msg = $"Chanel ({InputNumber}) Error setting digital output. {res}={CommonHelper.GetReturnType(res)}";
            }
            return res;

        }

    }
}
