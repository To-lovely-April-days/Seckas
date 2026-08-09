using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace JAKA.Zu.Driver.Common
{
    public enum ReturnType
    {
             ERR_SUCC= 0, //调用成功
             ERR_FUCTION_CALL_ERROR=2  ,//异常调用，调用接口异常，控制器不支持
             ERR_INVALID_HANDLER=-1,  //无效的控制句柄
             ERR_INVALID_PARAMETER=-2 , //无效的参数
             ERR_COMMUNICATION_ERR= -3 ,//通信连接错误 
             ERR_KINE_INVERSE_ERR = -4 ,//逆解失败
             ERR_EMERGENCY_PRESSED= -5 , //急停开关被按下
             ERR_NOT_POWERED =-6, //机器人未上电
             ERR_NOT_ENABLED =-7 ,//机器人未使能
             ERR_DISABLE_SERVOMODE= -8,//机器人没有进入 servo 模式
             ERR_NOT_OFF_ENABLE= -9 ,//机器人没有关闭使能
             ERR_PROGRAM_IS_RUNNING= -10 ,//程序正在运行，不允许操作
             ERR_CANNOT_OPEN_FILE= -11, //无法打开文件，文件不存在
             ERR_UnKnow=-100,  //未知错误
            ERR_OpenGrip=-110,  //夹爪打开失败 
            ERR_CloseGrip = -111,  //夹爪关闭失败 
    }

   
}
