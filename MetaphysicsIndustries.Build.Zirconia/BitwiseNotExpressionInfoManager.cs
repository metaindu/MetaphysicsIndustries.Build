
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class BitwiseNotExpressionInfoManager : UnaryOperationExpressionInfoManager<BitwiseNotExpression>
    {
        public BitwiseNotExpressionInfoManager()
            : base(new BitwiseNotExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Bitwise Not Expression"; }
        }
    }
}

