
/*****************************************************************************
 *                                                                           *
 *  ProjectInterlinkingParentChildrenCollection.cs                           *
 *  25 December 2007                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of Interlinking objects.                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class ProjectInterlinkingParentChildrenCollection : ICollection<Interlinking>, IDisposable
	{
        private ProjectInterlinkingParentChildrenCollection() { } 
		public ProjectInterlinkingParentChildrenCollection(Project parent)
		{
			_parent = parent;
		}

		public virtual void Dispose()
		{
			Clear();
			//_set.Dispose();
            //_set = null;
		}


		//ICollection<Interlinking>
		public virtual void Add(Interlinking item)
		{
			if (!Contains(item))
			{
				item.SetParentProject(null);
				_set.Add(item);
                item.SetParentProject(_parent);
			}
		}

		public virtual bool Contains(Interlinking item)
		{
			return _set.Contains(item);
		}

		public virtual bool Remove(Interlinking item)
		{
			if (Contains(item))
			{
                bool ret = _set.Remove(item);
                item.SetParentProject(null);
                return ret;
			}

			return false;
		}

		public virtual void Clear()
		{
			Interlinking[] r = new Interlinking[Count];

			CopyTo(r, 0);

			foreach (Interlinking item in r)
			{
				Remove(item);
			}

			_set.Clear();
		}

		public virtual void CopyTo(Interlinking[] array, int arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public virtual IEnumerator<Interlinking> GetEnumerator()
		{
			return _set.GetEnumerator();
		}


		//ICollection<Interlinking>
		public virtual int Count
		{
			get
			{
				return _set.Count;
			}
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return (_set as ICollection<Interlinking>).IsReadOnly;
			}
		}

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}


		private Project _parent;
		private Set<Interlinking> _set = new Set<Interlinking>();
	}
}



