using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class ConstructorElementBase<T> : MethodElementBase<T>
        where T : Constructor//, new()
    {
        public ConstructorElementBase(T projectElement)
            : base(projectElement)
        {
        }
    }
}
