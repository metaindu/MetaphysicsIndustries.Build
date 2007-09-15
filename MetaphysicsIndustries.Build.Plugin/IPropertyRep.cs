using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Plugin
{
    public interface IPropertyRep<TPropType, TDummy> : IPropertyRepNoDummy<TPropType>
    {
        TPropType Property
        {
            get;
            set;
        }
    }
}
