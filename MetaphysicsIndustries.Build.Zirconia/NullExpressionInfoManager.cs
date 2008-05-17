
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class NullExpressionInfoManager : ExpressionInfoManager<NullExpression>
    {
        public NullExpressionInfoManager()
            : base(new NullExpression())
        {
        }

        public override string Header
        {
            get { return "Null Expression"; }
        }
    }
}

