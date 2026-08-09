using BioFoundry.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers.ResourceRolePermission
{
    public  class ProcessPermission : IModulePermission
    {
        public List<ResourceRolePermissionEntity> Init(List<ResourceRolePermissionEntity> list)
        {

            list.Add(new ResourceRolePermissionEntity
            {
                ResKey = "ProcessIsEnabled",
                ResMemo = "",
                AdministratorEnable = true,
                TechnicianEnable = true,
                CommonUserEnable = false
            });

            list.Add(new ResourceRolePermissionEntity
            {
                ResKey = "ProcessIsEnabled",
                ResMemo = "",
                AdministratorEnable = true,
                TechnicianEnable = true,
                CommonUserEnable = false
            });
            return list;
        }
    }
}
