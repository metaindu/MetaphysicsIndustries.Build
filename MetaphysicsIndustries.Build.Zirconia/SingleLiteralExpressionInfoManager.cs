
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class SingleLiteralExpressionInfoManager : ExpressionInfoManager<SingleLiteralExpression>
    {
        public SingleLiteralExpressionInfoManager()
            : base(new SingleLiteralExpression())
        {
        }

        public override string Header
        {
            get { return "Single Literal Expression"; }
        }
    }
}

