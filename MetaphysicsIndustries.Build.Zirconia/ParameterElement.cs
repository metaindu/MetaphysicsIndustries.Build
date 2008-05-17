using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ParameterElement : VariableElement<Parameter>
    {
        public ParameterElement()
            : this(new Parameter())
        {
        }

        public ParameterElement(Parameter projectElemet)
            : base(projectElemet)
        {
        }

        protected override string InternalHeader
        {
            get { return "Parameter"; }
        }
    }
}
