
/*****************************************************************************
 *                                                                           *
 *  IStatementContainerStatementOrderedChildrenCollection.cs                 *
 *  11 April 2007                                                            *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  An ordered collection of Statement objects.                              *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;

namespace MetaphysicsIndustries.Build
{
	public class IStatementContainerStatementOrderedChildrenCollection : IList<Statement>
	{
		public IStatementContainerStatementOrderedChildrenCollection(IStatementContainer sc)
		{
			parent = sc;
			list = new List<Statement>();
		}

		public  void Dispose()
		{
			this.Clear();
			list = null;
		}

		public virtual void Add(Statement statement)
		{
			if (!this.Contains(statement))
			{
				statement.ParentStatementContainer = null;
				list.Add(statement);
				statement.ParentStatementContainer = parent;
			}
		}

        public virtual void AddRange(IEnumerable<Statement> statements)
        {
            if (statements == null) { throw new ArgumentNullException("statements"); }

            foreach (Statement item in statements)
            {
                Add(item);
            }
        }

		public virtual void Insert(int index, Statement statement)
		{
			if (this.Contains(statement))
			{
				if (this.IndexOf(statement) < index)
				{
					index--;
				}
				this.Remove(statement);
			}
			statement.ParentStatementContainer = null;
			list.Insert(index, statement);
			statement.ParentStatementContainer = parent;
		}

		public virtual void Clear()
		{
			List<Statement>	r;
			r = new List<Statement>();
			foreach (Statement statement in this)
			{
				r.Add(statement);
			}
			foreach (Statement statement in r)
			{
				this.Remove(statement);
			}
			list.Clear();
		}

		public virtual bool Contains(Statement statement)
		{
			return list.Contains(statement);
		}

		public virtual bool Remove(Statement statement)
		{
			bool	b;
			b = list.Remove(statement);
			if (b && statement.ParentStatementContainer == parent)
			{
				statement.ParentStatementContainer = null;
			}
			return b;
		}

		public virtual void CopyTo(Statement[] r, int i)
		{
			list.CopyTo(r, i);
		}

		public virtual IEnumerator<Statement> GetEnumerator()
		{
			return list.GetEnumerator();
		}

		public virtual void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		public virtual int IndexOf(Statement statement)
		{
			return list.IndexOf(statement);
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return ((ICollection<Statement>)(list)).IsReadOnly;
			}
		}

		public virtual int Count
		{
			get
			{
				return list.Count;
			}
		}

		public virtual Statement this [ int index ]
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

		protected  IStatementContainer parent;
		protected  List<Statement>     list;
	}
}
