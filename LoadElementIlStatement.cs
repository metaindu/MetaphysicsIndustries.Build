
/*****************************************************************************
 *                                                                           *
 *  LoadElementIlStatement.cs                                                *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "load element il il".                          *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class LoadElementIlStatement : IlStatement
	{
		public LoadElementIlStatement()
		{
		}

		public LoadElementIlStatement(Type initialType)
		{

			Type = initialType;
		}


		public override ProjectElement Clone()
		{
			LoadElementIlStatement dest = (LoadElementIlStatement)base.Clone();
			CloneLoadElementIlStatement(dest, this);
			return dest;
		}

		public override byte IlByte
		{
			get
			{
				return 0xA3;
			}
		}
		public virtual Type Type
		{
			get
			{
				return _type;
			}

			set
			{
				if (_type != value)
				{
					OnTypeChanging(new EventArgs());

					_type = value;

					OnTypeChanged(new EventArgs());
				}
			}
		}

		public virtual event EventHandler TypeChanging;
		public virtual event EventHandler TypeChanged;

		protected static void CloneLoadElementIlStatement(LoadElementIlStatement dest, LoadElementIlStatement source)
		{
			dest.Type = source.Type;
		}

		protected virtual void OnTypeChanging(EventArgs e)
		{
			if (TypeChanging != null)
			{
				TypeChanging(this, e);
			}
		}
		protected virtual void OnTypeChanged(EventArgs e)
		{
			if (TypeChanged != null)
			{
				TypeChanged(this, e);
			}
		}
		private Type _type;

	}
}


