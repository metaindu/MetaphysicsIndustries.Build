
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LessOrEqualExpressionInfoManager : BinaryOperationExpressionInfoManager<LessOrEqualExpression>
    {
        public LessOrEqualExpressionInfoManager()
            : base(new LessOrEqualExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Less Or Equal Expression"; }
        }
    }
}

