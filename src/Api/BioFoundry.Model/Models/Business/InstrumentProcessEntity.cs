
using BioFoundry.Model.Enum;
using Org.BouncyCastle.Crypto;
using SqlSugar;
using System;
using System.ComponentModel;

namespace BioFoundry.Model.Models
{
    /// <summary>
    ///   工作单元里的 PlateProcess 里的 单个Process，相当于设1个Procedure
    /// </summary>
    [SugarTable("instrumentprocesses")]
    public class InstrumentProcessEntity : BaseProcess 
    {
        #region 属性   
        [Description("InstrumentProcess类型, Standard=0,  MultiPlate=1, GetPlate=2, Incubate=3,  ReturnPlate=4,  NonPlateProcess=5")]
        public ProcessCategory Category { get;private set; }
         
        [Description("固定调度")]
        public bool StaticallyScheduled { get; private set; }
         
        [Description("参数集合Id")]
        public  Guid? ParameterStrategyId { get; private set; }
         
        [Description("Process对应的ProcedureId")]
        public Guid ProcedureId { get; private set; }
     
        [Description("所在PlateProcess 的 Id")]
        public Guid ParentId { get; private set; }

        [SugarColumn(IsIgnore = true)]
        public PlateProcessEntity Parent { get; private set; }


        #endregion


    }



}
