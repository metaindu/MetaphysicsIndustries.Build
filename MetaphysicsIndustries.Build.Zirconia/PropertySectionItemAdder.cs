using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class PropertySectionItemAdder : SectionItemAdder<Property, PropertyElement>
    {
        public PropertySectionItemAdder(ICollectionValueManager<Property> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Property"; }
        }
    }
}
