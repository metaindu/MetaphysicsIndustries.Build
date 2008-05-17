
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class FieldAccessExpressionInfoManager : ExpressionInfoManager<FieldAccessExpression>
    {
        public FieldAccessExpressionInfoManager()
            : base(new FieldAccessExpression())
        {
        }

        public override string Header
        {
            get { return "Field Access Expression"; }
        }
    }
}

