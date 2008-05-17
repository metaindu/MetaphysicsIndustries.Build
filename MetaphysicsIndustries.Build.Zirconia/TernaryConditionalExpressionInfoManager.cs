
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class TernaryConditionalExpressionInfoManager : ExpressionInfoManager<TernaryConditionalExpression>
    {
        public TernaryConditionalExpressionInfoManager()
            : base(new TernaryConditionalExpression())
        {
        }

        public override string Header
        {
            get { return "Ternary Conditional Expression"; }
        }
    }
}

