using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace MetaphysicsIndustries.Build
{
    public interface ISystemConstructor : ISystemMethodBase
    {
        ConstructorInfo InternalConstructorInfo { get; }
    }
}
