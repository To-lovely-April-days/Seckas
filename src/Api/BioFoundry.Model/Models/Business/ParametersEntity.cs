
using BioFoundry.Model.Enum;
using BioFoundry.Model.Models.RootTkey;
using SqlSugar;
using System;
using System.ComponentModel; 

namespace BioFoundry.Model.Models
{
    /// <summary>
    /// 此实体不实现 ISoftDelete接口
    /// </summary>
    [SugarTable("parameters")]
    public class ParameterEntity : RootEntityTkey<Guid>
    {
        #region 属性 

        [Description("变量名称")]
        public string VariableName { get; private set; }

         [Description("数据类型  String, Number, Boolean")]
        public VariableType Type { get; private set; }

        [Description("初始值")]
        public string? InitialValue { get; private set; }
        
        [Description("基准值")]
        public string? BaseValue { get; private set; }
                  
        [Description("是否可以为空")]
        public bool CanBeEmpty { get; private set; } = true;
         
        [Description("允许是所有变量类型")]
        public bool AllowAllVariableTypes { get; private set; }
          
         
        [Description("参数集合ID")]
        public Guid StrategyId { get; private set; }

        #endregion
         

    }



}
