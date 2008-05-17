
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitwiseXorExpressionInfoManager : BinaryOperationExpressionInfoManager<BitwiseXorExpression>
    {
        public BitwiseXorExpressionInfoManager()
            : base(new BitwiseXorExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitwise Xor Expression"; }
        }
    }
}

