
using BioFoundry.Model.Enum;
using Org.BouncyCastle.Crypto;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace BioFoundry.Model.Models
{

    /// <summary>
    ///   
    /// </summary>
    [SugarTable("plateprocesses")]
    public class PlateProcessEntity :BaseProcess
    {
        #region 属性  
         
        [Description("最大板数")]
        public int MaxNumberOfPlates { get; private set; }

        [Description("是否高优先级")]
        public bool IsPrimary { get; private set; }


        [Description("Process类型 0=Plate，1=Startup，2=Shutdown")]
        public ProcessType ProcessType { get; private set; }


        [Description("选择的耗材Id")]
        public Guid? SelectedLabwareId { get; private set; }
    
        [Description("所在的工作单元Process的Id")]
        public Guid ParentId { get; private set; }

        [SugarColumn(IsIgnore = true)]
        public WorkcellProcessEntity Parent { get; private set; }
        /// <summary>
        /// 子流程 
        [SugarColumn(IsIgnore = true)]
        public  List<InstrumentProcessEntity> SubProcesses { get; set; }=new List<InstrumentProcessEntity>();

        #endregion

 
    }



}
