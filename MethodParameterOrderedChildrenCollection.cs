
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
        private MethodParameterOrderedChildrenCollection() { } 
		public MethodParameterOrderedChildrenCollection(Method method)
		{
			_parent = method;
			_list = new List<Parameter>();
		}

		public  void Dispose()
		{
			Clear();
            //_list = null;
		}

		public virtual void Add(Parameter parameter)
		{
			if (!Contains(parameter) && parameter.ParentMethod != _parent)
			{
				parameter.ParentMethod = null;
				_list.Add(parameter);
				parameter.ParentMethod = _parent;
			}
		}

		public virtual void Insert(int index, Parameter parameter)
		{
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
			List<Parameter>	r;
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
			bool	b;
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
			Remove(this[index]);
		}

		public virtual int IndexOf(Parameter parameter)
		{
			return _list.IndexOf(parameter);
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return ((ICollection<Parameter>)(_list)).IsReadOnly;
			}
		}

		public virtual int Count
		{
			get
			{
				return _list.Count;
			}
		}

		public virtual Parameter this [ int index ]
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

        private Method _parent;
        private List<Parameter> _list;
	}
}
