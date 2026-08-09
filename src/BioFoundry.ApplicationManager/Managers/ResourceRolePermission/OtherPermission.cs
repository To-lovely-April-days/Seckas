using BioFoundry.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers.ResourceRolePermission
{
    public  class OtherPermission : IModulePermission
    {
        public List<ResourceRolePermissionEntity> Init(List<ResourceRolePermissionEntity> list)
        {

            list.Add(new ResourceRolePermissionEntity
            {
                ResKey = "3",
                ResMemo = "",
                AdministratorEnable = true,
                TechnicianEnable = false,
                CommonUserEnable = false
            });


            return list;
        }
    }
}

