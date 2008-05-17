
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitwiseXorAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<BitwiseXorAssignmentExpression>
    {
        public BitwiseXorAssignmentExpressionInfoManager()
            : base(new BitwiseXorAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitwise Xor Assignment Expression"; }
        }
    }
}

