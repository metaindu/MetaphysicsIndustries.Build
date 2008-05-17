using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class NamespaceSectionItemAdder : SectionItemAdder<Namespace, NamespaceElement>
    {
        public NamespaceSectionItemAdder(ICollectionValueManager<Namespace> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Namespace"; }
        }
    }
}
