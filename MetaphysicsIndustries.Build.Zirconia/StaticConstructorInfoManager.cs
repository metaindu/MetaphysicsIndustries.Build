using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public partial class StaticConstructorInfoManager : ConstructorInfoManagerBase<StaticConstructor>
    {
        public StaticConstructorInfoManager()
            : base(new StaticConstructor())
        {
        }

        public override string Header
        {
            get { return "Static Constructor"; }
        }
    }
}
