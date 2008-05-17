
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitwiseAndAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<BitwiseAndAssignmentExpression>
    {
        public BitwiseAndAssignmentExpressionInfoManager()
            : base(new BitwiseAndAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitwise And Assignment Expression"; }
        }
    }
}

