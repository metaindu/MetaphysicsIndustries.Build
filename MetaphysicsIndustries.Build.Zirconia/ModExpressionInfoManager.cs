
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ModExpressionInfoManager : BinaryOperationExpressionInfoManager<ModExpression>
    {
        public ModExpressionInfoManager()
            : base(new ModExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Mod Expression"; }
        }
    }
}

