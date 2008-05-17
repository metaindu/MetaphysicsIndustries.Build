
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class GreaterOrEqualExpressionInfoManager : BinaryOperationExpressionInfoManager<GreaterOrEqualExpression>
    {
        public GreaterOrEqualExpressionInfoManager()
            : base(new GreaterOrEqualExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Greater Or Equal Expression"; }
        }
    }
}

