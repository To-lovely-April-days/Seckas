
using BioFoundry.Model.Models.RootTkey;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel; 

namespace BioFoundry.Model.Models
{
    /// <summary>
    /// 参数策略中间表，所有需要关联的参数都经过这个实体去对应 Parameters表
    /// </summary>
    [SugarTable("parameterstrategies")]
    public class ParameterStrategyEntity : RootEntityTkey<Guid>
    {
        #region 属性 


        [Description("参数集合名称")]
        public string Name { get;private set; }
         
        [Description("参数集合描述")]
        public string Description { get; private set; }
        [SugarColumn(IsIgnore = true)]
        public List<ParameterEntity> Parameters { get; private set; }=new List<ParameterEntity>();

        #endregion
         
    }


}
