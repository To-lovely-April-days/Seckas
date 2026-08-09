using DocumentFormat.OpenXml.Spreadsheet;
using Sagian.IntegratedSolutions2005.Modules.BRT.Controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Biomek.Robotic.Transport.BRT
{

    public class BRTDriver : IDisposable
    {
        public void Log(string message)
        {
            if (this.TraceLog != null)
            {
                this.TraceLog(message);
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        private Action<string> TraceLog;

        //核心引用
        private BRTDeviceController control;

        public bool Connect(string PortName)
        {
            control.PortName = PortName;

            return control.Connect(); ;
        }

        public void Disconnect() => control.Disconnect();

        //初始化
        public bool Initialize()
        {
            return control.Initialize();
        }
        //Home位置
        public void Home()
        {
            control.Home();
        }

        public bool IsHomed() => control.IsHomed();

        /// <summary>
        /// 复位
        /// </summary>
        public void Prepare()
        {


        }
        public PhysicalPosition PutPlate(double openGripCM, int speed)
        {
            return control.PutPlate(openGripCM, speed);


        }

        public PhysicalPosition GripAndLift(int closeGripMC, int zMC, int speed)
        {
            return control.GripAndLift(closeGripMC, zMC, speed);
        }

        public PhysicalPosition RelativeMove(
     Axis axis,
     int deltaMotorCounts,
     int speed)
        {

            return control.RelativeMove(axis, deltaMotorCounts, speed);
        }



        public PhysicalPosition CoordinatedMove(PhysicalPosition position, int speed) => control.CoordinatedMove(position.Y_MC, position.Z_MC, position.Twist_MC, position.Grip_MC, speed);


        public PhysicalPosition AbsoluteMove(Axis axis, double cmOrDeg, int speed) => control.AbsoluteMove(axis, BRTConvert.CM_TO_MC(axis, cmOrDeg), speed);
    }
}
