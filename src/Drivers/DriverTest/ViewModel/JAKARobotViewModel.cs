using DriverTest.Base;
using DriverTest.Model;
using Modbus.Device;
using Modbus.Serial;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using static DriverTest.Model.JKTYPE;

namespace DriverTest.ViewModel
{
   public class JAKARobotViewModel: NotifyBase
    {
        public SerialPort serialPort = new SerialPort();

        /// <summary>
        /// IModbusSerialMaster实例
        /// </summary>
        public ModbusSerialMaster modbusSerialMaster;


        public void ModBus(string PortName = "Com3")
        {
            //serialPort.PortName = PortName;
            //serialPort.BaudRate = 9600;
            //serialPort.Parity = Parity.Even;
            //serialPort.DataBits = 7;
            //serialPort.StopBits = StopBits.One;

            //serialPort.Open();

            //var masterAdapter = new SerialPortAdapter(serialPort);
            //modbusSerialMaster = ModbusSerialMaster.CreateAscii(masterAdapter);
        }


        public void TestHoldResgister()
        {
            // var res1 = modbusSerialMaster.ReadHoldingRegisters(1, 0x10DC, 1);
            //var res=  modbusSerialMaster.ReadHoldingRegisters(1, (ushort)(0x1000+ ModbusAddr), 1);

            //var res1 = modbusSerialMaster.ReadCoils(1, (ushort)(0x0800 + ModbusAddr), 1);
            //ModbusValue = (ushort)(res1[0] ? 1 : 0);
            //ModbusValue = res[0];
            //modbusSerialMaster.WriteSingleRegister(1, 0x11e0, Convert.ToUInt16(1200));
            //modbusSerialMaster.WriteSingleRegister(1, 0x1244, Convert.ToUInt16(5));
        }

        private ushort _ModbusValue;
        public ushort ModbusValue
        {
            get
            {
                return _ModbusValue;
            }
            set { _ModbusValue = value; this.NotifyChanged(); }
        }

        private ushort _ModbusAddr = 128;
        public ushort ModbusAddr
        {
            get
            {
                return _ModbusAddr;
            }
            set { _ModbusAddr = value; this.NotifyChanged(); }
        }



        private int robotHanlder;
        private bool isInit;

        private ObservableCollection<double> StepSizesPrivate = new ObservableCollection<double> { 0.1, 0.5, 1.0, 2.0, 5.0, 10.0, 20.0, 50.0, 100.0 };
        public ObservableCollection<double> StepSizes
        {
            get
            {
                return StepSizesPrivate;
            }
            set { StepSizesPrivate = value; this.NotifyChanged(); }
        }

        private double StepSizePrivate = 1.0;
        public double StepSize
        {
            get
            {
                return StepSizePrivate;
            }
            set { StepSizePrivate = value; this.NotifyChanged(); }
        }

        private string _IP="10.5.5.100"; 
        public string IP
        {
            get { return _IP; }
            set { _IP = value; this.NotifyChanged(); }
        }

        public CartesianTranModel CartesianPos { get; set; }=new CartesianTranModel();

        private double _Speed;
        public double Speed
        {
            get { return _Speed; }
            set { _Speed = value; this.NotifyChanged(); }
        }

        private string _Msg;
        public string Msg
        {
            get { return _Msg; }
            set { _Msg = value; this.NotifyChanged(); }
        }

        private string _ConnectStatus="Gray";
        public string ConnectStatus
        {
            get { return _ConnectStatus; }
            set { _ConnectStatus = value; this.NotifyChanged(); }
        }

        private string _PowerOnStatus = "Gray";
        public string PowerOnStatus
        {
            get { return _PowerOnStatus; }
            set { _PowerOnStatus = value; this.NotifyChanged(); }
        }

        private string _EnableStatus = "Gray";
        public string EnableStatus
        {
            get { return _EnableStatus; }
            set { _EnableStatus = value; this.NotifyChanged(); }
        }

        private double[] _JointValueModel = new double[6];
        public double[] JointValueModel
        {
            get { return _JointValueModel; }
            set { _JointValueModel = value; this.NotifyChanged(); }
        }

