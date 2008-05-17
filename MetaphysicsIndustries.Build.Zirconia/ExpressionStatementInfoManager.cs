using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ExpressionStatementInfoManager : StatementInfoManager<ExpressionStatement>
    {
        public ExpressionStatementInfoManager()
            : base(new ExpressionStatement())
        {
        }

        public override string Header
        {
            get { return "Expression Statement"; }
        }
    }
}
