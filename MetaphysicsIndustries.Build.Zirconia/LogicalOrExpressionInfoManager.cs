
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LogicalOrExpressionInfoManager : BinaryOperationExpressionInfoManager<LogicalOrExpression>
    {
        public LogicalOrExpressionInfoManager()
            : base(new LogicalOrExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Logical Or Expression"; }
        }
    }
}