        private double[] _JointSetValueModel = new double[] { 0.5, 0.5, 0.5, 0.5, 0.5, 0.5};
        public double[] JointSetValueModel
        {
            get { return _JointSetValueModel; }
            set { _JointSetValueModel = value; this.NotifyChanged(); }
        }

        private double[] _CartesiantranModel = new double[6];
        public double[] CartesiantranModel
        {
            get { return _CartesiantranModel; }
            set { _CartesiantranModel = value; this.NotifyChanged(); }
        }

        private int _GripControlRegister=2304;
        public int GripControlRegister
        {
            get { return _GripControlRegister; }
            set { _GripControlRegister = value; this.NotifyChanged(); }
        }

        private int _GripParamControlRegister = 0x0B00;
        public int GripParamControlRegister
        {
            get { return _GripParamControlRegister; }
            set { _GripParamControlRegister = value; this.NotifyChanged(); }
        }

        private int _GripPostion=128;
        public int GripPostion
        {
            get { return _GripPostion; }
            set { _GripPostion = value; this.NotifyChanged(); }
        }

        private int _GripVel=255;
        public int GripVel
        {
            get { return _GripVel; }
            set { _GripVel = value; this.NotifyChanged(); }
        }

        private int _GripFore =254;
        public int GripFore
        {
            get { return _GripFore; }
            set { _GripFore = value; this.NotifyChanged(); }
        }

        private float _GripCurrentPostion = -1;
        public float GripCurrentPostion
        {
            get { return _GripCurrentPostion; }
            set { _GripCurrentPostion = value; this.NotifyChanged(); }
        }


        private CommandBase _InitRobotCommand;

        public CommandBase InitRobotCommand
        {
            get
            {
                if (_InitRobotCommand == null)
                {
                    _InitRobotCommand = new CommandBase();
                    _InitRobotCommand.DoExecute = new Action<object>(t =>
                    {
                        Msg = "";
                        int res = jakaAPI.create_handler(IP.ToCharArray(), ref robotHanlder);
                        Msg=Globals.GetReturnType(res); 
                        if(res == 0)
                        {
                            isInit=true;
                        }
                        else { isInit = false; }
                    });
                }

                return _InitRobotCommand;
            }
        }

        private CommandBase _PowerOnRobotCommand;
        public CommandBase PowerOnRobotCommand
        {
            get
            {
                if (_PowerOnRobotCommand == null)
                {
                    _PowerOnRobotCommand = new CommandBase();
                    _PowerOnRobotCommand.DoExecute = new Action<object>(t =>
                    {
                        Msg = "";
                        int res = jakaAPI.power_on(ref robotHanlder);
                        Msg = Globals.GetReturnType(res);

                    });
                }

                return _PowerOnRobotCommand;
            }
        }

        private CommandBase _PowerOffRobotCommand;
        public CommandBase PowerOffRobotCommand
        {
            get
            {
                if (_PowerOffRobotCommand == null)
                {
                    _PowerOffRobotCommand = new CommandBase();
                    _PowerOffRobotCommand.DoExecute = new Action<object>(t =>
                    {
                        Task.Run(() =>
                        {
                            Msg = "";
                            int res = jakaAPI.power_off(ref robotHanlder);
                            Msg = Globals.GetReturnType(res);
                        });

                    });
                }

                return _PowerOffRobotCommand;
            }
        }

        private CommandBase _EnableRobotCommand;
        public CommandBase EnableRobotCommand
        {
            get
            {
                if (_EnableRobotCommand == null)
                {
                    _EnableRobotCommand = new CommandBase();
                    _EnableRobotCommand.DoExecute = new Action<object>(t =>
                    {
                        Msg = "";
                        int res = jakaAPI.enable_robot(ref robotHanlder);
                        jakaAPI.set_rapidrate(ref robotHanlder, 0.6);
                        jakaAPI.set_user_frame_id(ref robotHanlder, 0); //建立坐标系
                        Msg = Globals.GetReturnType(res);

                    });
                }

                return _EnableRobotCommand;
            }
        }

        private CommandBase _DisableRobotCommand;
        public CommandBase DisableRobotCommand
        {
            get
            {
                if (_DisableRobotCommand == null)
                {
                    _DisableRobotCommand = new CommandBase();
                    _DisableRobotCommand.DoExecute = new Action<object>(t =>
                    {
                        Msg = "";
                        int res = jakaAPI.disable_robot(ref robotHanlder); 
                        Msg = Globals.GetReturnType(res);

                    });
                }

                return _DisableRobotCommand;
            }
        }

