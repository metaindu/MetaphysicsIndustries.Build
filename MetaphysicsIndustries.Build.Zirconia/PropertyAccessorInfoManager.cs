using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class PropertyAccessorInfoManager : MethodInfoManagerBase<PropertyAccessor>
    {
        public PropertyAccessorInfoManager()
            : base(new PropertyAccessor())
        {
        }

        protected override string InternalHeader
        {
            get { return "Property Accessor"; }
        }
    }
}
