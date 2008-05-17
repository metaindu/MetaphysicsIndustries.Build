
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LogicalAndExpressionInfoManager : BinaryOperationExpressionInfoManager<LogicalAndExpression>
    {
        public LogicalAndExpressionInfoManager()
            : base(new LogicalAndExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Logical And Expression"; }
        }
    }
}

