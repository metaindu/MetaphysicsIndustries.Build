using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class ExpressionInfoManager<T> : InfoManager<T>
        where T : Expression
    {
        public ExpressionInfoManager(T projectElement)
            : base(projectElement)
        {
        }
    }
}
