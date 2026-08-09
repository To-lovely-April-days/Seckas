using BioFoundry.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers.ResourceRolePermission
{
    public  class LayoutPermission : IModulePermission
    {
        public List<ResourceRolePermissionEntity> Init(List<ResourceRolePermissionEntity> list)
        {

            list.Add(new ResourceRolePermissionEntity
            {
                ResKey = "DragDown",
                ResMemo = "",
                AdministratorEnable = true,
                TechnicianEnable = true,
                CommonUserEnable = false
            });

            list.Add(new ResourceRolePermissionEntity
            {
                ResKey = "LayOutIsEnabled",
                ResMemo = "",
                AdministratorEnable = true,
                TechnicianEnable = true,
                CommonUserEnable = false
            });
             

            return list;
        }
    }
}
