using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IValueContainer<T, TDummy>
    {
        T Value
        {
            get;
            set;
        }
    }
}
