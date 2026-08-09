
using BioFoundry.Model.Models.RootTkey;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection.PortableExecutable; 

namespace BioFoundry.Model.Models
{
    /// <summary>
    /// layout实体
    /// </summary>
    [SugarTable("layouts")]
    public class LayoutEntity : RootEntityTkey<Guid>
    { 
        [Description("布局名称")]
        public string Name { get; private set; }
         
        [Description("实际长度 mm")]
        public double LengthInmm { get; private set; }
         
        [Description("实际宽度 mm")]
        public double WidthInmm { get; private set; }

         [Description("实像素长度 px")]
        public double LengthInpx { get; private set; }
         
        [Description("像素宽度 px")]
        public double WidthInpx { get; private set; }

        /// <summary>
        /// 台面内所有设备集合
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<InstrumentInstanceEntity> Instances { get; private set; } = new List<InstrumentInstanceEntity>();
 
    }
}
