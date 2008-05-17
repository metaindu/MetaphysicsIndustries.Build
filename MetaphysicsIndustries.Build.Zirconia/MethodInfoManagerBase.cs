using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract partial class MethodInfoManagerBase<T> : InfoManager<T>
        where T : Method
    {
        public MethodInfoManagerBase(T projectElement)
            : base(projectElement)
        {
        }

        protected abstract string InternalHeader { get; }
        public override string Header
        {
            get { return InternalHeader + ": " + ProjectElement.Name; }
        }
    }
}
