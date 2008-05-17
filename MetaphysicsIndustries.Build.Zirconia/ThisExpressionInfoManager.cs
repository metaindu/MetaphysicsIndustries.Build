using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ThisExpressionInfoManager : ExpressionInfoManager<ThisExpression>
    {
        public ThisExpressionInfoManager()
            : base(new ThisExpression())
        {
        }

        public override string Header
        {
            get { return "This Expression"; }
        }
    }
}

