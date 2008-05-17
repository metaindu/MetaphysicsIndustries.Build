using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitshiftLeftExpressionInfoManager : BinaryOperationExpressionInfoManager<BitshiftLeftExpression>
    {
        public BitshiftLeftExpressionInfoManager()
            : base(new BitshiftLeftExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitshift Left"; }
        }
    }
}

