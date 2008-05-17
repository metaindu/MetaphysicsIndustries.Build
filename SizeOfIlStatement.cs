
/*****************************************************************************
 *                                                                           *
 *  SizeOfIlStatement.cs                                                     *
 *  12 April 2007                                                            *
 *  Date Generated: 29 February 2008                                         *
 *  Project: MetaphysicsIndustries.Build                                     *
 *  Written by: Richard Sartor                                               *
 *  Copyright © 2007 Metaphysics Industries, Inc.                            *
 *                                                                           *
 *  A class that represents a "size of il il".                               *
 *                                                                           *
 *****************************************************************************/



using System;
using System.Collections.Generic;
using MetaphysicsIndustries.Collections;



namespace MetaphysicsIndustries.Build
{
	public class SizeOfIlStatement : IlStatement
	{
		public SizeOfIlStatement()
		{
		}

		public SizeOfIlStatement(Type initialType)
		{

			Type = initialType;
		}


		public override ProjectElement Clone()
		{
			SizeOfIlStatement dest = (SizeOfIlStatement)base.Clone();
			CloneSizeOfIlStatement(dest, this);
			return dest;
		}

		public override bool IsExtended
		{
			get
			{
				return true;
			}
		}
		public override byte IlByte
		{
			get
			{
				return 0x1C;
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

		protected static void CloneSizeOfIlStatement(SizeOfIlStatement dest, SizeOfIlStatement source)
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


