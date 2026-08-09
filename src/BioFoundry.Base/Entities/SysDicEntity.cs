using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Entities
{ 
    [Table("SysDic")]
    public class SysDicEntity : BaseEntity
    { 
        /// <summary>
        /// 系统字典表---哪一种类型、K、V、Title
        /// </summary>
        [Column]
        public string SysDicType { get; set; }
        /// <summary>
        /// guid
        /// </summary>
        [Column]
        public string OptionsCode { get; set; }

        /// <summary>
        /// guid--多级
        /// </summary>
        [Column]
        public string ParentCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Column]
        public string OptionsKeys { get; set; }

        [Column]
        public string OptionsValue { get; set; }
        [Column]
        public string OptionsTitle { get; set; } 
        [Column]
        public string Order { get; set; } 
    }
}