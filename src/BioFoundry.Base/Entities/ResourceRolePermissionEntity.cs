using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqToDB.Mapping;
//using System.ComponentModel.DataAnnotations.Schema;

namespace BioFoundry.Base.Entities
{
    [Table("ResourceRolePermission")]
    public class ResourceRolePermissionEntity : BaseEntity
    {
        //-此资源 的key
        [Column]
        public string ResKey { get; set; }
        ////-此资源 的类型---系统小、暂时不区分类型
        //[Column]
        //public string ResType { get; set; }
        //-此资源 的备注
        [Column]
        public string ResMemo { get; set; }

        //管理员-针对此资源 是否有权限
        [Column]
        public bool AdministratorEnable { get; set; }

        //操作技术人员-针对此资源 是否有权限
        [Column]
        public bool TechnicianEnable { get; set; }

        //通用账户-针对此资源 是否有权限
        [Column]
        public bool CommonUserEnable { get; set; }

   

     
         
    }
}
