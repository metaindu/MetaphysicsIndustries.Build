
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NewArrayExpressionInfoManager : ExpressionInfoManager<NewArrayExpression>
    {
        public NewArrayExpressionInfoManager()
            : base(new NewArrayExpression())
        {
        }

        public override string Header
        {
            get { return "New Array Expression"; }
        }
    }
}

