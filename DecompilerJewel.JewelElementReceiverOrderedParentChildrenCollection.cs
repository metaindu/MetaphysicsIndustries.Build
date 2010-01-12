/*****************************************************************************
 *                                                                           *
 *  JewelElementReceiverOrderedParentChildrenCollection.cs                   *
 *  23 December 2009                                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2009 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  An ordered collection of Receiver objects.                               *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public partial class DecompilerJewel : MetaphysicsIndustries.Crystalline.CrystallineControl
    {
        public class JewelElementReceiverOrderedParentChildrenCollection : IList<Receiver>, IDisposable
        {
            public JewelElementReceiverOrderedParentChildrenCollection(JewelElement container)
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
                    _list.Add(item);
                    item.ParentJewelElement = _container;

                    OnCountChanged();
                }
            }

            public virtual bool Contains(Receiver item)
            {
                return _list.Contains(item);
            }

            public virtual bool Remove(Receiver item)
            {
                if (Contains(item))
                {
                    bool ret = _list.Remove(item);
                    item.ParentJewelElement = null;

                    OnCountChanged();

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

                _list.Clear();

                OnCountChanged();
            }

            public virtual void CopyTo(Receiver[] array, int arrayIndex)
            {
                _list.CopyTo(array, arrayIndex);
            }

            public virtual IEnumerator<Receiver> GetEnumerator()
            {
                return _list.GetEnumerator();
            }

            //IList<Receiver>
            public virtual int IndexOf(Receiver item)
            {
                return _list.IndexOf(item);
            }

            public virtual void Insert(int index, Receiver item)
            {
                if (Contains(item))
                {
                    if (IndexOf(item) < index)
                    {
                        index--;
                    }

                    Remove(item);
                }

                item.ParentJewelElement = null;
                _list.Insert(index, item);
                item.ParentJewelElement = _container;

                OnCountChanged();
            }

            public virtual void RemoveAt(int index)
            {
                Remove(this[index]);
            }

            //ICollection<Receiver>
            public virtual int Count
            {
                get { return _list.Count; }
            }

            public virtual bool IsReadOnly
            {
                get { return (_list as ICollection<Receiver>).IsReadOnly; }
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            //IList<Receiver>
            public virtual Receiver this[int index]
            {
                get { return _list[index]; }
                set
                {
                    RemoveAt(index);
                    Insert(index, value);
                }
            }

            private JewelElement _container;
            private List<Receiver> _list = new List<Receiver>();

            public event EventHandler CountChanged;

            protected void OnCountChanged()
            {
                if (CountChanged != null)
                {
                    EventArgs e = new EventArgs();

                    CountChanged(this, e);
                }
            }
        }
    }
}
