using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class InterfaceElement : TypeElement<Interface>
    {
        public InterfaceElement()
            : this(new Interface())
        {
        }

        public InterfaceElement(Interface projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Interface"; }
        }
    }
}
