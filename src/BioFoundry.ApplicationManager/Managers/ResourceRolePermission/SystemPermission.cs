using BioFoundry.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers.ResourceRolePermission
{
    public  class SystemPermission : IModulePermission
    {
        public List<ResourceRolePermissionEntity> Init(List<ResourceRolePermissionEntity> list)
        {

            list.Add(new ResourceRolePermissionEntity
            {
                ResKey = "SaveFile",
                ResMemo = "",
                AdministratorEnable = true,
                TechnicianEnable = true,
                CommonUserEnable = true
            }) ;


            return list;
        }
    }
}
