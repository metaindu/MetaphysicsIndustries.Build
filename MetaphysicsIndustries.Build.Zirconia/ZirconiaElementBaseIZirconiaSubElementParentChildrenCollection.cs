/*****************************************************************************
 *                                                                           *
 *  ZirconiaElementZirconiaSubElementParentChildrenCollection.cs             *
 *  11 January 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An unordered collection of ZirconiaSubElement objects.                   *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Zirconia
{
	public class ZirconiaElementBaseIZirconiaSubElementParentChildrenCollection : ICollection<IZirconiaSubElement>, IDisposable
        //where T : ProjectElement//, new()
	{
        private ZirconiaElementBaseIZirconiaSubElementParentChildrenCollection() { } 
		public ZirconiaElementBaseIZirconiaSubElementParentChildrenCollection(ZirconiaElementBase parent)
		{
			_parent = parent;
		}

		public virtual void Dispose()
		{
			Clear();
			//this._set.Dispose();
            //_set = null;
		}


		//ICollection<ZirconiaSubElement>
		public virtual void Add(IZirconiaSubElement item)
		{
			if (!Contains(item))
			{
                //item.Item = null;
				_set.Add(item);
                //item.Item = _parent;
			}
		}

		public virtual bool Contains(IZirconiaSubElement item)
		{
			return _set.Contains(item);
		}

		public virtual bool Remove(IZirconiaSubElement item)
		{
			if (Contains(item))
			{
                bool ret = _set.Remove(item);
                item.ConnectNullElement();
                //item is now off limits, as it might have been disposed
                //don't access it any more
                return ret;
			}

			return false;
		}

		public virtual void Clear()
		{
			IZirconiaSubElement[] r = new IZirconiaSubElement[Count];

			CopyTo(r, 0);

			foreach (IZirconiaSubElement item in r)
			{
				Remove(item);
			}

			_set.Clear();
		}

		public virtual void CopyTo(IZirconiaSubElement[] array, int arrayIndex)
		{
			_set.CopyTo(array, arrayIndex);
		}

		public virtual IEnumerator<IZirconiaSubElement> GetEnumerator()
		{
			return _set.GetEnumerator();
		}


		//ICollection<ZirconiaSubElement>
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
                return (_set as ICollection<IZirconiaSubElement>).IsReadOnly;
			}
		}

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}


		private ZirconiaElementBase _parent;
        private Set<IZirconiaSubElement> _set = new Set<IZirconiaSubElement>();
	}
}



