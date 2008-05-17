using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class MethodElementSectionBase<TMethod> : ElementSection<TMethod>
        //where TParent : Build.Type//, new()
        where TMethod : Method//, new()
    {
        public MethodElementSectionBase(ICollectionValueManager<TMethod> valueManager, MenuItemSource<TMethod> menuItemSource)
            : base(valueManager, menuItemSource)
        {
        }
    }
}
