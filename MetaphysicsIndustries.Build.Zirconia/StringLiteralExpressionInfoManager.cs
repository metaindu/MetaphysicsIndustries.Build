
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StringLiteralExpressionInfoManager : ExpressionInfoManager<StringLiteralExpression>
    {
        public StringLiteralExpressionInfoManager()
            : base(new StringLiteralExpression())
        {
        }

        public override string Header
        {
            get { return "String Literal Expression"; }
        }
    }
}

