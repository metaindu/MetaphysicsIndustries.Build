using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ReturnStatementInfoManager : StatementInfoManager<ReturnStatement>
    {
        public ReturnStatementInfoManager()
            : base(new ReturnStatement())
        {
        }

        public override string Header
        {
            get { return "Return Statement"; }
        }
    }
}
