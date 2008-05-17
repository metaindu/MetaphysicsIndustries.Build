/*****************************************************************************
 *                                                                           *
 *  ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection.cs *
 *  10 January 2008                                                          *
 *  Project: Zirconia                                                        *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2008 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An ordered collection of SubElementBase objects.                         *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build.Zirconia
{
	public class ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection : IList<SubElementBase>, IDisposable
        //where SubElementBase : ProjectElement, new()
	{
        private ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection() { } 
        public ISubElementBaseContainerSubElementBaseOrderedParentChildrenCollection(ISubElementBaseContainer parent)
		{
			_parent = parent;
		}

		public virtual void Dispose()
		{
			Clear();
		}


        //ICollection<SubElementBase>
		public virtual void Add(SubElementBase item)
		{
			if (!Contains(item))
			{
				item.ParentSubElementBaseContainer = null;
				_list.Add(item);
                item.ParentSubElementBaseContainer = _parent;

                _parent.UpdateSizeForMembers();
			}
		}

        public virtual bool Contains(SubElementBase item)
		{
			return _list.Contains(item);
		}

        public virtual bool Remove(SubElementBase item)
		{
			if (Contains(item))
			{
                bool ret = _list.Remove(item);

                if (item is IZirconiaSubElement)
                {
                    ((IZirconiaSubElement)item).ConnectNullElement();
                }

                item.ParentSubElementBaseContainer = null;

                _parent.UpdateSizeForMembers();

                return ret;
			}

			return false;
		}

		public virtual void Clear()
		{
            SubElementBase[] r = new SubElementBase[Count];

			CopyTo(r, 0);

            foreach (SubElementBase item in r)
			{
				Remove(item);
			}

			_list.Clear();
            _parent.UpdateSizeForMembers();
        }

        public virtual void CopyTo(SubElementBase[] array, int arrayIndex)
		{
			_list.CopyTo(array, arrayIndex);
		}

        public virtual IEnumerator<SubElementBase> GetEnumerator()
		{
			return _list.GetEnumerator();
		}


        //IList<SubElementBase>
        public virtual int IndexOf(SubElementBase item)
		{
			return _list.IndexOf(item);
		}

        public virtual void Insert(int index, SubElementBase item)
		{
			if (Contains(item))
			{
				if (IndexOf(item) < index)
				{
					index--;
				}
		
				Remove(item);
			}

            item.ParentSubElementBaseContainer = null;
			_list.Insert(index, item);
            item.ParentSubElementBaseContainer = _parent;

            _parent.UpdateSizeForMembers();
        }

		public virtual void RemoveAt(int index)
		{
			Remove(this[index]);
		}


        //ICollection<SubElementBase>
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
                return (_list as ICollection<SubElementBase>).IsReadOnly;
			}
		}

        //IList<SubElementBase>
        public virtual SubElementBase this[int index]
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


		private ISubElementBaseContainer _parent;
        private List<SubElementBase> _list = new List<SubElementBase>();
	}
}



