using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class InterfaceSectionItemAdder : ItemAdder<Type, Interface, InterfaceElement>
    {
        public InterfaceSectionItemAdder(ICollectionValueManager<Type> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Interface"; }
        }
    }
}
