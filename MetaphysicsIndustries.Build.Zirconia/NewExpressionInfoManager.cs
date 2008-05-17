
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NewExpressionInfoManager : ExpressionInfoManager<NewExpression>
    {
        public NewExpressionInfoManager()
            : base(new NewExpression())
        {
        }

        public override string Header
        {
            get { return "New Expression"; }
        }
    }
}

