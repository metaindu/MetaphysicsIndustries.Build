using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class StatementInfoManager<T> : InfoManager<T>
        where T : Statement
    {
        public StatementInfoManager(T projectElement)
            : base(projectElement)
        {
        }
    }
}
