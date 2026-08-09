using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;
//using System.ComponentModel.DataAnnotations.Schema;

namespace BioFoundry.Base.Entities
{
    [Table("Menu")]
    public class MenuEntity: BaseEntity
    {
        [Column]
        public int MenuId { get; set; }
        [Column]
        public string MenuHeader { get; set; }
        [Column]
        public string TargetView { get; set; }
        [Column]
        public int ParentId { get; set; }
        [Column]

        public string MenuIcon { get; set; }
        [Column]
        public int Index { get; set; }
        [Column]
        public int MenuType { get; set; }
        [Column]
        public int State { get; set; }
    }
}
