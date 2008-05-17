using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class LoopStatementInfoManager<T> : StatementContainerStatementInfoManager<T>
        where T : LoopStatement
    {
        public LoopStatementInfoManager(T projectElement)
            : base(projectElement)
        {
        }
    }
}
