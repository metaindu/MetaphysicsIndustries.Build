using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface IValueContainerBase<T>
    {
        void ApplyValue(T value);
    }
}
