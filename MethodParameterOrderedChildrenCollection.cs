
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
		public MethodParameterOrderedChildrenCollection(Method method)
		{
			parent = method;
			list = new List<Parameter>();
		}

		public  void Dispose()
		{
			this.Clear();
			list = null;
		}

		public virtual void Add(Parameter parameter)
		{
			if (!this.Contains(parameter))
			{
				parameter.ParentMethod = null;
				list.Add(parameter);
				parameter.ParentMethod = parent;
			}
		}

		public virtual void Insert(int index, Parameter parameter)
		{
			if (this.Contains(parameter))
			{
				if (this.IndexOf(parameter) < index)
				{
					index--;
				}
				this.Remove(parameter);
			}
			parameter.ParentMethod = null;
			list.Insert(index, parameter);
			parameter.ParentMethod = parent;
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
				this.Remove(parameter);
			}
			list.Clear();
		}

		public virtual bool Contains(Parameter parameter)
		{
			return list.Contains(parameter);
		}

		public virtual bool Remove(Parameter parameter)
		{
			bool	b;
			b = list.Remove(parameter);
			if (b && parameter.ParentMethod == parent)
			{
				parameter.ParentMethod = null;
			}
			return b;
		}

		public virtual void CopyTo(Parameter[] r, int i)
		{
			list.CopyTo(r, i);
		}

		public virtual IEnumerator<Parameter> GetEnumerator()
		{
			return list.GetEnumerator();
		}

		public virtual void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		public virtual int IndexOf(Parameter parameter)
		{
			return list.IndexOf(parameter);
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return ((ICollection<Parameter>)(list)).IsReadOnly;
			}
		}

		public virtual int Count
		{
			get
			{
				return list.Count;
			}
		}

		public virtual Parameter this [ int index ]
		{
			get
			{
				return list[index];
			}
			set
			{
				this.RemoveAt(index);
                this.Insert(index, value);
			}
		}

		  System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
            return GetEnumerator();
		}

		protected  Method          parent;
		protected  List<Parameter> list;
	}
}
