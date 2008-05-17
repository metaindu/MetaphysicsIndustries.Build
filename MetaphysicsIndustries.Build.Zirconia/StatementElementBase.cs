using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class StatementElementBase<T> : ZirconiaElement<T>
        where T : Statement
    {
        public StatementElementBase(T projectElement, InfoManager<T> infoManager)
            : base(projectElement, infoManager)
        {
        }
    }
}
