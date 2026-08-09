using BioFoundry.ApplicationManager.Managers;
using BioFoundry.Base.Entities;
using BioFoundry.Base.Globals;
using LinqToDB;
using LinqToDB.Data;
using LinqToDB.Mapping;
using LinqToDB.SqlQuery;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    /// <summary>
    /// 使用方式为：   using var db = new SystemConfigDataContext();
    /// </summary> 
    public class SystemConfigDataContext : DataConnection, IDataContext
    {

        #region 表模型--建议以table为后缀
        /// <summary>
        /// 来自 BioFoundry.Base.Entities下面的
        /// </summary>
        public ITable<UserEntity> UserTable => this.GetTable<UserEntity>();
        public ITable<UserSafeEntity> UserSafeTable => this.GetTable<UserSafeEntity>();
        public ITable<ResourceRolePermissionEntity> ResourceRolePermissionTable => this.GetTable<ResourceRolePermissionEntity>();

        public ITable<SettingEntity> SettingTable => this.GetTable<SettingEntity>();

        #endregion


        #region 构造函数--数据库连接
        /// <summary>
        /// 固定连接地址
        /// </summary> 
        public static DataOptions DefaultOptions1 = new DataOptions().UseSQLiteMicrosoft($"Data Source={GlobalValue.FileRootPath}\\BioFoundryApp\\SystemConfig.db");

        /// <summary>
        /// 默认初始化连接
        /// </summary>
        /// <remarks>using使用</remarks>
        public SystemConfigDataContext() : base(options: DefaultOptions1)
        {

        }
        #endregion


        #region InitDB

        /// <summary>
        /// 根据entity模型类--自动-无库建库、无表建表
        /// </summary>
        public void InitDB()
        {
            var selectsql = "SELECT name FROM sqlite_master where type='table'";
            var tablelist = this.Query<string>(selectsql).ToList<string>();

            var b = typeof(BaseEntity);
            Assembly assembly = Assembly.Load("BioFoundry.Base");
            var typesList = assembly.GetTypes().Where(o => "BioFoundry.Base.Entities".Equals(o.Namespace)
            && !b.Equals(o) && b.IsAssignableFrom(o)).ToList();

            var SeedDataType = typeof(SystemConfigSeedData);

            foreach (var item in typesList)
            {
                //取其标签
                var attributes = Attribute.GetCustomAttributes(item, typeof(TableAttribute), false);
                if (null == attributes || attributes.Length <= 0)
                {
                    //没Table标签---则不处理
                    continue;
                }
                var tableName = (TableAttribute)attributes.FirstOrDefault();
                if (!tablelist.Any(s => tableName.Name.Equals(s, StringComparison.OrdinalIgnoreCase)))
                {
                    //CreateTable
                    MethodInfo method = typeof(DataExtensions)
                    .GetMethod(nameof(DataExtensions.CreateTable), BindingFlags.Static | BindingFlags.Public)
                    .MakeGenericMethod(item);
                    method.Invoke(null, new object[]{ this,null, null, null, null, null,
                       DefaultNullable.None, null, TableOptions.NotSet});


                    #region 只有新创建的表--才需要初始化数据 ---->seedData 

                    string importMethodstr = $"Import_{tableName.Name}";
                    if (SeedDataType.GetMethods().Any(m => m.Name.Equals(importMethodstr)))
                    {
                        SeedDataType.InvokeMember(importMethodstr, System.Reflection.BindingFlags.InvokeMethod | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public, null, null, new object[] { this });
                    }
                    #endregion

                }
                else 
                { //非创建的

                    //只增加插入的
                    //若是ResourceRolePermissionEntity资源与权限表,则更新每一条配置
                    if (tableName.Name.Equals("ResourceRolePermission"))
                    {
                        //数据库有，则不更新数据库。
                        //数据库无，则插入数据库
                        var dbResourceKeys=   ResourceRolePermissionTable.Select(x => x.ResKey).ToList(); 
                        this.BulkCopyBioHandler<ResourceRolePermissionEntity>(SystemConfigSeedData.GetResourceRolePermissionCSInit().Where(x => !dbResourceKeys.Contains(x.ResKey)).ToList()); 
                    }
                }
            }

            //3.放入缓存：全量加载所有权限----必须在处理完DB操作之后
            SystemConfigSeedData.InitCache_ResourceRolePermissionAllList(ResourceRolePermissionTable);
                

            //4.设置忽略大小写查询
            //https://learn.microsoft.com/zh-cn/dotnet/standard/data/sqlite/collation
            //https://www.w3cschool.cn/sqlite/sqlite-pragma.html
            String sql = "PRAGMA case_sensitive_like=0";

            this.Execute(sql);

        }
        #endregion


    }
    }
