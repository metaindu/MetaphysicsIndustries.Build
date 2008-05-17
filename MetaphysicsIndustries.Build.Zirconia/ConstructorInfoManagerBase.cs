using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class ConstructorInfoManagerBase<T> : MethodInfoManagerBase<T>
        where T : Constructor
    {
        public ConstructorInfoManagerBase(T projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "ConstructorBase"; }
        }
    }
}
