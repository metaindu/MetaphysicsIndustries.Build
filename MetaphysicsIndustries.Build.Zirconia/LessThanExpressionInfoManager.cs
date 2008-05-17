
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LessThanExpressionInfoManager : BinaryOperationExpressionInfoManager<LessThanExpression>
    {
        public LessThanExpressionInfoManager()
            : base(new LessThanExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Less Than Expression"; }
        }
    }
}

