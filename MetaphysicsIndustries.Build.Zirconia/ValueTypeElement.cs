using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ValueTypeElement : TypeElement<Build.ValueType>
    {
        public ValueTypeElement()
            : this(new Build.ValueType())
        {
        }

        public ValueTypeElement(Build.ValueType projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "ValueType"; }
        }
    }
}
