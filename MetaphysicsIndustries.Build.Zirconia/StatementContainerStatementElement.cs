using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class StatementContainerStatementElement<T> : StatementElementBase<T>
        where T : StatementContainerStatement
    {
        public StatementContainerStatementElement(T projectElement)
            : base(projectElement)
        {
        }
    }
}
