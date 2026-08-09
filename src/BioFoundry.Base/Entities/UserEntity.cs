using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;
//using System.ComponentModel.DataAnnotations.Schema;

namespace BioFoundry.Base.Entities
{
    [Table("User")]
    public class UserEntity: BaseEntity
    { 
        [Column]
        public string UserName { get; set; }
        [Column]
        public string Password { get; set; }
        [Column]
        public string UserIcon { get; set; }
        [Column]
        public string RealName { get; set; }
        [Column]
        public string Role { get; set; }
        [Column]
        public string Phone { get; set; }
        [Column]
        public string Email { get; set; }
        [Column]
        public string Remark { get; set; }

        [Column]
        public bool IsDisabled { get; set; }
       
    }
}
