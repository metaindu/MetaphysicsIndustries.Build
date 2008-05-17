using System;
using System.Collections.Generic;
using System.Text;

namespace MetaphysicsIndustries.Build.ZirconiaTreeControl
{
    //[System.Reflection.DefaultMember("Item")] 
    [System.ComponentModel.Editor(typeof(System.ComponentModel.Design.CollectionEditor), typeof(System.Drawing.Design.UITypeEditor))]
    public partial class ParameterWrapperList : IList<ParameterWrapper>, System.Collections.IList
    {
        private IList<ParameterWrapper> _list;
        private IList<Parameter> _parent;
        public ParameterWrapperList()
        {
            _list = new List<ParameterWrapper>();
        }
        public ParameterWrapperList(IList<Parameter> __list)
        {
           // _list = __list;
            _list = new List<ParameterWrapper>(__list.Count);
            _parent = __list;
            foreach (Parameter p in __list)
            {
                _list.Add(new ParameterWrapper(p, null, null));
            }
        }

        #region IList<ParameterWrapper> Members

        public int IndexOf(ParameterWrapper item)
        {
            return _list.IndexOf(item);
        }

        public void Insert(int index, ParameterWrapper item)
        {
            _list.Insert(index, item);
            _parent.Insert(index, item.Parameter);
        }

        public void RemoveAt(int index)
        {
            _list.RemoveAt(index);
            _parent.RemoveAt(index);
        }

        public ParameterWrapper this[int index]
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

        #region ICollection<ParameterWrapper> Members

        public void Add(ParameterWrapper item)
        {
            _list.Add(item);
            _parent.Add(item.Parameter);
        }

        public void Clear()
        {
            _list.Clear();
            _parent.Clear();
        }

        public bool Contains(ParameterWrapper item)
        {
            return _list.Contains(item);
        }

        public void CopyTo(ParameterWrapper[] array, int arrayIndex)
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

        public bool Remove(ParameterWrapper item)
        {
            _list.Remove(item);
            return _parent.Remove(item.Parameter);
        }

        #endregion

        #region IEnumerable<ParameterWrapper> Members

        public IEnumerator<ParameterWrapper> GetEnumerator()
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
            this.Add((ParameterWrapper)(value));
            return this.Count - 1;
        }

        public bool Contains(object value)
        {
            return this.Contains((ParameterWrapper)(value));
        }

        public int IndexOf(object value)
        {
            return this.IndexOf((ParameterWrapper)(value));
        }

        public void Insert(int index, object value)
        {
            this.Insert(index, (ParameterWrapper)(value));
        }

        public bool IsFixedSize
        {
            get { return ((System.Collections.IList)(_parent)).IsFixedSize; }
        }

        public void Remove(object value)
        {
            this.Remove((ParameterWrapper)(value));
        }

        object System.Collections.IList.this[int index]
        {
            get
            {
                return this[index];
            }
            set
            {
                this[index] = (ParameterWrapper)(value);
            }
        }

        #endregion

        #region ICollection Members

        public void CopyTo(Array array, int index)
        {
            this.CopyTo((ParameterWrapper[])array, index);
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
