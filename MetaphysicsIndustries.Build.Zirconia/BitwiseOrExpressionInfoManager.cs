
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitwiseOrExpressionInfoManager : BinaryOperationExpressionInfoManager<BitwiseOrExpression>
    {
        public BitwiseOrExpressionInfoManager()
            : base(new BitwiseOrExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitwise Or Expression"; }
        }
    }
}

