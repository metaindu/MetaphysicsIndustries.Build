using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class TypeOfExpressionInfoManager : UnaryOperationExpressionInfoManager<TypeOfExpression>
    {
        public TypeOfExpressionInfoManager()
            : base(new TypeOfExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Type Of"; }
        }
    }
}

