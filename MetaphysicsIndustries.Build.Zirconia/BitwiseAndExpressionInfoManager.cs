
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitwiseAndExpressionInfoManager : BinaryOperationExpressionInfoManager<BitwiseAndExpression>
    {
        public BitwiseAndExpressionInfoManager()
            : base(new BitwiseAndExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitwise And Expression"; }
        }
    }
}

