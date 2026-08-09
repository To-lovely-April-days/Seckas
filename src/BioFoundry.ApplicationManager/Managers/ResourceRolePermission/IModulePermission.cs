using BioFoundry.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Managers.ResourceRolePermission
{
    public interface IModulePermission
    {
        List<ResourceRolePermissionEntity> Init(List<ResourceRolePermissionEntity> list);
    }
}
