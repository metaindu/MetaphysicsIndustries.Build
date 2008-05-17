using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class ValueSubElement<T> : SubElement<T>
        where T : struct
    {
        public ValueSubElement(string name, IValueManager<T> valueManager)
            : base(name, valueManager)
        {
        }
    }
}
