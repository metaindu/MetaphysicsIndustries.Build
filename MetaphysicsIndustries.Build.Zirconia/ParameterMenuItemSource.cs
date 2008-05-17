using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ParameterMenuItemSource : SingleMenuItemSource<Parameter, Parameter, ParameterInfoManager>
    {
        public ParameterMenuItemSource()
            : base("Parameter")
        {
        }
    }
}
