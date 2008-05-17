using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IValueManager<T>
    {
        void ApplyValue(T value);
        T GetValue();
    }
}
