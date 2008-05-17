using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EnumTypeElement : TypeElement<EnumType>
    {
        public EnumTypeElement()
            : this(new EnumType())
        {
        }

        public EnumTypeElement(EnumType projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "EnumType"; }
        }
    }
}
