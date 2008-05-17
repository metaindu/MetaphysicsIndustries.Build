using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class AdditionAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<AdditionAssignmentExpression>
    {
        public AdditionAssignmentExpressionInfoManager()
            : base(new AdditionAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Addition Assignment"; }
        }
    }
}

