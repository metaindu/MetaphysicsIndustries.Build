
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitshiftRightExpressionInfoManager : BinaryOperationExpressionInfoManager<BitshiftRightExpression>
    {
        public BitshiftRightExpressionInfoManager()
            : base(new BitshiftRightExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitshift Right Expression"; }
        }
    }
}

