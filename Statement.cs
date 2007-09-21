
/*****************************************************************************
 *                                                                           *
 *  Statement.cs                                                             *
 *  12 April 2007                                                            *
 *  Date Generated: 19 September 2007                                        *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "".                                            *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Serialization;



namespace MetaphysicsIndustries.Build
{

	public abstract partial class Statement : ISerializable, IDisposable, IProjectElement
	{
		public Statement()
		{
		}

		public virtual void Dispose()
		{
		}

		public virtual void Serialize(SerializationContext ser)
		{
			InternalSerialize(ser);
		}

		public virtual void Deserialize(DeserializationContext des)
		{
			InternalDeserialize(des);
		}

		public IStatementContainer ParentStatementContainer
		{
			get
			{
				return _parentStatementContainer;
			}

			set
			{
				if (_parentStatementContainer != value)
				{
					OnParentStatementContainerChanging(new EventArgs());

					_parentStatementContainer = value;

					OnParentStatementContainerChanged(new EventArgs());
				}
			}
		}
		public IStatementContainerBase ParentStatementContainerBase
		{
			get
			{
				return _parentStatementContainerBase;
			}

			set
			{
				if (_parentStatementContainerBase != value)
				{
					_parentStatementContainerBase = value;
				}
			}
		}

		public event EventHandler ParentStatementContainerChanging;
		public event EventHandler ParentStatementContainerChanged;

		protected abstract void InternalSerialize(SerializationContext ser);
		protected abstract void InternalDeserialize(DeserializationContext des);
		protected void OnParentStatementContainerChanging(EventArgs e)
		{
			if (ParentStatementContainerChanging != null)
			{
				ParentStatementContainerChanging(this, e);
			}
		}
		protected void OnParentStatementContainerChanged(EventArgs e)
		{
			if (ParentStatementContainerChanged != null)
			{
				ParentStatementContainerChanged(this, e);
			}
		}
		private IStatementContainer _parentStatementContainer;
		private IStatementContainerBase _parentStatementContainerBase;

	}
}


