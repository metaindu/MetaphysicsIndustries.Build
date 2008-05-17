
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitwiseOrAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<BitwiseOrAssignmentExpression>
    {
        public BitwiseOrAssignmentExpressionInfoManager()
            : base(new BitwiseOrAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitwise Or Assignment Expression"; }
        }
    }
}

