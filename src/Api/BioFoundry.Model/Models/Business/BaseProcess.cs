
using BioFoundry.Model.Models.RootTkey;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace BioFoundry.Model.Models
{
    public class BaseProcess : RootEntityTkey<Guid>
    {
        #region 属性  
        
       [Description("流程名称")]
        public string Name { get; private set; }
       
       [Description("优先级")]
        public double Priority { get; private set; }
         
        
       [Description("优先级排序")]
        public double AgeBy { get; private set; }

        
       [Description("是否进行优先级排序")]
        public bool AgePriority { get; private set; }
         
       [Description("只运行一次")]
        public bool OnlyRunOnce { get; private set; }
         
       [Description("机器人取料时间 s")]
        public double RobotGetTimeInSeconds { get; private set; }
         
       [Description("机器人放料时间")]
        public double RobotPutTimeInSeconds { get; private set; }
         
       [Description("执行时间")]
        public double ExecutionTimeSeconds { get; private set; }
         
       [Description("顺序")]
        public int Index { get; private set; }
           
       [Description("是否禁用")]
        public bool IsDisable { get; private set; }

        [Description("准备时预估值")]
        public string? ReadyEvaluationValue { get; private set; }

        [Description("跳过时预估值")]
        public string? SkipEvaluationValue { get; private set; }
        #endregion

       
    }
}