
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BooleanLiteralExpressionInfoManager : ExpressionInfoManager<BooleanLiteralExpression>
    {
        public BooleanLiteralExpressionInfoManager()
            : base(new BooleanLiteralExpression())
        {
        }

        public override string Header
        {
            get { return "Boolean Literal Expression"; }
        }
    }
}

