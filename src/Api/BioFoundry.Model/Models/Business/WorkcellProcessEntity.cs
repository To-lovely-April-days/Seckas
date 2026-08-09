
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BioFoundry.Model.Models
{

    /// <summary>
    ///  工作单元流程（WorkcellProcessEntity-->PlateProcessEntity-->InstrumentProcessEntity）
    /// </summary>
    [SugarTable("workcellprocesses")]
    public class WorkcellProcessEntity : BaseProcess
    {
        #region 属性   

        [Description("启用死锁检测")]
        public bool EnableDeadlockDetection { get; private set; }

        [Description("启用死锁预防")]
        public bool EnableDeadlockPrevention { get; private set; }

        [Description("启用死锁解决")]
        public bool EnableDeadlockResolution { get; private set; }

        [Description("死锁超时时间（s）")]
        public double DeadlockInactivityTimeoutInSeconds { get; private set; } = 60;

        [SugarColumn(IsIgnore = true)]
        public List<PlateProcessEntity> SubProcesses { get; private set; } = new List<PlateProcessEntity>();

        #endregion
         
    }



}
