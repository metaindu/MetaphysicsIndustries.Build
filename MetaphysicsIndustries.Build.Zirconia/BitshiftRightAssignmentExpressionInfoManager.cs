using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitshiftRightAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<BitshiftRightAssignmentExpression>
    {
        public BitshiftRightAssignmentExpressionInfoManager()
            : base(new BitshiftRightAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitshift Right Assignment"; }
        }
    }
}

