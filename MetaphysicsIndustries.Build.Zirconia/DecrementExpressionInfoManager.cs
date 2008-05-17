
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class DecrementExpressionInfoManager : UnaryOperationExpressionInfoManager<DecrementExpression>
    {
        public DecrementExpressionInfoManager()
            : base(new DecrementExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Decrement Expression"; }
        }
    }
}

