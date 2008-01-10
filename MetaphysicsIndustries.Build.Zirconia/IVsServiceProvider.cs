using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IVsServiceProvider
    {
        object GetVsService(System.Type serviceType);
    }
}
