
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class MultiplicationAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<MultiplicationAssignmentExpression>
    {
        public MultiplicationAssignmentExpressionInfoManager()
            : base(new MultiplicationAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Multiplication Assignment Expression"; }
        }
    }
}

