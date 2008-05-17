using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class MethodElement : MethodElementBase<Method>
    {
        public MethodElement()
            : this(new Method())
        {
        }

        public MethodElement(Method projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Method"; }
        }
    }
}
