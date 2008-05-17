using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class AssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<AssignmentExpression>
    {
        public AssignmentExpressionInfoManager()
            : base(new AssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Assignment"; }
        }
    }
}

