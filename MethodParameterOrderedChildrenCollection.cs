
/*****************************************************************************
 *                                                                           *
 *  MethodParameterOrderedChildrenCollection.cs                              *
 *  22 March 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An ordered collection of Parameter objects.                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
    public class MethodParameterOrderedChildrenCollection : IList<Parameter>
    {
        //private MethodParameterOrderedChildrenCollection() { } 
        public MethodParameterOrderedChildrenCollection(Method method)
            : this(method, false)
        {
        }
        public MethodParameterOrderedChildrenCollection(Method method, bool isReadOnly, params Parameter[] parameters)
            : this(method, isReadOnly, (IEnumerable<Parameter>)parameters)
        {
        }
        public MethodParameterOrderedChildrenCollection(Method method, bool isReadOnly, IEnumerable<Parameter> parameters)
        {
            _parent = method;
            _list = new List<Parameter>();
            Collection.AddRange(this, parameters);
            _isReadOnly = isReadOnly;
        }

        public void Dispose()
        {
            //ewww...
            bool b = IsReadOnly;
            _isReadOnly = false;
            Clear();
            _isReadOnly = b;

            //_list = null;
        }

        public virtual void Add(Parameter parameter)
        {
            if (IsReadOnly) { throw new NotSupportedException("The collection is read-only"); }

            if (!Contains(parameter) && parameter.ParentMethod != _parent)
            {
                parameter.ParentMethod = null;
                _list.Add(parameter);
                parameter.ParentMethod = _parent;
            }
        }

        public virtual void Insert(int index, Parameter parameter)
        {
            if (IsReadOnly) { throw new NotSupportedException("The collection is read-only"); }

            if (Contains(parameter))
            {
                if (IndexOf(parameter) < index)
                {
                    index--;
                }
                Remove(parameter);
            }
            parameter.ParentMethod = null;
            _list.Insert(index, parameter);
            parameter.ParentMethod = _parent;
        }

        public virtual void Clear()
        {
            if (IsReadOnly) { throw new NotSupportedException("The collection is read-only"); }

            List<Parameter> r;
            r = new List<Parameter>();
            foreach (Parameter parameter in this)
            {
                r.Add(parameter);
            }
            foreach (Parameter parameter in r)
            {
                Remove(parameter);
            }
            _list.Clear();
        }

        public virtual bool Contains(Parameter parameter)
        {
            return _list.Contains(parameter);
        }

        public virtual bool Remove(Parameter parameter)
        {
            if (IsReadOnly) { throw new NotSupportedException("The collection is read-only"); }

            bool b;
            b = _list.Remove(parameter);
            if (b && parameter.ParentMethod == _parent)
            {
                parameter.ParentMethod = null;
            }
            return b;
        }

        public virtual void CopyTo(Parameter[] r, int i)
        {
            _list.CopyTo(r, i);
        }

        public virtual IEnumerator<Parameter> GetEnumerator()
        {
            return _list.GetEnumerator();
        }

        public virtual void RemoveAt(int index)
        {
            if (IsReadOnly) { throw new NotSupportedException("The collection is read-only"); }

            Remove(this[index]);
        }

        public virtual int IndexOf(Parameter parameter)
        {
            return _list.IndexOf(parameter);
        }

        private bool _isReadOnly = false;
        public virtual bool IsReadOnly
        {
            get
            {
                return _isReadOnly; //((ICollection<Parameter>)(_list)).IsReadOnly;
            }
        }

        public virtual int Count
        {
            get
            {
                return _list.Count;
            }
        }

        public virtual Parameter this[int index]
        {
            get
            {
                return _list[index];
            }
            set
            {
                if (IsReadOnly) { throw new NotSupportedException("The collection is read-only"); }

                RemoveAt(index);
                Insert(index, value);
            }
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private Method _parent;
        private List<Parameter> _list;

        public Parameter[] ToArray()
        {
            return _list.ToArray();
        }
    }
}
