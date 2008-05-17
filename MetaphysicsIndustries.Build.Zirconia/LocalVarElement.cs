using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class LocalVarElement : VariableElement<LocalVar>
    {
        public LocalVarElement()
            : this(new LocalVar())
        {
        }

        public LocalVarElement(LocalVar projectElemet)
            : base(projectElemet)
        {
        }

        protected override string InternalHeader
        {
            get { return "LocalVar"; }
        }    
    }
}
