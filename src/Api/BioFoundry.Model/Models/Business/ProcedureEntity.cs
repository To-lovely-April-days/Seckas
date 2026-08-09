using BioFoundry.Model.Models.RootTkey;
using Org.BouncyCastle.Crypto;
using SqlSugar;
using System;
using System.ComponentModel;

namespace BioFoundry.Model.Models
{
    /// <summary>
    ///  仪器流程，封装设备驱动时开放出来
    /// </summary>
    [SugarTable("procedures")]
    public class ProcedureEntity : RootEntityTkey<Guid>
    {
        #region 属性  
        [Description("流程名称")]
        public string ProcedureName { get; private set; }

        [SugarColumn(IsIgnore = true)]
        [Description("流程所属的仪器")]
        public InstrumentEntity Instrument { get; private set; }

        [Description("流程所属的仪器Id")]
        public Guid InstrumentId { get; private set; }
         

        #endregion
 
    }



}
