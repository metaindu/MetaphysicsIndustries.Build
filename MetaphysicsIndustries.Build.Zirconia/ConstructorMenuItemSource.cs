using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ConstructorMenuItemSource : SingleMenuItemSource<Constructor, Constructor, ConstructorInfoManager>
    {
        public ConstructorMenuItemSource()
            : base("Constructor")
        {
        }
    }
}
