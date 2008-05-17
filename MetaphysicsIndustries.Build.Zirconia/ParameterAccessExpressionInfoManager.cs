
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ParameterAccessExpressionInfoManager : ExpressionInfoManager<ParameterAccessExpression>
    {
        public ParameterAccessExpressionInfoManager()
            : base(new ParameterAccessExpression())
        {
        }

        public override string Header
        {
            get { return "Parameter Access Expression"; }
        }
    }
}