        private CommandBase _RunRobotCommand;
        public CommandBase RunRobotCommand
        {
            get
            {
                if (_RunRobotCommand == null)
                {
                    _RunRobotCommand = new CommandBase();
                    _RunRobotCommand.DoExecute = new Action<object>(t =>
                    {
                        if (EnableStatus == "Lime")
                        {
                            Msg = "";
                            int res = jakaAPI.program_run(ref robotHanlder);
                            Msg = Globals.GetReturnType(res);
                        } 
                    });
                }

                return _RunRobotCommand;
            }
        }
        private CommandBase _PauseRobotCommand;
        public CommandBase PauseRobotCommand
        {
            get
            {
                if (_PauseRobotCommand == null)
                {
                    _PauseRobotCommand = new CommandBase();
                    _PauseRobotCommand.DoExecute = new Action<object>(t =>
                    {
                        Msg = "";
                        if(EnableStatus=="Lime")
                        {
                            ProgramState programStatu=ProgramState.PROGRAM_IDLE;
                            jakaAPI.get_program_state(ref robotHanlder, ref programStatu);
                            if (programStatu == ProgramState.PROGRAM_PAUSED)
                            {  
                                int res = jakaAPI.program_resume(ref robotHanlder);
                                Msg = Globals.GetReturnType(res);
                            }
                            else
                            {
                                int res = jakaAPI.program_pause(ref robotHanlder);
                                Msg = Globals.GetReturnType(res);
                            }
                        }
                      

                    });
                }

                return _PauseRobotCommand;
            }
        }
        private CommandBase _StopRobotCommand;
        public CommandBase StopRobotCommand
        {
            get
            {
                if (_StopRobotCommand == null)
                {
                    _StopRobotCommand = new CommandBase();
                    _StopRobotCommand.DoExecute = new Action<object>(t =>
                    {
                      
                        if (EnableStatus == "Lime")
                        {
                            Msg = "";
                            int res = jakaAPI.program_abort(ref robotHanlder);
                            Msg = Globals.GetReturnType(res);
                        }
                    });
                }

                return _StopRobotCommand;
            }
        }
         
        private CommandBase _RobotLearnMoveCommand;
        public CommandBase  RobotLearnMoveCommand
        {
            get
            {
                if (_RobotLearnMoveCommand == null)
                {
                    _RobotLearnMoveCommand = new CommandBase();
                    _RobotLearnMoveCommand.DoExecute = new Action<object>(t =>
                    {
                        int res = 0;

                        //RobotState state = new RobotState();
                        //res = jakaAPI.get_robot_state(ref robotHanlder, ref state); 
                        //RobotStatus status = new RobotStatus();
                        //res = jakaAPI.get_robot_status(ref robotHanlder, ref status);

                        CartesianPose end_pos = new CartesianPose();

                        //end_pos.tran = new CartesianTran { x = 11, y = -13, z = 7 };
                        //end_pos.rpy = new Rpy { rx = 174, ry = -14, rz = 146 };

                        end_pos.tran = new CartesianTran { x = CartesianPos.X, y = CartesianPos.Y, z = CartesianPos.Z };
                        end_pos.rpy = new Rpy { rx = CartesianPos.Rx, ry = CartesianPos.Ry, rz = CartesianPos.Rz };
                        res = jakaAPI.linear_move(ref robotHanlder, ref end_pos, MoveMode.ABS, false, 50);

                        Msg = Globals.GetReturnType(res);

                        JKTYPE.JointValue j_pos;
                        j_pos.jVal = new double[6] { 0, 1, 1, 1, 0, 0 };
                        //关节运动  
                        // Console.WriteLine(jakaAPI.joint_move(ref i, ref j_pos, JKTYPE.MoveMode.ABS, true, 1));
                    });
                }

                return _RobotLearnMoveCommand;
            }
        }
     
