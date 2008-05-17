using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ArrayElementAccessExpressionInfoManager : ExpressionInfoManager<ArrayElementAccessExpression>
    {
        public ArrayElementAccessExpressionInfoManager()
            : base(new ArrayElementAccessExpression())
        {
        }

        public override string Header
        {
            get { return "Array Element Access Expression"; }
        }
    }
}

