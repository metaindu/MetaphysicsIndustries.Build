
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class MultiplicationExpressionInfoManager : BinaryOperationExpressionInfoManager<MultiplicationExpression>
    {
        public MultiplicationExpressionInfoManager()
            : base(new MultiplicationExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Multiplication Expression"; }
        }
    }
}

