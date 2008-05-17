using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ValueExpressionInfoManager : ExpressionInfoManager<ValueExpression>
    {
        public ValueExpressionInfoManager()
            : base(new ValueExpression())
        {
        }

        public override string Header
        {
            get { return "Value Expression"; }
        }
    }
}

