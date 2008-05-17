using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class PropertyAccessorMenuItemSource : SingleMenuItemSource<PropertyAccessor, PropertyAccessor, PropertyAccessorInfoManager>
    {
        public PropertyAccessorMenuItemSource()
            : base("Property Accessor")
        {
        }
    }
}