        private CommandBase _RobotJointMoveCommand;
        public CommandBase RobotJointMoveCommand
        {
            get
            {
                if (_RobotJointMoveCommand == null)
                {
                    _RobotJointMoveCommand = new CommandBase();
                    _RobotJointMoveCommand.DoExecute = new Action<object>(t =>
                    {
                        int res = 0;

                        JointValue end_pos = new JointValue(); 
                        //end_pos.jVal= new double[6] { 0, 1, 1, 1, 0, 0 };
                        end_pos.jVal = JointSetValueModel;
                        res = jakaAPI.joint_move(ref robotHanlder, ref end_pos, MoveMode.ABS, false, 20);

                        Msg = Globals.GetReturnType(res);
                         
                    });
                }

                return _RobotJointMoveCommand;
            }
        }

        private CommandBase _JogCommand;
        public CommandBase JogCommand
        {
            get
            {
                if (_JogCommand == null)
                {
                    _JogCommand = new CommandBase();
                    _JogCommand.DoExecute = new Action<object>(t =>
                    {
                        if (EnableStatus == "Gray") return;

                        string axis= t.ToString().Replace(" ","");
                        int res = 0;
                        double dis = 0;
                        switch (axis)
                        {
                            case "X+":
                                {
                                  res=  jakaAPI. jog(ref robotHanlder, 0,   MoveMode.INCR, CoordType.COORD_BASE,20, StepSize);
                                   
                                    break;
                                }
                            case "X-":
                                {
                                    res = jakaAPI.jog(ref robotHanlder, 0, MoveMode.INCR, CoordType.COORD_BASE, 20, -1*StepSize);
                                    break;
                                }
                            case "Y+":
                                {
                                    jakaAPI.jog(ref robotHanlder, 1, MoveMode.INCR, CoordType.COORD_BASE, 20, StepSize);
                                    break;
                                }
                            case "Y-":
                                {
                                    jakaAPI.jog(ref robotHanlder, 1, MoveMode.INCR, CoordType.COORD_BASE, 20, -1* StepSize);
                                    break;
                                }
                            case "Z+":
                                {
                                    jakaAPI.jog(ref robotHanlder, 2, MoveMode.INCR, CoordType.COORD_BASE, 20, StepSize);
                                    break;
                                }
                            case "Z-":
                                {
                                    jakaAPI.jog(ref robotHanlder, 2, MoveMode.INCR, CoordType.COORD_BASE, 20, -1 * StepSize);
                                    break;
                                }
                            case "Rx+":
                                {
                                    jakaAPI.jog(ref robotHanlder, 3, MoveMode.INCR, CoordType.COORD_BASE, 20, StepSize);
                                    break;
                                }
                            case "Rx-":
                                {
                                    jakaAPI.jog(ref robotHanlder, 3, MoveMode.INCR, CoordType.COORD_BASE, 20, -1 * StepSize);
                                    break;
                                }

                            case "Ry+":
                                {
                                    jakaAPI.jog(ref robotHanlder, 4, MoveMode.INCR, CoordType.COORD_BASE, 20, StepSize);
                                    break;
                                }
                            case "Ry-":
                                {
                                    jakaAPI.jog(ref robotHanlder, 4, MoveMode.INCR, CoordType.COORD_BASE, 20, -1 * StepSize);
                                    break;
                                }

                            case "Rz+":
                                {
                                    jakaAPI.jog(ref robotHanlder, 5, MoveMode.INCR, CoordType.COORD_BASE, 20, StepSize);
                                    break;
                                }
                            case "Rz-":
                                {
                                    jakaAPI.jog(ref robotHanlder, 5, MoveMode.INCR, CoordType.COORD_BASE, 20, -1 * StepSize);
                                    break;
                                }
                        }
                        Debug.WriteLine(res);
                        Msg = res.ToString();
                    });
                }

                return _JogCommand;
            }
        }

        private CommandBase _GripParamMoveCommand;
        public CommandBase GripParamMoveCommand
        {
            get
            {
                if (_GripParamMoveCommand == null)
                {
                    _GripParamMoveCommand = new CommandBase();
                    _GripParamMoveCommand.DoExecute = new Action<object>(t =>
                    {
                        int res = 0;
                         res=   jakaAPI.set_analog_output(ref robotHanlder, JKTYPE.IOType.IO_EXTEND, 0,(float)GripControlRegister);  //控制寄存器
                        Msg = res.ToString();
                    });
                }

                return _GripParamMoveCommand;
            }
        }

