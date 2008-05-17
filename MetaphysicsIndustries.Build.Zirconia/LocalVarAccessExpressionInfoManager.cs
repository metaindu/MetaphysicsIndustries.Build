
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LocalVarAccessExpressionInfoManager : ExpressionInfoManager<LocalVarAccessExpression>
    {
        public LocalVarAccessExpressionInfoManager()
            : base(new LocalVarAccessExpression())
        {
        }

        public override string Header
        {
            get { return "Local Var Access Expression"; }
        }
    }
}

