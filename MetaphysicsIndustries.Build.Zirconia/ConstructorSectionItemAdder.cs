using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ConstructorSectionItemAdder : SectionItemAdder<Constructor, ConstructorElement>
    {
        public ConstructorSectionItemAdder(ICollectionValueManager<Constructor> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Constructor"; }
        }
    }
}
