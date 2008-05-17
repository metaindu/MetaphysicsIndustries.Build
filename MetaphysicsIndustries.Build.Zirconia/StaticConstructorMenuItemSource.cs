using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class StaticConstructorMenuItemSource : SingleMenuItemSource<StaticConstructor, StaticConstructor, StaticConstructorInfoManager>
    {
        public StaticConstructorMenuItemSource()
            : base("Static Constructor")
        {
        }
    }
}
