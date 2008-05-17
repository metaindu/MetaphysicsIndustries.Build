
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class SubtractionAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<SubtractionAssignmentExpression>
    {
        public SubtractionAssignmentExpressionInfoManager()
            : base(new SubtractionAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Subtraction Assignment Expression"; }
        }
    }
}

