
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class DivisionAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<DivisionAssignmentExpression>
    {
        public DivisionAssignmentExpressionInfoManager()
            : base(new DivisionAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Division Assignment Expression"; }
        }
    }
}

