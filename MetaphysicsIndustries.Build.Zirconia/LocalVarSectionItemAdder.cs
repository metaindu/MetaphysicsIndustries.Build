using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class LocalVarSectionItemAdder : SectionItemAdder<LocalVar, LocalVarElement>
    {
        public LocalVarSectionItemAdder(ICollectionValueManager<LocalVar> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "LocalVar"; }
        }
    }
}
