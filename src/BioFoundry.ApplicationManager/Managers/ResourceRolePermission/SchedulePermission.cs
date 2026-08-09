using BioFoundry.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers.ResourceRolePermission
{
    public  class SchedulePermission : IModulePermission
    {
        public List<ResourceRolePermissionEntity> Init(List<ResourceRolePermissionEntity> list)
        {

            list.Add(new ResourceRolePermissionEntity
            {
                ResKey = "6",
                ResMemo = "",
                AdministratorEnable = true,
                TechnicianEnable = true,
                CommonUserEnable = true
            });


            return list;
        }
    }
}
