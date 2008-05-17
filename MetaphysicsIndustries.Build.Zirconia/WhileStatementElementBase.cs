using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class WhileStatementElementBase<T> : LoopStatementElement<T>
        where T : WhileStatement
    {
        public WhileStatementElementBase(T projectElement)
            : base(projectElement)
        {
            //Sections.Add(new StatementElementSection<T>());

        }

    }
}
