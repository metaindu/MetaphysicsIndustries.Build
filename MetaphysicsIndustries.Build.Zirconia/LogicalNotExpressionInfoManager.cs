
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LogicalNotExpressionInfoManager : UnaryOperationExpressionInfoManager<LogicalNotExpression>
    {
        public LogicalNotExpressionInfoManager()
            : base(new LogicalNotExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Logical Not Expression"; }
        }
    }
}

