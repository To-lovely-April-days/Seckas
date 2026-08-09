using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Hitbot.Zarm.Driver
{
    public enum ReturnType
    {  
          正在执行其他指令_本次指令无效=0,
          本次指令生效_机械臂开始运动=1,
          设置速度小于等于零=2,
          未初始化=3,
          MOVEJ_运动模式下_目标点无法到达4,
          伺服未开启=6,
          MOVEL_运动方式下_存在中间过程点无法以机械臂当前姿态_手系_达到=76,
          加速度小于等于零=8,
          插补方式参数错误=9,
         移动方式错误=10,
         手机端在控制=11,
        传入参数NOT_A_NUMBER=101,
        发生碰撞_本次指令无效=102,
        轴发生复位_需要重新初始化_本次指令无效=103 
    }
}
 