
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EqualExpressionInfoManager : BinaryOperationExpressionInfoManager<EqualExpression>
    {
        public EqualExpressionInfoManager()
            : base(new EqualExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Equal Expression"; }
        }
    }
}

