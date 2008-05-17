using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class EnumTypeInfoManager : TypeInfoManager<EnumType>
    {
        public EnumTypeInfoManager()
            : base(new EnumType())
        {
        }

        protected override string InternalHeader
        {
            get { return "EnumType"; }
        }
    }
}
