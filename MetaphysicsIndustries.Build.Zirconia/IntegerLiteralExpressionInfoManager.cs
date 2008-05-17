
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class IntegerLiteralExpressionInfoManager : ExpressionInfoManager<IntegerLiteralExpression>
    {
        public IntegerLiteralExpressionInfoManager()
            : base(new IntegerLiteralExpression())
        {
        }

        public override string Header
        {
            get { return "Integer Literal Expression"; }
        }
    }
}

