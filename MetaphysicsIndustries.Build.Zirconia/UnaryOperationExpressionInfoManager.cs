using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class UnaryOperationExpressionInfoManager<T> : ExpressionInfoManager<T>
        where T : UnaryOperationExpression
    {
        public UnaryOperationExpressionInfoManager(T projectElement)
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
