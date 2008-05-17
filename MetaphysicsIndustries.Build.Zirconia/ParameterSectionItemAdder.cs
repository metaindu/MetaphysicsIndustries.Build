using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ParameterSectionItemAdder : SectionItemAdder<Parameter, ParameterElement>
    {
        public ParameterSectionItemAdder(ICollectionValueManager<Parameter> valueManager)
            : base(valueManager)
        {
        }

        public override string Name
        {
            get { return "Parameter"; }
        }
    }
}
