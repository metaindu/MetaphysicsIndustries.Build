using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class MethodSectionItemAdder : SectionItemAdder<Method, MethodElement>
    {
        public MethodSectionItemAdder(ICollectionValueManager<Method> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Method"; }
        }
    }
}
