
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class DivisionExpressionInfoManager : BinaryOperationExpressionInfoManager<DivisionExpression>
    {
        public DivisionExpressionInfoManager()
            : base(new DivisionExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Division Expression"; }
        }
    }
}

