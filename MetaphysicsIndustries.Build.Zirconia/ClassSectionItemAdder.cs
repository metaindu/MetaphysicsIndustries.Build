using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ClassSectionItemAdder : ItemAdder<Type, Class, ClassElement>//, Build.Type, TypeElement<Class>>
    {
        public ClassSectionItemAdder(ICollectionValueManager<Build.Type> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Class"; }
        }
    }
}
