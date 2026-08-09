using BioFoundry.Model.Enum;
using System.ComponentModel;
using BioFoundry.Model.Models.RootTkey;
using SqlSugar;

namespace BioFoundry.Model.Models
{
    [SugarTable("instruments")]
    public class InstrumentEntity : RootEntityTkey<Guid>
    {
        #region 属性  
        [Description("仪器名称")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Name { get;private set; }
         
        [Description("宽 mm")]
        [SugarColumn(IsNullable = true)]
        public double WidthInMillimeters { get; private set; }
         
        [Description("高 mm")]
        [SugarColumn(IsNullable = true)]
        public double HeithInMillimeters { get; private set; }
         
        [Description("长 mm")]
        [SugarColumn(IsNullable = true)]
        public double LengthInMillimeters { get; private set; }
         
        [Description("版本号")]
        [SugarColumn(Length = 50)]
        public string? AssemblyVersion { get; private set; }
         
        [Description("制造厂家")]
        public string? Manufacturer { get; private set; }
         
        [Description("描述")]
        public string? Description { get; private set; }
         
        [Description("仪器类型")]
        public InstrumentCategory Category { get; private set; }

        /// <summary>
        /// 流程集合
        /// </summary>
        [SugarColumn(IsIgnore =true)]
        public List<ProcedureEntity> Procedures { get; private set; } = new List<ProcedureEntity>();

        #endregion
 
    }


}
