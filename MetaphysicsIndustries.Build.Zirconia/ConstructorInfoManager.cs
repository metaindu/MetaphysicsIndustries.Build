using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class ConstructorInfoManager : ConstructorInfoManagerBase<Constructor>
    {
        public ConstructorInfoManager()
            : base(new Constructor())
        {
        }

        public override string Header
        {
            get { return "Constructor"; }
        }
    }
}
