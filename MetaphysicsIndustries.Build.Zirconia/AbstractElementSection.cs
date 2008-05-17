using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public abstract class AbstractElementSection<TParent, TChild> : ElementSectionBase
        where TParent : ProjectElement//, new()
        where TChild : ProjectElement
    {
        //public AbstractElementSection()
        //{
        //}
    }
}
