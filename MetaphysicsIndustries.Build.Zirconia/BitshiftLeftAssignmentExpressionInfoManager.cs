using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitshiftLeftAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<BitshiftLeftAssignmentExpression>
    {
        public BitshiftLeftAssignmentExpressionInfoManager()
            : base(new BitshiftLeftAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitshift Left Assignment"; }
        }
    }
}

