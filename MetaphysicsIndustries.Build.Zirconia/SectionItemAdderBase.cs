using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class ItemAdderBase
    {
        public abstract string Name
        {
            get;
        }

        public abstract ZirconiaElementBase CreateElementInSection(ElementSectionBase section);//, IValueManager<V> valueManager);
    }
}
