using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class PropertyMenuItemSource : SingleMenuItemSource<Property, Property, PropertyInfoManager>
    {
        public PropertyMenuItemSource()
            : base("Property")
        {
        }
    }
}
