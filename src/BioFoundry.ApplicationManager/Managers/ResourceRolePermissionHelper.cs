using BioFoundry.Base.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers
{
    public static class ResourceRolePermissionHelper
    {
        public static List<string> GetRoleHavePermissionResList(UserRoles userRoles)
        {
            List<string> ret = new List<string>();
            switch (userRoles)
            {
                case UserRoles.Administrator:
                    ret = SystemConfigSeedData.Cache_ResourceRolePermissionAllList.Where(x => x.AdministratorEnable).Select(x => x.ResKey).ToList();
                    break;
                case UserRoles.Technician:
                    ret = SystemConfigSeedData.Cache_ResourceRolePermissionAllList.Where(x => x.TechnicianEnable).Select(x => x.ResKey).ToList();
                    break;
                case UserRoles.CommonUser:
                    ret = SystemConfigSeedData.Cache_ResourceRolePermissionAllList.Where(x => x.CommonUserEnable).Select(x => x.ResKey).ToList();
                    break;
                default: break;

            }
            return ret;
        }

    }
}
