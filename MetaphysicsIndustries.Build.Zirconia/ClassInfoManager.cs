using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ClassInfoManager : TypeInfoManager<Class>
    {
        public ClassInfoManager()
            : base(new Class())
        {
        }

        protected override string InternalHeader
        {
            get { return "Class"; }
        }
    }
}
