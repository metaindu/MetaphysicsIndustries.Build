
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class DoubleLiteralExpressionInfoManager : ExpressionInfoManager<DoubleLiteralExpression>
    {
        public DoubleLiteralExpressionInfoManager()
            : base(new DoubleLiteralExpression())
        {
        }

        public override string Header
        {
            get { return "Double Literal Expression"; }
        }
    }
}