        private CommandBase _GripEnableCommand;
        public CommandBase GripEnableCommand
        {
            get
            {
                if (_GripEnableCommand == null)
                {
                    _GripEnableCommand = new CommandBase();
                    _GripEnableCommand.DoExecute = new Action<object>(t =>
                    {
                        int res = jakaAPI.set_analog_output(ref robotHanlder, JKTYPE.IOType.IO_EXTEND, 0, (float)GripControlRegister);  //控制寄存器

                        float aoValue = 0;
                        // res = jakaAPI.get_analog_output(ref robotHanlder, JKTYPE.IOType.IO_EXTEND, 0, ref aoValue);  //控制寄存器

                        Msg = $"res:{res}-{Globals.GetReturnType(res)}, ao:{aoValue}";
                    });
                }

                return _GripEnableCommand;
            }
        }

        private CommandBase _GripParamEnableCommand;
        public CommandBase GripParamEnableCommand
        {
            get
            {
                if (_GripParamEnableCommand == null)
                {
                    _GripParamEnableCommand = new CommandBase();
                    _GripParamEnableCommand.DoExecute = new Action<object>(t =>
                    {
                        int res = jakaAPI.set_analog_output(ref robotHanlder, JKTYPE.IOType.IO_EXTEND, 0, (float)GripParamControlRegister);  //控制寄存器

                        float aoValue = 0;
                        // res = jakaAPI.get_analog_output(ref robotHanlder, JKTYPE.IOType.IO_EXTEND, 0, ref aoValue);  //控制寄存器

                        Msg = $"res:{res}-{Globals.GetReturnType(res)}, ao:{aoValue}";
                    });
                }

                return _GripParamEnableCommand;
            }
        }


        public JAKARobotViewModel()
        {
            ModBus();
            Task.Run(async () =>
            { 
                RobotStatus status = new RobotStatus();
                JointValue jointValue = new JointValue();
                while (true)
                {
                    TestHoldResgister();
                    await Task.Delay(500);

                    if(isInit)
                    {
                        ConnectStatus = "Lime"; 

                        jakaAPI.get_joint_position(ref robotHanlder, ref jointValue); 
                       int res= jakaAPI.get_robot_status(ref robotHanlder, ref status);
                        PowerOnStatus = status.powered_on == 1 ? "Lime" : "Gray";
                        EnableStatus = status.enabled == 1 ? "Lime" : "Gray";
                        JointValueModel = status.joint_position;
                        CartesiantranModel= status.cartesiantran_position;

                        if (res == -3)
                        {
                            Globals.ConnectStatusColor = "Red";
                        }
                        else
                        {
                            Globals.ConnectStatusColor = "Lime";
                        }


                        float curPos = -1;
                        jakaAPI. get_analog_input(ref robotHanlder, JKTYPE.IOType.IO_EXTEND, 1, ref curPos); //位置

                        GripCurrentPostion = curPos; 
                        Thread.Sleep(2000);

                        


                        // @brief 笛卡尔空间位置数据类型 
                        //public struct CartesianTran
                        //{
                        //      public double x; ///< x 轴坐标，单位 mm
                        //    public double y; ///< y 轴坐标，单位 mm
                        //    public double z; ///< z 轴坐标，单位 mm
                        //};

                        // 欧拉角姿态数据类型
                        //public struct Rpy
                        //{
                        //    public double rx; ///< 绕固定轴 X 旋转角度，单位：rad
                        //    public double ry; ///< 绕固定轴 Y 旋转角度，单位：rad
                        //    public double rz; ///< 绕固定轴 Z 旋转角度，单位：rad
                        //};

                        //@brief 笛卡尔空间位姿类型 
                        //public struct CartesianPose
                        //{
                        //    public CartesianTran tran; ///< 笛卡尔空间位置
                        //    public Rpy rpy; ///< 笛卡尔空间姿态
                        //};
                    }
                    else
                    { 
                        ConnectStatus = PowerOnStatus=EnableStatus=  "Gray";
                    }
                } 
            });

        }
         



        public void Dispose()
        {
            if(robotHanlder>0)
            jakaAPI. destory_handler(ref robotHanlder);
        }
    }
}
