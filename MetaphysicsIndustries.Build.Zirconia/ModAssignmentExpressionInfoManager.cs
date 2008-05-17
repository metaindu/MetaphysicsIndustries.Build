
using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ModAssignmentExpressionInfoManager : BinaryOperationExpressionInfoManager<ModAssignmentExpression>
    {
        public ModAssignmentExpressionInfoManager()
            : base(new ModAssignmentExpression())
        {
        }

        protected override string InternalHeader
        {
            get { return "Mod Assignment Expression"; }
        }
    }
}

