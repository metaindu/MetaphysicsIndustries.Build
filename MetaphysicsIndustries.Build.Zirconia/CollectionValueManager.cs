using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class CollectionValueManager<TCollection, TDummy> : ICollectionValueManager<TCollection>
    {
        public CollectionValueManager(ICollectionContainer<TCollection, TDummy> collectionContainer)
        {
            if (collectionContainer == null) { throw new ArgumentNullException("collectionHolder"); }
            _collectionContainer = collectionContainer;
        }
        ICollectionContainer<TCollection, TDummy> _collectionContainer;


        #region ICollectionValueManager<TCollection> Members

        public void ApplyValue(TCollection value)
        {
            if (value != null)
            {
                _collectionContainer.Collection.Add(value);
            }
        }
        public TCollection GetValue()
        {
            return default(TCollection);
        }

        #endregion

        #region ICollectionValueManager<TCollection> Members

        public bool RemoveValue(TCollection value)
        {
            return _collectionContainer.Collection.Remove(value);
        }

        #endregion
    }
}
