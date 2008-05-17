using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class BinaryOperationExpressionInfoManager<T> : ExpressionInfoManager<T>
        where T : BinaryOperationExpression
    {
        public BinaryOperationExpressionInfoManager(T projectElement)
            : base(projectElement)
        {
        }

        protected abstract string InternalHeader { get; }

        public override string Header
        {
            get { return InternalHeader + "  " + ProjectElement.Symbol; }
        }
    }
}
