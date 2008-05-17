using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ValueTypeInfoManager : TypeInfoManager<ValueType>
    {
        public ValueTypeInfoManager()
            : base(new ValueType())
        {
        }

        protected override string InternalHeader
        {
            get { return "ValueType"; }
        }
    }
}
