using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ClassMenuItemSource : SingleMenuItemSource<Class, Class, ClassInfoManager>
    {
        public ClassMenuItemSource()
            : base("Class")
        {
        }
    }
}
