
/*****************************************************************************
 *                                                                           *
 *  GenericTypeParameterCollection.cs                                        *
 *  15 May 2007                                                              *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  Converted from C++ to C# on 4 August 2007                                *
 *                                                                           *
 *  A list of generic type parameters used by Build.Type.                    *
 *                                                                           *
 *****************************************************************************/

using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;
using System.ComponentModel;

namespace MetaphysicsIndustries.Build
{
	public class GenericTypeParameterCollection : IList<GenericTypeParameter>
	{
		public GenericTypeParameterCollection()
		{
			_list = new List<GenericTypeParameter>();
		}

		public  void Dispose()
		{
			this.Clear();
			if (_list != null)
			{
				_list.Clear();
				_list = null;
			}
		}

		public virtual void Insert(int index, GenericTypeParameter item)
		{
			GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item, index);
			this.OnInserting(e);
			if (!e.Cancel)
			{
				_list.Insert(index, item);
				this.OnInserted(new GtpcEventArgs(item, index));
			}
		}

		public virtual bool Contains(GenericTypeParameter item)
		{
			return _list.Contains(item);
		}

		public virtual void Clear()
		{
			CancelEventArgs	e = new CancelEventArgs();
			this.OnClearing(e);
			if (!e.Cancel)
			{
				_list.Clear();
				this.OnCleared(new EventArgs());
			}
		}

		public virtual bool Remove(GenericTypeParameter item)
		{
			GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item);
			this.OnRemoving(e);
            if (!e.Cancel)
			{
				bool	ret;
				ret = _list.Remove(item);
				this.OnRemoved(new GtpcEventArgs(item));
				return ret;
			}
			return false;
		}

		public virtual IEnumerator<GenericTypeParameter> GetEnumerator()
		{
			return _list.GetEnumerator();
		}

		public virtual void Add(GenericTypeParameter item)
		{
			GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item);
			this.OnAdding(e);
            if (!e.Cancel)
			{
				_list.Add(item);
				this.OnAdded(new GtpcEventArgs(item));
			}
		}

		public virtual void CopyTo(GenericTypeParameter[] array, int arrayIndex)
		{
			_list.CopyTo(array, arrayIndex);
		}

		public virtual void RemoveAt(int index)
		{
			GenericTypeParameter	item = _list[index];
			GtpcCancelEventArgs	e = new GtpcCancelEventArgs(item, index);
			this.OnRemovingAt(e);
            if (!e.Cancel)
			{
				_list.RemoveAt(index);
				this.OnRemovedAt(new GtpcEventArgs(item, index));
			}
		}

		public virtual int IndexOf(GenericTypeParameter item)
		{
			return _list.IndexOf(item);
		}

		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public virtual int Count
		{
			get
			{
				return _list.Count;
			}
		}

		public virtual GenericTypeParameter this [ int index ]
		{
			get
			{
				return _list[index];
			}
			set
			{
				GenericTypeParameter	prevItem = _list[index];
                GtpcSetCancelEventArgs e = new GtpcSetCancelEventArgs(value, prevItem, index);
				this.OnSetting(e);
				if (!e.Cancel)
				{
					_list[index] = value;
                    this.OnSetted(new GtpcSetEventArgs(value, prevItem, index));
				}
			}
		}

		public  event GtpcEventHandler Removed;

		public  event GtpcSetCancelEventHandler Setting;

		public  event GtpcCancelEventHandler RemovingAt;

		public  event GtpcCancelEventHandler Adding;

		public  event GtpcEventHandler Added;

		public  event GtpcEventHandler RemovedAt;

		public  event EventHandler Cleared;

		public  event GtpcCancelEventHandler Removing;

		public  event GtpcEventHandler Inserted;

		public  event GtpcSetEventHandler Setted;

		public  event GtpcCancelEventHandler Inserting;

		public  event CancelEventHandler Clearing;

		protected virtual void OnClearing(CancelEventArgs e)
		{
            if (this.Clearing != null)
            {
                this.Clearing(this, e);
            }
		}

		protected virtual void OnInserted(GtpcEventArgs e)
		{
            if (this.Inserted != null)
            {
			    this.Inserted(this, e);
            }
		}

		protected virtual void OnRemoving(GtpcCancelEventArgs e)
		{
            if (this.Removing != null)
            {
	    		this.Removing(this, e);
            }
		}

		protected virtual void OnRemovingAt(GtpcCancelEventArgs e)
		{
            if (this.RemovingAt != null)
            {
		    	this.RemovingAt(this, e);
            }
		}

		   System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
            return GetEnumerator();
		}

		protected virtual void OnSetting(GtpcSetCancelEventArgs e)
		{
            if (this.Setting != null)
            {
	    		this.Setting(this, e);
            }
		}

		protected virtual void OnAdding(GtpcCancelEventArgs e)
		{
            if (this.Adding != null)
            {
		    	this.Adding(this, e);
            }
		}

		protected virtual void OnAdded(GtpcEventArgs e)
		{
            if (this.Added != null)
            {
		    	this.Added(this, e);
            }
		}

		protected virtual void OnRemovedAt(GtpcEventArgs e)
		{
            if (this.RemovedAt != null)
            {
		    	this.RemovedAt(this, e);
            }
		}

		protected virtual void OnCleared(EventArgs e)
		{
            if (this.Cleared != null)
            {
			    this.Cleared(this, e);
            }
		}

		protected virtual void OnSetted(GtpcSetEventArgs e)
		{
            if (this.Setted != null)
            {
		    	this.Setted(this, e);
            }
		}

		protected virtual void OnRemoved(GtpcEventArgs e)
		{
            if (this.Removed != null)
            {
                this.Removed(this, e);
            }
		}

		protected virtual void OnInserting(GtpcCancelEventArgs e)
		{
            if (this.Inserting != null)
            {
	    		this.Inserting(this, e);
            }
		}

		private  List<GenericTypeParameter> _list;
	}
}
