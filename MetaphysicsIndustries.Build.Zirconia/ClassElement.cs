using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ClassElement : TypeElement<Class>
    {
        public ClassElement()
            : this(new Class())
        {
        }

        public ClassElement(Class projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Class"; }
        }
    }
}
