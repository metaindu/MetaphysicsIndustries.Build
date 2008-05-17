
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NotEqualExpressionInfoManager : BinaryOperationExpressionInfoManager<NotEqualExpression>
    {
        public NotEqualExpressionInfoManager()
            : base(new NotEqualExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Not Equal Expression"; }
        }
    }
}

