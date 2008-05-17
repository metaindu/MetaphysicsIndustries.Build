using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class InterlinkingSectionItemAdder : SectionItemAdder<Interlinking, InterlinkingElement>
    {
        public InterlinkingSectionItemAdder(ICollectionValueManager<Interlinking> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Interlinking"; }
        }
    }
}
