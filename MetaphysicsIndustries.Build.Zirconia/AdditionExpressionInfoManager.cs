using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class AdditionExpressionInfoManager : BinaryOperationExpressionInfoManager<AdditionExpression>
    {
        public AdditionExpressionInfoManager()
            : base(new AdditionExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Addition"; }
        }
    }
}

