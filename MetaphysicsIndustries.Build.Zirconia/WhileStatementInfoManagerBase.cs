using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class WhileStatementInfoManagerBase<T> : LoopStatementInfoManager<T>
        where T : WhileStatement
    {
        public WhileStatementInfoManagerBase(T projectElement)
            : base(projectElement)
        {
        }

        public override string Header
        {
            get { return "While Statement"; }
        }
    }
}
