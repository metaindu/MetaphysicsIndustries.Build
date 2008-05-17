
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class GreaterThanExpressionInfoManager : BinaryOperationExpressionInfoManager<GreaterThanExpression>
    {
        public GreaterThanExpressionInfoManager()
            : base(new GreaterThanExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Greater Than Expression"; }
        }
    }
}

