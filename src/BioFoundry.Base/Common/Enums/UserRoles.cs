using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common.Enums
{
    public enum UserRoles
    { 
       /// <summary>
       /// 管理员--含默认账户、厂家、客户管理人员等
       /// </summary>
        Administrator,
        /// <summary>
        /// 操作技术人员
        /// </summary>
        Technician,
        /// <summary>
        /// 通用账户
        /// </summary>
        CommonUser
    }
}
