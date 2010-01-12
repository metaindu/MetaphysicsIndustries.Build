/*****************************************************************************
 *                                                                           *
 *  SourceReceiverNeighborCollection.cs                                      *
 *  23 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of Receiver objects.                             *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        public class SourceReceiverNeighborCollection : ICollection<Receiver>, IDisposable
        {
            public SourceReceiverNeighborCollection(Source container)
            {
                _container = container;
            }

            public virtual void Dispose()
            {
                Clear();
            }

            public void AddRange(params Receiver[] items)
            {
                AddRange((IEnumerable<Receiver>)items);
            }
            public void AddRange(IEnumerable<Receiver> items)
            {
                foreach (Receiver item in items)
                {
                    Add(item);
                }
            }
            public void RemoveRange(params Receiver[] items)
            {
                RemoveRange((IEnumerable<Receiver>)items);
            }
            public void RemoveRange(IEnumerable<Receiver> items)
            {
                foreach (Receiver item in items)
                {
                    Remove(item);
                }
            }

            //ICollection<Receiver>
            public virtual void Add(Receiver item)
            {
                if (!Contains(item))
                {
                    _set.Add(item);
                    item.Sources.Add(_container);
                }
            }

            public virtual bool Contains(Receiver item)
            {
                return _set.Contains(item);
            }

            public virtual bool Remove(Receiver item)
            {
                if (Contains(item))
                {
                    bool ret = _set.Remove(item);
                    item.Sources.Remove(_container);
                    return ret;
                }

                return false;
            }

            public virtual void Clear()
            {
                Receiver[] array = new Receiver[Count];

                CopyTo(array, 0);

                foreach (Receiver item in array)
                {
                    Remove(item);
                }

                _set.Clear();
            }

            public virtual void CopyTo(Receiver[] array, int arrayIndex)
            {
                _set.CopyTo(array, arrayIndex);
            }

            public virtual IEnumerator<Receiver> GetEnumerator()
            {
                return _set.GetEnumerator();
            }

            //ICollection<Receiver>
            public virtual int Count
            {
                get { return _set.Count; }
            }

            public virtual bool IsReadOnly
            {
                get { return (_set as ICollection<Receiver>).IsReadOnly; }
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            private Source _container;
            private Set<Receiver> _set = new Set<Receiver>();
        }
    }
}
