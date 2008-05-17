/*****************************************************************************
 *                                                                           *
 *  ZirconiaElementBaseElementSectionBaseOrderedParentChildrenCollection.cs  *
 *  10 January 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An ordered collection of ElementSectionBase objects.                     *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Zirconia
{
    public class ZirconiaElementBaseElementSectionBaseOrderedParentChildrenCollection : IList<ElementSectionBase>, IDisposable
        //where TChild : Project, new()
	{
        private ZirconiaElementBaseElementSectionBaseOrderedParentChildrenCollection() { } 
        public ZirconiaElementBaseElementSectionBaseOrderedParentChildrenCollection(ZirconiaElementBase parent)
		{
			_parent = parent;
		}

		public virtual void Dispose()
		{
			Clear();
		}


		//ICollection<ElementSectionBase>
		public virtual void Add(ElementSectionBase item)
		{
			if (!Contains(item))
			{
				item.ParentZirconiaElementBase = null;
				_list.Add(item);
				item.ParentZirconiaElementBase = _parent;
			}
		}

        public virtual bool Contains(ElementSectionBase item)
		{
			return _list.Contains(item);
		}

        public virtual bool Remove(ElementSectionBase item)
		{
			if (Contains(item))
			{
                bool b = _list.Remove(item);
                item.ParentZirconiaElementBase = null;
                return b;
			}

			return false;
		}

		public virtual void Clear()
		{
            ElementSectionBase[] r = new ElementSectionBase[Count];

			CopyTo(r, 0);

            foreach (ElementSectionBase item in r)
			{
				Remove(item);
			}

			_list.Clear();
		}

        public virtual void CopyTo(ElementSectionBase[] array, int arrayIndex)
		{
			_list.CopyTo(array, arrayIndex);
		}

        public virtual IEnumerator<ElementSectionBase> GetEnumerator()
		{
			return _list.GetEnumerator();
		}


		//IList<ElementSectionBase>
        public virtual int IndexOf(ElementSectionBase item)
		{
			return _list.IndexOf(item);
		}

        public virtual void Insert(int index, ElementSectionBase item)
		{
			if (Contains(item))
			{
				if (IndexOf(item) < index)
				{
					index--;
				}
		
				Remove(item);
			}

            item.ParentZirconiaElementBase = null;
			_list.Insert(index, item);
            item.ParentZirconiaElementBase = _parent;
		}

		public virtual void RemoveAt(int index)
		{
			Remove(this[index]);
		}


		//ICollection<ElementSectionBase>
		public virtual int Count
		{
			get
			{
				return _list.Count;
			}
		}

		public virtual bool IsReadOnly
		{
			get
			{
                return (_list as ICollection<ElementSectionBase>).IsReadOnly;
			}
		}

		//IList<ElementSectionBase>
        public virtual ElementSectionBase this[int index]
		{
			get
			{
				return _list[index];
			}
			set
			{
				RemoveAt(index);
				Insert(index, value);
			}
		}

		System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}


        private ZirconiaElementBase _parent;
        private List<ElementSectionBase> _list = new List<ElementSectionBase>();
    }
}