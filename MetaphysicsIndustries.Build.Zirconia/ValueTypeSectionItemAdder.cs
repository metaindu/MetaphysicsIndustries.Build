using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ValueTypeSectionItemAdder : ItemAdder<Type, Build.ValueType, ValueTypeElement>
    {
        public ValueTypeSectionItemAdder(ICollectionValueManager<Type> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "ValueType"; }
        }
    }
}
