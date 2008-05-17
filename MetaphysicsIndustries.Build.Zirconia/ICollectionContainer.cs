using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public interface ICollectionContainer<TCollection, TDummy>
    {
        ICollection<TCollection> Collection
        {
            get;
        }
    }
}
