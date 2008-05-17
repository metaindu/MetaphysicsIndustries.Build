using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class VariableElementSection<TChild> : ElementSection<TChild>
        //where TParent : Method//, new()
        where TChild : Variable//, new()
    {
        public VariableElementSection(ICollectionValueManager<TChild> valueManager, MenuItemSource<TChild> menuItemSource)
            : base(valueManager, menuItemSource)
        {
        }
    }
}
