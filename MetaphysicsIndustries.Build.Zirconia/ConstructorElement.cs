using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ConstructorElement : ConstructorElementBase<Constructor>
    {
        public ConstructorElement()
            : this(new Constructor())
        {
        }

        public ConstructorElement(Constructor projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Constructor"; }
        }
    }
}
