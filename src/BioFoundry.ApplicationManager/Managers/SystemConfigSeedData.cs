using BioFoundry.ApplicationManager.Datas;
using BioFoundry.ApplicationManager.Managers.ResourceRolePermission;
using BioFoundry.Base.Common;
using BioFoundry.Base.Common.Enums;
using BioFoundry.Base.Entities;
using DocumentFormat.OpenXml.InkML;
using LinqToDB;
using LinqToDB.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BioFoundry.ApplicationManager.Managers
{
    public static class SystemConfigSeedData
    {


        /// 函数名为：
        /// 格式要求:   Import_表名称【Import_User】
        /// 前缀为：Import_
        /// 后缀为: 实体上的table 表名称[不是实体类名。  UserEntity 的table 为【User】
        /// 入参：空
        /// 返回值:void

        public static void Import_User(DataConnection connection)
        {
            List<UserEntity> userEntities = new List<UserEntity>()
            {
                new UserEntity()
                {
                    UserName="admin",
                    //使用MD5Encrypt32加密
                    Password=MD5Helper.MD5Encrypt32("BioHandler"),
                    UserIcon="image/show/1001.png",
                    RealName="超级管理员",
                    Role=UserRoles.Administrator.ToString(),
                    IsDisabled=false,
                    Phone="1XXXXXX",
                    Email="BioHandler@BioHandler.com",
                    Remark="欢迎选择BioHandler汉赞迪"
                }

            };
            connection.BulkCopyBioHandler<UserEntity>(userEntities);
        
        }

        public static void Import_UserSafe(DataConnection connection)
        { 
            List<UserSafeEntity> UserSafeEntitys = new List<UserSafeEntity>()
            {
                new UserSafeEntity()
                {
                    UserName="admin",

                }

            };
            connection.BulkCopyBioHandler<UserSafeEntity>(UserSafeEntitys);
 
        }

        public static void Import_ResourceRolePermission(DataConnection connection)
        { 
            connection.BulkCopyBioHandler<ResourceRolePermissionEntity>(GetResourceRolePermissionCSInit()); 
        }
        public static List<ResourceRolePermissionEntity> GetResourceRolePermissionCSInit()
        {
            List<ResourceRolePermissionEntity> list = new List<ResourceRolePermissionEntity>();
             
            var type = typeof(IModulePermission);
            var typesList = Assembly.GetExecutingAssembly().GetTypes().Where(o => type.Namespace.Equals(o.Namespace)
            && !type.Equals(o) && type.IsAssignableFrom(o)).ToList();
            foreach (var item in typesList)
            {
                var instance = Activator.CreateInstance(item);
                var initMethod = item.GetMethod("Init");
                var obj = initMethod.Invoke(instance, new object[] { list });
            }
            return list;


            //var file = new FilePermission();
            //var layout = new LayoutPermission();
            //var other = new OtherPermission();
            //var process = new ProcessPermission();
            //var run = new RunPermission();
            //var schedule = new SchedulePermission();
            //var system = new SystemPermission(); 
        }


        public static List<ResourceRolePermissionEntity> Cache_ResourceRolePermissionAllList { get; private set; }
        public static void InitCache_ResourceRolePermissionAllList(ITable<ResourceRolePermissionEntity> ResourceRolePermissionTable)
        {
            Cache_ResourceRolePermissionAllList= ResourceRolePermissionTable.ToList(); 
        }


    }
}
