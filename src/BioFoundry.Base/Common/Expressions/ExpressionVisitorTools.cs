using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BioFoundry.Base.Common.Expressions
{ //N个工具类


    /// <summary>
    /// 表达式替换表达式--ExpressionVisitor的子类
    /// </summary>
    /// <remarks>ExpressionVisitor https://learn.microsoft.com/zh-cn/dotnet/api/system.linq.expressions.expressionvisitor?view=net-7.0</remarks>
    public class ReplaceExpressionVisitor : ExpressionVisitor
    {

        private readonly Expression _oldValue;
        private readonly Expression _newValue;

        public ReplaceExpressionVisitor(Expression oldValue, Expression newValue)
        {
            _oldValue = oldValue;
            _newValue = newValue;
        }

        [return: NotNullIfNotNull("node")]
        public override Expression? Visit(Expression? node)
        {
            if (node == _oldValue)
            {
                return _newValue;
            }

            return base.Visit(node);
        }

    }
}
