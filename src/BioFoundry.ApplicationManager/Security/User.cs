using BioFoundry.ApplicationManager.Managers;
using BioFoundry.ApplicationManager.Utilities;
using BioFoundry.Base.Common;
using BioFoundry.Base.Common.Enums;
using BioFoundry.Base.Entities;
using Newtonsoft.Json.Linq;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BioFoundry.ApplicationManager.Security
{ 
    [Serializable]
    public class User : BindableBase
    {
        [XmlAttribute]
        public UserEntity UserEntity { get; private set; }

        [XmlAttribute]
        public List<string> Permissions { get; private set; }

        [XmlAttribute]
        public string Name { get; private set; }

        [XmlAttribute]
        public string RealName { get; private set; }



        [XmlAttribute]
        public UserRoles Role { get; private set; }

        public User(UserEntity userEntity)
        {
            UserEntity = userEntity;
            Name = userEntity.UserName;
            RealName = userEntity.RealName;
            Role = userEntity.Role.ToEnum<UserRoles>();
            Permissions = ResourceRolePermissionHelper.GetRoleHavePermissionResList(Role); 
        }

        public bool HasPermission(string permission)
        {
            return Permissions.Contains(permission);
        }

     
    }
}
