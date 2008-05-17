
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class PropertyAccessExpressionInfoManager : ExpressionInfoManager<PropertyAccessExpression>
    {
        public PropertyAccessExpressionInfoManager()
            : base(new PropertyAccessExpression())
        {
        }

        public override string Header
        {
            get { return "Property Access Expression"; }
        }
    }
}

