using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common.Expressions
{
    /// <summary>
    /// N个工具方法
    /// </summary>
    public static class ExpressionsTool
    {

        /// <summary>
        /// 左右2个--合并成1个
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expression1"></param>
        /// <param name="expression2"></param>
        /// <returns></returns>
        /// <remarks>走AndAlso https://learn.microsoft.com/en-us/dotnet/api/system.linq.expressions.expression.andalso?view=net-7.0</remarks>
        public static Expression<Func<T, bool>> CombineExpressions<T>(this Expression<Func<T, bool>> expression1, Expression<Func<T, bool>> expression2)
        {
            var parameter = Expression.Parameter(typeof(T));

            var leftVisitor = new ReplaceExpressionVisitor(expression1.Parameters[0], parameter);
            var left = leftVisitor.Visit(expression1.Body);

            var rightVisitor = new ReplaceExpressionVisitor(expression2.Parameters[0], parameter);
            var right = rightVisitor.Visit(expression2.Body);

            return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left, right), parameter);
        }

        /// <summary>
        /// 左右2个--合并成1个
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expression1"></param>
        /// <param name="expression2"></param>
        /// <returns></returns>
        /// <remarks>走AndAlso https://learn.microsoft.com/en-us/dotnet/api/system.linq.expressions.expression.andalso?view=net-7.0</remarks>
        public static Expression<Func<T, int, bool>> CombineExpressions<T>(this Expression<Func<T, int, bool>> expression1, Expression<Func<T, int, bool>> expression2)
        {
            var parameter = Expression.Parameter(typeof(T));

            var leftVisitor = new ReplaceExpressionVisitor(expression1.Parameters[0], parameter);
            var left = leftVisitor.Visit(expression1.Body);

            var rightVisitor = new ReplaceExpressionVisitor(expression2.Parameters[0], parameter);
            var right = rightVisitor.Visit(expression2.Body);

            return Expression.Lambda<Func<T, int, bool>>(Expression.AndAlso(left, right), parameter);
        }

    }
}
