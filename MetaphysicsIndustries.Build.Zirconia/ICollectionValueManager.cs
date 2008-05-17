using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface ICollectionValueManager<T> : IValueManager<T>
    {
        bool RemoveValue(T value);
    }
}
