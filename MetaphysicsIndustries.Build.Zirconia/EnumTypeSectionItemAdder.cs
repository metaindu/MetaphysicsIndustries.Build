using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class EnumTypeSectionItemAdder : ItemAdder<Type, EnumType, EnumTypeElement>
    {
        public EnumTypeSectionItemAdder(ICollectionValueManager<Type> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "EnumType"; }
        }
    }
}
