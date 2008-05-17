using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    //[System.Reflection.DefaultMember("Item")] 
    [System.ComponentModel.Editor(typeof(System.ComponentModel.Design.CollectionEditor), typeof(System.Drawing.Design.UITypeEditor))]
    public partial class LocalVarWrapperList : IList<LocalVarWrapper>, System.Collections.IList
    {
        private IList<LocalVarWrapper> _list;
        private ICollection<LocalVar> _parent;
        public LocalVarWrapperList()
        {
            _list = new List<LocalVarWrapper>();
        }
        public LocalVarWrapperList(ICollection<LocalVar> parent)
        {
            // _list = __list;
            _list = new List<LocalVarWrapper>(parent.Count);
            _parent = parent;
            foreach (LocalVar p in parent)
            {
                _list.Add(new LocalVarWrapper(p, null, null));
            }
        }

        #region IList<LocalVarWrapper> Members

        public int IndexOf(LocalVarWrapper item)
        {
            return _list.IndexOf(item);
        }

        public void Insert(int index, LocalVarWrapper item)
        {
            _list.Insert(index, item);
            //_parent.Insert(index, item.LocalVar);
            _parent.Add(item.LocalVar);
        }

        public void RemoveAt(int index)
        {
            //_parent.RemoveAt(index);
            _parent.Remove(_list[index].LocalVar);
            _list.RemoveAt(index);
        }

        public LocalVarWrapper this[int index]
        {
            get
            {
                return _list[index];
            }
            set
            {
                _list[index] = value;
            }
        }

        #endregion

        #region ICollection<LocalVarWrapper> Members

        public void Add(LocalVarWrapper item)
        {
            _list.Add(item);
            _parent.Add(item.LocalVar);
        }

        public void Clear()
        {
            _list.Clear();
            _parent.Clear();
        }

        public bool Contains(LocalVarWrapper item)
        {
            return _list.Contains(item);
        }

        public void CopyTo(LocalVarWrapper[] array, int arrayIndex)
        {
            _list.CopyTo(array, arrayIndex);
        }

        public int Count
        {
            get { return _list.Count; }
        }

        public bool IsReadOnly
        {
            get { return _list.IsReadOnly; }
        }

        public bool Remove(LocalVarWrapper item)
        {
            _list.Remove(item);
            return _parent.Remove(item.LocalVar);
        }

        #endregion

        #region IEnumerable<LocalVarWrapper> Members

        public IEnumerator<LocalVarWrapper> GetEnumerator()
        {
            return _list.GetEnumerator();
        }

        #endregion

        #region IEnumerable Members

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return _list.GetEnumerator();
        }

        #endregion

        #region IList Members

        public int Add(object value)
        {
            this.Add((LocalVarWrapper)(value));
            return this.Count - 1;
        }

        public bool Contains(object value)
        {
            return this.Contains((LocalVarWrapper)(value));
        }

        public int IndexOf(object value)
        {
            return this.IndexOf((LocalVarWrapper)(value));
        }

        public void Insert(int index, object value)
        {
            this.Insert(index, (LocalVarWrapper)(value));
        }

        public bool IsFixedSize
        {
            get { return ((System.Collections.IList)(_parent)).IsFixedSize; }
        }

        public void Remove(object value)
        {
            this.Remove((LocalVarWrapper)(value));
        }

        object System.Collections.IList.this[int index]
        {
            get
            {
                return this[index];
            }
            set
            {
                this[index] = (LocalVarWrapper)(value);
            }
        }

        #endregion

        #region ICollection Members

        public void CopyTo(Array array, int index)
        {
            this.CopyTo((LocalVarWrapper[])array, index);
        }

        public bool IsSynchronized
        {
            get { return false; }
        }

        public object SyncRoot
        {
            get { throw new Exception("The method or operation is not implemented."); }
        }

        #endregion
    }
}
