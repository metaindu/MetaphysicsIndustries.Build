
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class IncrementExpressionInfoManager : UnaryOperationExpressionInfoManager<IncrementExpression>
    {
        public IncrementExpressionInfoManager()
            : base(new IncrementExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Increment Expression"; }
        }
    }
}

