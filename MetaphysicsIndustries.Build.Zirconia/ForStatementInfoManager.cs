using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ForStatementInfoManager : LoopStatementInfoManager<ForStatement>
    {
        public ForStatementInfoManager()
            : base(new ForStatement())
        {
        }

        public override string Header
        {
            get { return "For Statement"; }
        }
    }
}
