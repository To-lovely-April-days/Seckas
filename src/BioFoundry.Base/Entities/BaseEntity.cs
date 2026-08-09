using LinqToDB.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Entities
{
    public class BaseEntity 
    {
        /// <summary>
        /// 主键-自增
        /// </summary>
        [PrimaryKey,Identity]
        public int Id { get; set; }


        /// <summary>
        /// 通用字段
        /// </summary> 
        [Column(Order =-4)]
        public DateTime CreateTime { get; set; }
        [Column(Order = -3)]
        public string LastUpdateUser { get; set; }
        [Column(Order = -2)]
        public DateTime LastUpdateTime { get; set; }
        /// <summary>
        /// 逻辑删除
        /// </summary>
        [Column(Order = -1)]
        public bool IsDeleted { get; set; }
    }
}
