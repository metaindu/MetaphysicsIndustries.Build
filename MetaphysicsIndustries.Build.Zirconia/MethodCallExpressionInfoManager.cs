
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class MethodCallExpressionInfoManager : ExpressionInfoManager<MethodCallExpression>
    {
        public MethodCallExpressionInfoManager()
            : base(new MethodCallExpression())
        {
        }

        public override string Header
        {
            get { return "Method Call Expression"; }
        }
    }
}

