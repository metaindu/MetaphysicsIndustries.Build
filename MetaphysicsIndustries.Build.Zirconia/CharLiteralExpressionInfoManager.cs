
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class CharLiteralExpressionInfoManager : ExpressionInfoManager<CharLiteralExpression>
    {
        public CharLiteralExpressionInfoManager()
            : base(new CharLiteralExpression())
        {
        }

        public override string Header
        {
            get { return "Char Literal Expression"; }
        }
    }
}

