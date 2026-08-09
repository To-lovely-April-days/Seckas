using BioFoundry.Base.Common.Expressions;
using BioFoundry.Base.Entities;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Wordprocessing;
using Jint.Delegates;
using LinqToDB;
using LinqToDB.Data;
using LinqToDB.Expressions;
using LinqToDB.Extensions;
using LinqToDB.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.ApplicationManager.Datas
{
    public static class Linq2DbDataExtensions
    {
        /// <summary>
        /// 包装，自动生成CreateTime
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataContext"></param>
        /// <param name="obj"></param>
        /// <param name="tableName"></param>
        /// <param name="databaseName"></param>
        /// <param name="schemaName"></param>
        /// <param name="serverName"></param>
        /// <param name="tableOptions"></param>
        /// <returns></returns>
        public static int InsertBioHandler<T>(this IDataContext dataContext, T obj,
        string? tableName = default, string? databaseName = default, string? schemaName = default, string? serverName = default, TableOptions tableOptions = default)
        where T : notnull, BaseEntity
        {
            var time = DateTime.Now;
            (obj as BaseEntity).LastUpdateUser = "";//session 中获取当前登录人username
            (obj as BaseEntity).CreateTime = time;
            (obj as BaseEntity).LastUpdateTime = time;
            (obj as BaseEntity).IsDeleted = false;
            return dataContext.Insert<T>(obj, null, tableName: tableName, databaseName: databaseName, schemaName: schemaName, serverName: serverName, tableOptions: tableOptions);
        }

        /// <summary>
        /// 包装，自动生成LastUpdateTime
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataContext"></param>
        /// <param name="obj"></param>
        /// <param name="tableName"></param>
        /// <param name="databaseName"></param>
        /// <param name="schemaName"></param>
        /// <param name="serverName"></param>
        /// <param name="tableOptions"></param>
        /// <returns></returns>

        public static int UpdateBioHandler<T>(
            this IDataContext dataContext,
            T obj,
            string? tableName = default,
            string? databaseName = default,
            string? schemaName = default,
            string? serverName = default,
            TableOptions tableOptions = default)
            where T : notnull, BaseEntity
        {
            (obj as BaseEntity).LastUpdateTime = DateTime.Now;
            (obj as BaseEntity).LastUpdateUser = "";//session 中获取当前登录人username
            return dataContext.Update<T>(obj, null, tableName: tableName, serverName: serverName, databaseName: databaseName, schemaName: schemaName, tableOptions: tableOptions);
        }



        /// <summary>
        /// 包装--通用的删除---软删除
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataContext"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static int DeleteBioHandler<T>(this IDataContext dataContext,
            T obj) where T : BaseEntity
        {

            if (typeof(BaseEntity).IsAssignableFrom(typeof(T)))
            {
                //软删除 
                (obj as BaseEntity).IsDeleted = true;
                return dataContext.UpdateBioHandler<T>(obj);

            }
            else
            {
                //硬删除
                return dataContext.Delete<T>(obj);
            }
        }


        /// <summary>
        /// 包装，自动生成CreateTime
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataConnection"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public static BulkCopyRowsCopied BulkCopyBioHandler<T>(this DataConnection dataConnection, IEnumerable<T> source) where T : BaseEntity
        { 
            var time = DateTime.Now;
            foreach (T obj in source)
            {
                (obj as BaseEntity).LastUpdateUser = "";//session 中获取当前登录人username
                (obj as BaseEntity).CreateTime = time;
                (obj as BaseEntity).LastUpdateTime = time;
                (obj as BaseEntity).IsDeleted = false;
            }
            return dataConnection.BulkCopy<T>(source);
        }


        #region FirstOrDefault


        public static TSource? FirstOrDefaultBioHandler<TSource>(this IQueryable<TSource> source, Expression<System.Func<TSource, bool>>? predicate = null)
            where TSource : BaseEntity
        {
            Expression<System.Func<TSource, bool>>? expression = null;

            if (typeof(BaseEntity).IsAssignableFrom(typeof(TSource)))
            {
                expression = entity => !(entity as BaseEntity).IsDeleted;
            }
            if (null != predicate)
            {
                expression = expression == null ? predicate : expression.CombineExpressions(predicate);
            }
            return source.FirstOrDefault<TSource>(expression);
        }

        #endregion


        #region WhereBioHandle


        /// <summary>
        /// 增加IsDeleted
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="source"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static IQueryable<TSource> WhereBioHandler<TSource>(this IQueryable<TSource> source, Expression<System.Func<TSource, bool>>? predicate = null)
             where TSource : BaseEntity
        {
            Expression<System.Func<TSource, bool>>? expression = null;

            if (typeof(BaseEntity).IsAssignableFrom(typeof(TSource)))
            {
                expression = entity => !(entity as BaseEntity).IsDeleted;
            }

            if (null != predicate)
            {
                expression = expression == null ? predicate : expression.CombineExpressions(predicate);
            }

            return source.Where(expression);
        }

        /// <summary>
        /// 增加IsDeleted
        /// </summary>
        /// <typeparam name="TSource"></typeparam>
        /// <param name="source"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>

        public static IQueryable<TSource> WhereBioHandler<TSource>(this IQueryable<TSource> source, Expression<System.Func<TSource, int, bool>>? predicate = null)
             where TSource : BaseEntity
        {
            Expression<System.Func<TSource, int, bool>>? expression = null;

            if (typeof(BaseEntity).IsAssignableFrom(typeof(TSource)))
            {
                expression = (entity, i) => !(entity as BaseEntity).IsDeleted;
            }

            if (null != predicate)
            {
                expression = expression == null ? predicate : expression.CombineExpressions(predicate);
            }

            return source.Where(expression);
        }
        #endregion


    }
}
