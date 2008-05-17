using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class PropertyAccessorElement : MethodElementBase<PropertyAccessor>
    {
        public PropertyAccessorElement()
            : this(new PropertyAccessor())
        {
        }

        public PropertyAccessorElement(PropertyAccessor projectElement)
            : base(projectElement)
        {
        }

        protected override string InternalHeader
        {
            get { return "Property Accessor"; }
        }
    }
}
