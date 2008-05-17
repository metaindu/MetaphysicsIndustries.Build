
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class SubtractionExpressionInfoManager : BinaryOperationExpressionInfoManager<SubtractionExpression>
    {
        public SubtractionExpressionInfoManager()
            : base(new SubtractionExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Subtraction Expression"; }
        }
    }
}

