/*****************************************************************************
 *                                                                           *
 *  TypeTypeParentChildrenCollection.cs                                      *
 *  4 March 2010                                                             *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2010 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of Type objects.                                 *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class TypeTypeParentChildrenCollection : ICollection<Type>, IDisposable
    {
        public TypeTypeParentChildrenCollection(Type container)
        {
            _container = container;
        }

        public virtual void Dispose()
        {
            Clear();
        }

        public void AddRange(params Type[] items)
        {
            AddRange((IEnumerable<Type>)items);
        }
        public void AddRange(IEnumerable<Type> items)
        {
            foreach (Type item in items)
            {
                Add(item);
            }
        }
        public void RemoveRange(params Type[] items)
        {
            RemoveRange((IEnumerable<Type>)items);
        }
        public void RemoveRange(IEnumerable<Type> items)
        {
            foreach (Type item in items)
            {
                Remove(item);
            }
        }

        //ICollection<Type>
        public virtual void Add(Type item)
        {
            if (!Contains(item))
            {
                _set.Add(item);
                item.ParentType = _container;
             }
        }

        public virtual bool Contains(Type item)
        {
            return _set.Contains(item);
        }

        public virtual bool Remove(Type item)
        {
            if (Contains(item))
            {
                bool ret = _set.Remove(item);
                item.ParentType = null;
                return ret;
            }

            return false;
        }

        public virtual void Clear()
        {
            Type[] array = new Type[Count];

            CopyTo(array, 0);

            foreach (Type item in array)
            {
                Remove(item);
            }

            _set.Clear();
        }

        public virtual void CopyTo(Type[] array, int arrayIndex)
        {
            _set.CopyTo(array, arrayIndex);
        }

        public virtual IEnumerator<Type> GetEnumerator()
        {
            return _set.GetEnumerator();
        }

        //ICollection<Type>
        public virtual int Count
        {
            get { return _set.Count; }
        }

        public virtual bool IsReadOnly
        {
            get { return (_set as ICollection<Type>).IsReadOnly; }
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private Type _container;
        private Set<Type> _set = new Set<Type>();
    }
}
