using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class InterfaceInfoManager : TypeInfoManager<Interface>
    {
        public InterfaceInfoManager()
            : base(new Interface())
        {
        }

        protected override string InternalHeader
        {
            get { return "Interface"; }
        }
    }
}
