using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class StatementContainerStatementInfoManager<T> : StatementInfoManager<T>
        where T : StatementContainerStatement
    {
        public StatementContainerStatementInfoManager(T projectElement)
            : base(projectElement)
        {
        }
    }
}
