/*****************************************************************************
 *                                                                           *
 *  ReceiverSourceNeighborCollection.cs                                      *
 *  23 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of Source objects.                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        public class ReceiverSourceNeighborCollection : ICollection<Source>, IDisposable
        {
            public ReceiverSourceNeighborCollection(Receiver container)
            {
                _container = container;
            }

            public virtual void Dispose()
            {
                Clear();
            }

            public void AddRange(params Source[] items)
            {
                AddRange((IEnumerable<Source>)items);
            }
            public void AddRange(IEnumerable<Source> items)
            {
                foreach (Source item in items)
                {
                    Add(item);
                }
            }
            public void RemoveRange(params Source[] items)
            {
                RemoveRange((IEnumerable<Source>)items);
            }
            public void RemoveRange(IEnumerable<Source> items)
            {
                foreach (Source item in items)
                {
                    Remove(item);
                }
            }

            //ICollection<Source>
            public virtual void Add(Source item)
            {
                if (!Contains(item))
                {
                    _set.Add(item);
                    item.Receivers.Add(_container);
                }
            }

            public virtual bool Contains(Source item)
            {
                return _set.Contains(item);
            }

            public virtual bool Remove(Source item)
            {
                if (Contains(item))
                {
                    bool ret = _set.Remove(item);
                    item.Receivers.Remove(_container);
                    return ret;
                }

                return false;
            }

            public virtual void Clear()
            {
                Source[] array = new Source[Count];

                CopyTo(array, 0);

                foreach (Source item in array)
                {
                    Remove(item);
                }

                _set.Clear();
            }

            public virtual void CopyTo(Source[] array, int arrayIndex)
            {
                _set.CopyTo(array, arrayIndex);
            }

            public virtual IEnumerator<Source> GetEnumerator()
            {
                return _set.GetEnumerator();
            }

            //ICollection<Source>
            public virtual int Count
            {
                get { return _set.Count; }
            }

            public virtual bool IsReadOnly
            {
                get { return (_set as ICollection<Source>).IsReadOnly; }
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            private Receiver _container;
            private Set<Source> _set = new Set<Source>();
        }
    }
}
