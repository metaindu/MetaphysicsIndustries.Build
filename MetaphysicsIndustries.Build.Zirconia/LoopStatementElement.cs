using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class LoopStatementElement<T> : StatementContainerStatementElement<T>
        where T : LoopStatement
    {
        public LoopStatementElement(T projectElement)
            : base(projectElement)
        {
        }
    }
}
