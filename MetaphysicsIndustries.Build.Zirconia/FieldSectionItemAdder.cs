using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class FieldSectionItemAdder : SectionItemAdder<Field, FieldElement>
    {
        public FieldSectionItemAdder(ICollectionValueManager<Field> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Field"; }
        }
    }
}
