/*****************************************************************************
 *                                                                           *
 *  DecompilerFlowDecompilerFlowNeighborTargetsCollection.cs                 *
 *  13 January 2010                                                          *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2010 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of DecompilerFlow graph.                       *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class DecompilerFlowDecompilerFlowNeighborTargetsCollection : ICollection<DecompilerFlow>, IDisposable
    {
        public DecompilerFlowDecompilerFlowNeighborTargetsCollection(DecompilerFlow container)
        {
            _container = container;
        }

        public virtual void Dispose()
        {
            Clear();
        }

        public void AddRange(params DecompilerFlow[] items)
        {
            AddRange((IEnumerable<DecompilerFlow>)items);
        }
        public void AddRange(IEnumerable<DecompilerFlow> items)
        {
            foreach (DecompilerFlow item in items)
            {
                Add(item);
            }
        }
        public void RemoveRange(params DecompilerFlow[] items)
        {
            RemoveRange((IEnumerable<DecompilerFlow>)items);
        }
        public void RemoveRange(IEnumerable<DecompilerFlow> items)
        {
            foreach (DecompilerFlow item in items)
            {
                Remove(item);
            }
        }

        //ICollection<DecompilerFlow>
        public virtual void Add(DecompilerFlow item)
        {
            if (!Contains(item))
            {
                _set.Add(item);
                item.Sources.Add(_container);
            }
        }

        public virtual bool Contains(DecompilerFlow item)
        {
            return _set.Contains(item);
        }

        public virtual bool Remove(DecompilerFlow item)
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
            DecompilerFlow[] array = new DecompilerFlow[Count];

            CopyTo(array, 0);

            foreach (DecompilerFlow item in array)
            {
                Remove(item);
            }

            _set.Clear();
        }

        public virtual void CopyTo(DecompilerFlow[] array, int arrayIndex)
        {
            _set.CopyTo(array, arrayIndex);
        }

        public virtual IEnumerator<DecompilerFlow> GetEnumerator()
        {
            return _set.GetEnumerator();
        }

        //ICollection<DecompilerFlow>
        public virtual int Count
        {
            get { return _set.Count; }
        }

        public virtual bool IsReadOnly
        {
            get { return (_set as ICollection<DecompilerFlow>).IsReadOnly; }
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private DecompilerFlow _container;
        private Set<DecompilerFlow> _set = new Set<DecompilerFlow>();
    }
}
